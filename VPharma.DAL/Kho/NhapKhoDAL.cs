
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO.Kho;

namespace VPharma.DAL.Kho
    {
        public class NhapKhoDAL
        {
            private readonly string _connStr =
                ConfigurationManager.ConnectionStrings["VPharmaConn"].ConnectionString;

            public DataTable LayDanhSachNCC()
            {
                const string sql = @"
                SELECT MaNCC, TenNCC
                FROM dbo.NhaCungCap
                WHERE TrangThai = N'Đang hợp tác'
                ORDER BY TenNCC";
                return ThucThiSelect(sql);
            }

            public DataTable LayDanhSachSanPham()
            {
                const string sql = @"
                SELECT MaSanPham, TenSanPham, MaVach
                FROM dbo.SanPham
                WHERE TrangThai = N'Đang kinh doanh'
                ORDER BY TenSanPham";
                return ThucThiSelect(sql);
            }

            public DataTable LayDanhSachNhanVien()
            {
                const string sql = @"
                SELECT MaNhanVien, HoTen
                FROM dbo.NhanVien
                WHERE TrangThai = N'Hoạt động'
                ORDER BY HoTen";
                return ThucThiSelect(sql);
            }

            private DataTable ThucThiSelect(string sql)
            {
                DataTable dt = new DataTable();
                using (SqlConnection conn = new SqlConnection(_connStr))
                using (SqlDataAdapter da = new SqlDataAdapter(sql, conn))
                {
                    da.Fill(dt);
                }
                return dt;
            }

            /// <summary>
            /// Lưu phiếu nhập, tạo/cập nhật lô hàng và cộng tồn kho trong MỘT SqlTransaction.
            /// Trả về MaPhieuNhap vừa tạo.
            /// </summary>
            public int LuuPhieuNhap(PhieuNhapDTO phieu)
            {
                using (SqlConnection conn = new SqlConnection(_connStr))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            // 1. Insert PhieuNhap và lấy MaPhieuNhap
                            const string sqlPN = @"
                            INSERT INTO dbo.PhieuNhap
                                (SoPhieu, NgayNhap, MaNCC, SoHoaDonNCC, MaNhanVien, TongTien, GhiChu)
                            OUTPUT INSERTED.MaPhieuNhap
                            VALUES
                                (@SoPhieu, @NgayNhap, @MaNCC, @SoHoaDonNCC, @MaNhanVien, @TongTien, @GhiChu)";

                            int maPhieuNhap;
                            using (SqlCommand cmd = new SqlCommand(sqlPN, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@SoPhieu", phieu.SoPhieu);
                                cmd.Parameters.AddWithValue("@NgayNhap", phieu.NgayNhap);
                                cmd.Parameters.AddWithValue("@MaNCC", phieu.MaNCC);
                                cmd.Parameters.AddWithValue("@SoHoaDonNCC",
                                    string.IsNullOrWhiteSpace(phieu.SoHoaDonNCC) ? (object)DBNull.Value : phieu.SoHoaDonNCC.Trim());
                                cmd.Parameters.AddWithValue("@MaNhanVien", phieu.MaNhanVien);
                                cmd.Parameters.AddWithValue("@TongTien", phieu.TongTien);
                                cmd.Parameters.AddWithValue("@GhiChu",
                                    string.IsNullOrWhiteSpace(phieu.GhiChu) ? (object)DBNull.Value : phieu.GhiChu.Trim());

                                maPhieuNhap = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            // 2. Xử lý từng dòng chi tiết: tạo/cộng tồn LoHang -> Insert ChiTietPhieuNhap
                            foreach (var ct in phieu.ChiTiet)
                            {
                                int maLo;

                                // Kiểm tra lô đã tồn tại theo (MaSanPham, SoLo) chưa
                                const string sqlCheckLo = @"
                                SELECT MaLo, HanSuDung FROM dbo.LoHang
                                WHERE MaSanPham = @MaSanPham AND SoLo = @SoLo";

                                object existingLo = null;
                                DateTime hanSuDungLoCu = DateTime.MinValue;
                                using (SqlCommand cmd = new SqlCommand(sqlCheckLo, conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
                                    cmd.Parameters.AddWithValue("@SoLo", ct.SoLo.Trim());
                                    using (SqlDataReader rd = cmd.ExecuteReader())
                                    {
                                        if (rd.Read())
                                        {
                                            existingLo = rd.GetInt32(0);
                                            hanSuDungLoCu = rd.GetDateTime(1);
                                        }
                                    }
                                }

                                // Cùng số lô thì phải cùng hạn sử dụng, nếu không tồn kho FEFO sẽ sai
                                if (existingLo != null && hanSuDungLoCu.Date != ct.HanSuDung.Date)
                                    throw new InvalidOperationException(string.Format(
                                        "Số lô '{0}' của sản phẩm '{1}' đã có trong kho với hạn sử dụng {2:dd/MM/yyyy}, khác hạn {3:dd/MM/yyyy} vừa nhập.",
                                        ct.SoLo.Trim(), ct.TenSanPham, hanSuDungLoCu, ct.HanSuDung));

                                if (existingLo == null)
                                {
                                    // Chưa có lô -> INSERT mới
                                    const string sqlInsertLo = @"
                                    INSERT INTO dbo.LoHang
                                        (MaSanPham, SoLo, NgaySanXuat, HanSuDung, GiaNhap, SoLuongTon)
                                    OUTPUT INSERTED.MaLo
                                    VALUES
                                        (@MaSanPham, @SoLo, @NgaySanXuat, @HanSuDung, @GiaNhap, @SoLuongTon)";

                                    using (SqlCommand cmd = new SqlCommand(sqlInsertLo, conn, tran))
                                    {
                                        cmd.Parameters.AddWithValue("@MaSanPham", ct.MaSanPham);
                                        cmd.Parameters.AddWithValue("@SoLo", ct.SoLo.Trim());
                                        cmd.Parameters.AddWithValue("@NgaySanXuat",
                                            ct.NgaySanXuat.HasValue ? (object)ct.NgaySanXuat.Value.Date : DBNull.Value);
                                        cmd.Parameters.AddWithValue("@HanSuDung", ct.HanSuDung.Date);
                                        cmd.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);
                                        cmd.Parameters.AddWithValue("@SoLuongTon", ct.SoLuong);

                                        maLo = Convert.ToInt32(cmd.ExecuteScalar());
                                    }
                                }
                                else
                                {
                                    // Đã có lô -> cộng thêm tồn kho
                                    maLo = Convert.ToInt32(existingLo);
                                    const string sqlUpdateLo = @"
                                    UPDATE dbo.LoHang
                                    SET SoLuongTon = SoLuongTon + @SoLuong,
                                        GiaNhap = @GiaNhap
                                    WHERE MaLo = @MaLo";

                                    using (SqlCommand cmd = new SqlCommand(sqlUpdateLo, conn, tran))
                                    {
                                        cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                        cmd.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);
                                        cmd.Parameters.AddWithValue("@MaLo", maLo);
                                        cmd.ExecuteNonQuery();
                                    }
                                }

                                // 3. Insert ChiTietPhieuNhap (không truyền ThanhTien vì là cột PERSISTED)
                                const string sqlCT = @"
                                INSERT INTO dbo.ChiTietPhieuNhap
                                    (MaPhieuNhap, MaLo, SoLuong, GiaNhap)
                                VALUES
                                    (@MaPhieuNhap, @MaLo, @SoLuong, @GiaNhap)";

                                using (SqlCommand cmd = new SqlCommand(sqlCT, conn, tran))
                                {
                                    cmd.Parameters.AddWithValue("@MaPhieuNhap", maPhieuNhap);
                                    cmd.Parameters.AddWithValue("@MaLo", maLo);
                                    cmd.Parameters.AddWithValue("@SoLuong", ct.SoLuong);
                                    cmd.Parameters.AddWithValue("@GiaNhap", ct.GiaNhap);
                                    cmd.ExecuteNonQuery();
                                }
                            }

                            tran.Commit();
                            return maPhieuNhap;
                        }
                        catch
                        {
                            tran.Rollback();
                            throw;
                        }
                    }
                }
            }
        }
    }


