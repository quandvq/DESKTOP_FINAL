using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace VPharma.DAL.BanHang
{
    public class DALHoaDon
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["VPharmaConn"].ConnectionString;

        public DataTable TraCuuHoaDon(DateTime tuNgay, DateTime denNgay, int? maNV, string sdtKH, string trangThai)
        {
            string sql = @"
                SELECT hd.MaHoaDon, hd.SoHoaDon, hd.NgayLap, nv.HoTen AS TenNhanVien,
                       ISNULL(kh.HoTen, N'Khách lẻ') AS TenKhachHang,
                       hd.TongThanhToan, hd.PhuongThucTT, hd.TrangThai
                FROM dbo.HoaDon hd
                INNER JOIN dbo.NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                LEFT JOIN dbo.KhachHang kh ON hd.MaKhachHang = kh.MaKhachHang
                WHERE CAST(hd.NgayLap AS DATE) BETWEEN @Tu AND @Den
                  AND (@MaNV IS NULL OR hd.MaNhanVien = @MaNV)
                  AND (@SDT = '' OR kh.SoDienThoai LIKE '%' + @SDT + '%')
                  AND (@TT = N'Tất cả' OR hd.TrangThai = @TT)
                ORDER BY hd.NgayLap DESC";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Tu", tuNgay.Date);
                cmd.Parameters.AddWithValue("@Den", denNgay.Date);
                cmd.Parameters.AddWithValue("@MaNV", (object)maNV ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SDT", sdtKH ?? "");
                cmd.Parameters.AddWithValue("@TT", trangThai ?? "Tất cả");
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable LayChiTietHoaDon(int maHoaDon)
        {
            string sql = @"
                SELECT sp.TenSanPham, l.SoLo, ct.SoLuong, ct.DonGia, ct.TienGiam, ct.ThanhTien, ct.SoLuongDaTra
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.LoHang l ON ct.MaLo = l.MaLo
                INNER JOIN dbo.SanPham sp ON l.MaSanPham = sp.MaSanPham
                WHERE ct.MaHoaDon = @MaHD";
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void GuiYeuCauHuy(int maHoaDon, int maNhanVien, string lyDo)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        string sql1 = "UPDATE dbo.HoaDon SET TrangThai = N'Chờ duyệt hủy' WHERE MaHoaDon = @MaHD AND TrangThai = N'Đã thanh toán'";
                        using (var cmd = new SqlCommand(sql1, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("Chỉ có thể gửi yêu cầu hủy với hóa đơn Đã thanh toán.");
                        }

                        string sql2 = @"INSERT INTO dbo.YeuCauHuyHoaDon (MaHoaDon, MaNhanVienGui, NgayGui, LyDo, TrangThai)
                                        VALUES (@MaHD, @MaNV, GETDATE(), @LyDo, N'Chờ duyệt')";
                        using (var cmd = new SqlCommand(sql2, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                            cmd.Parameters.AddWithValue("@MaNV", maNhanVien);
                            cmd.Parameters.AddWithValue("@LyDo", lyDo);
                            cmd.ExecuteNonQuery();
                        }
                        tran.Commit();
                    }
                    catch { tran.Rollback(); throw; }
                }
            }
        }

        public void DuyetHuyHoaDon(int maHoaDon, int maQuanLy)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        int? maKH = null, maVC = null;
                        int diemCong = 0;
                        using (var cmd = new SqlCommand("SELECT MaKhachHang, MaVoucher, DiemCong FROM dbo.HoaDon WHERE MaHoaDon = @MaHD", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                            using (var rd = cmd.ExecuteReader())
                            {
                                if (rd.Read())
                                {
                                    if (!rd.IsDBNull(0)) maKH = rd.GetInt32(0);
                                    if (!rd.IsDBNull(1)) maVC = rd.GetInt32(1);
                                    diemCong = rd.GetInt32(2);
                                }
                            }
                        }

                        string sqlHoanTon = @"
                            UPDATE l SET l.SoLuongTon = l.SoLuongTon + ct.SoLuong
                            FROM dbo.LoHang l
                            INNER JOIN dbo.ChiTietHoaDon ct ON l.MaLo = ct.MaLo
                            WHERE ct.MaHoaDon = @MaHD";
                        using (var cmd = new SqlCommand(sqlHoanTon, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                            cmd.ExecuteNonQuery();
                        }

                        if (maKH.HasValue && diemCong > 0)
                        {
                            string sqlTruDiem = "UPDATE dbo.KhachHang SET DiemTichLuy = CASE WHEN DiemTichLuy >= @Diem THEN DiemTichLuy - @Diem ELSE 0 END WHERE MaKhachHang = @MaKH";
                            using (var cmd = new SqlCommand(sqlTruDiem, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Diem", diemCong);
                                cmd.Parameters.AddWithValue("@MaKH", maKH.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        if (maVC.HasValue)
                        {
                            string sqlHoanVC = "UPDATE dbo.Voucher SET SoLuotDaDung = CASE WHEN SoLuotDaDung > 0 THEN SoLuotDaDung - 1 ELSE 0 END WHERE MaVoucher = @MaVC";
                            using (var cmd = new SqlCommand(sqlHoanVC, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaVC", maVC.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        using (var cmd = new SqlCommand("UPDATE dbo.HoaDon SET TrangThai = N'Đã hủy' WHERE MaHoaDon = @MaHD", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                            cmd.ExecuteNonQuery();
                        }
                        using (var cmd = new SqlCommand("UPDATE dbo.YeuCauHuyHoaDon SET TrangThai = N'Đã duyệt', MaNhanVienDuyet = @QL, NgayDuyet = GETDATE() WHERE MaHoaDon = @MaHD AND TrangThai = N'Chờ duyệt'", conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@QL", maQuanLy);
                            cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                            cmd.ExecuteNonQuery();
                        }

                        tran.Commit();
                    }
                    catch { tran.Rollback(); throw; }
                }
            }
        }
    }
}