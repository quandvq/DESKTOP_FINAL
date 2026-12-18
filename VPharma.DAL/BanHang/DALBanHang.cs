using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO.BanHang;

namespace VPharma.DAL.BanHang
{
    public class BanHangDAL
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["VPharmaConn"].ConnectionString;

        // Lấy lô hàng bán theo nguyên tắc FEFO (Hạn sử dụng gần nhất, còn hạn, tồn > 0)
        public DataTable TimSanPhamFEFO(string tuKhoa)
        {
            string sql = @"
                SELECT TOP 1
                    sp.MaSanPham, sp.MaVach, sp.TenSanPham, sp.GiaBan, sp.LaThuocKeDon,
                    l.MaLo, l.SoLo, l.HanSuDung, l.SoLuongTon
                FROM dbo.SanPham sp
                INNER JOIN dbo.LoHang l ON sp.MaSanPham = l.MaSanPham
                WHERE sp.TrangThai = N'Đang kinh doanh'
                  AND l.SoLuongTon > 0
                  AND l.HanSuDung >= CAST(GETDATE() AS DATE)
                  AND (sp.MaVach = @kw OR sp.TenSanPham LIKE N'%' + @kw + N'%')
                ORDER BY l.HanSuDung ASC, l.MaLo ASC";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@kw", tuKhoa);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Tìm khách hàng theo SĐT
        public DataTable TimKhachHangTheoSDT(string sdt)
        {
            string sql = @"SELECT MaKhachHang, HoTen, SoDienThoai, DiemTichLuy 
                           FROM dbo.KhachHang WHERE SoDienThoai = @sdt";
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@sdt", sdt);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Lưu hóa đơn trong Transaction: Thêm HoaDon + ChiTietHoaDon + Trừ LoHang + Cộng Điểm + Tăng lượt Voucher
        public string ThanhToanHoaDon(HoaDonDTO hd, List<GioHangItemDTO> items)
        {
            using (var conn = new SqlConnection(_connStr))
            {
                conn.Open();
                using (var tran = conn.BeginTransaction())
                {
                    try
                    {
                        // 1. Sinh mã hóa đơn tự động (HD000xxxx)
                        string sqlMax = "SELECT ISNULL(MAX(MaHoaDon), 0) + 1 FROM dbo.HoaDon";
                        int nextId;
                        using (var cmd = new SqlCommand(sqlMax, conn, tran))
                            nextId = Convert.ToInt32(cmd.ExecuteScalar());

                        string soHoaDon = "HD" + nextId.ToString("D7");

                        // 2. Insert HoaDon
                        string sqlHD = @"
                            INSERT INTO dbo.HoaDon
                            (SoHoaDon, NgayLap, MaNhanVien, MaKhachHang, MaKhuyenMai, MaVoucher,
                             TongTienHang, TienGiamKhuyenMai, TienGiamVoucher, TongThanhToan,
                             PhuongThucTT, TienKhachDua, TienThoi, DiemCong,
                             DaXacNhanKeDon, ThoiDiemXacNhan, TrangThai)
                            VALUES
                            (@SoHD, GETDATE(), @MaNV, @MaKH, @MaKM, @MaVC,
                             @TongHang, @GiamKM, @GiamVC, @TongTT,
                             @PTTT, @KhachDua, @TienThoi, @DiemCong,
                             @XacNhanKD, @ThoiDiemXN, N'Đã thanh toán');
                            SELECT SCOPE_IDENTITY();";

                        int maHoaDon;
                        using (var cmd = new SqlCommand(sqlHD, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@SoHD", soHoaDon);
                            cmd.Parameters.AddWithValue("@MaNV", hd.MaNhanVien);
                            cmd.Parameters.AddWithValue("@MaKH", (object)hd.MaKhachHang ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@MaKM", (object)hd.MaKhuyenMai ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@MaVC", (object)hd.MaVoucher ?? DBNull.Value);
                            cmd.Parameters.AddWithValue("@TongHang", hd.TongTienHang);
                            cmd.Parameters.AddWithValue("@GiamKM", hd.TienGiamKhuyenMai);
                            cmd.Parameters.AddWithValue("@GiamVC", hd.TienGiamVoucher);
                            cmd.Parameters.AddWithValue("@TongTT", hd.TongThanhToan);
                            cmd.Parameters.AddWithValue("@PTTT", hd.PhuongThucTT);
                            cmd.Parameters.AddWithValue("@KhachDua", hd.TienKhachDua);
                            cmd.Parameters.AddWithValue("@TienThoi", hd.TienThoi);
                            cmd.Parameters.AddWithValue("@DiemCong", hd.DiemCong);
                            cmd.Parameters.AddWithValue("@XacNhanKD", hd.DaXacNhanKeDon);
                            cmd.Parameters.AddWithValue("@ThoiDiemXN", (object)hd.ThoiDiemXacNhan ?? DBNull.Value);
                            maHoaDon = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        // 3. Insert ChiTietHoaDon & trừ tồn kho theo đúng lô
                        string sqlCT = @"
                            INSERT INTO dbo.ChiTietHoaDon (MaHoaDon, MaLo, SoLuong, DonGia, TienGiam, ThanhTien, SoLuongDaTra)
                            VALUES (@MaHD, @MaLo, @SL, @DonGia, @Giam, @ThanhTien, 0)";
                        string sqlTruLo = @"
                            UPDATE dbo.LoHang SET SoLuongTon = SoLuongTon - @SL
                            WHERE MaLo = @MaLo AND SoLuongTon >= @SL";

                        foreach (var item in items)
                        {
                            using (var cmd = new SqlCommand(sqlTruLo, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                cmd.Parameters.AddWithValue("@MaLo", item.MaLo);
                                int affected = cmd.ExecuteNonQuery();
                                if (affected == 0)
                                    throw new Exception($"Lô {item.SoLo} của sản phẩm {item.TenSanPham} không đủ tồn kho!");
                            }

                            using (var cmd = new SqlCommand(sqlCT, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaHD", maHoaDon);
                                cmd.Parameters.AddWithValue("@MaLo", item.MaLo);
                                cmd.Parameters.AddWithValue("@SL", item.SoLuong);
                                cmd.Parameters.AddWithValue("@DonGia", item.DonGia);
                                cmd.Parameters.AddWithValue("@Giam", item.GiamGiaDong);
                                cmd.Parameters.AddWithValue("@ThanhTien", item.ThanhTien);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 4. Cộng điểm khách hàng (10.000đ = 1 điểm)
                        if (hd.MaKhachHang.HasValue && hd.DiemCong > 0)
                        {
                            string sqlDiem = "UPDATE dbo.KhachHang SET DiemTichLuy = DiemTichLuy + @Diem WHERE MaKhachHang = @MaKH";
                            using (var cmd = new SqlCommand(sqlDiem, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@Diem", hd.DiemCong);
                                cmd.Parameters.AddWithValue("@MaKH", hd.MaKhachHang.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        // 5. Cập nhật số lượt dùng Voucher
                        if (hd.MaVoucher.HasValue)
                        {
                            string sqlVC = "UPDATE dbo.Voucher SET SoLuotDaDung = SoLuotDaDung + 1 WHERE MaVoucher = @MaVC";
                            using (var cmd = new SqlCommand(sqlVC, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@MaVC", hd.MaVoucher.Value);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tran.Commit();
                        return soHoaDon;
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