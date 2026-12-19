// Lớp truy cập dữ liệu DALHoaDon
// Chức năng:
// - Tra cứu hóa đơn theo khoảng ngày, nhân viên, số điện thoại khách và trạng thái; xem chi tiết hóa đơn.
// - Gửi yêu cầu hủy hóa đơn và duyệt hủy (hoàn tồn, trừ điểm, hoàn lượt voucher) trong giao dịch.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Data;
using System.Data.SqlClient;

namespace VPharma.DAL.BanHang
{
    // Lớp truy cập dữ liệu cho màn hình Tra cứu hóa đơn.
    public class DALHoaDon
    {
        // Tra cứu hóa đơn theo bộ lọc, mới nhất xếp trước.
        public DataTable TraCuuHoaDon(DateTime tuNgay, DateTime denNgay, int? maNV, string sdtKH, string trangThai)
        {
            const string sql = @"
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

            return DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@Tu", tuNgay.Date),
                new SqlParameter("@Den", denNgay.Date),
                new SqlParameter("@MaNV", maNV),
                new SqlParameter("@SDT", sdtKH ?? ""),
                new SqlParameter("@TT", trangThai ?? "Tất cả"));
        }

        // Lấy các dòng chi tiết của một hóa đơn.
        public DataTable LayChiTietHoaDon(int maHoaDon)
        {
            const string sql = @"
                SELECT sp.TenSanPham, l.SoLo, ct.SoLuong, ct.DonGia, ct.TienGiam, ct.ThanhTien, ct.SoLuongDaTra
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.LoHang l ON ct.MaLo = l.MaLo
                INNER JOIN dbo.SanPham sp ON l.MaSanPham = sp.MaSanPham
                WHERE ct.MaHoaDon = @MaHD";

            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@MaHD", maHoaDon));
        }

        // Gửi yêu cầu hủy: đổi trạng thái hóa đơn rồi thêm yêu cầu chờ duyệt, trong một giao dịch.
        public void GuiYeuCauHuy(int maHoaDon, int maNhanVien, string lyDo)
        {
            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                const string sql1 = "UPDATE dbo.HoaDon SET TrangThai = N'Chờ duyệt hủy' WHERE MaHoaDon = @MaHD AND TrangThai = N'Đã thanh toán'";
                int soDong = DataProvider.Instance.ExecuteNonQuery(conn, tran, sql1, new SqlParameter("@MaHD", maHoaDon));
                if (soDong == 0)
                    throw new Exception("Chỉ có thể gửi yêu cầu hủy với hóa đơn Đã thanh toán.");

                const string sql2 = @"INSERT INTO dbo.YeuCauHuyHoaDon (MaHoaDon, MaNhanVienGui, NgayGui, LyDo, TrangThai)
                                      VALUES (@MaHD, @MaNV, GETDATE(), @LyDo, N'Chờ duyệt')";
                DataProvider.Instance.ExecuteNonQuery(conn, tran, sql2,
                    new SqlParameter("@MaHD", maHoaDon),
                    new SqlParameter("@MaNV", maNhanVien),
                    new SqlParameter("@LyDo", lyDo));
            });
        }

        // Duyệt hủy hóa đơn: hoàn tồn lô, trừ điểm đã cộng, hoàn lượt voucher, đổi trạng thái hóa đơn và yêu cầu.
        public void DuyetHuyHoaDon(int maHoaDon, int maQuanLy)
        {
            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                int? maKH = null;
                int? maVC = null;
                int diemCong = 0;

                DataTable dtHD = DataProvider.Instance.ExecuteQuery(conn, tran,
                    "SELECT MaKhachHang, MaVoucher, DiemCong FROM dbo.HoaDon WHERE MaHoaDon = @MaHD",
                    new SqlParameter("@MaHD", maHoaDon));
                if (dtHD.Rows.Count > 0)
                {
                    DataRow row = dtHD.Rows[0];
                    if (row["MaKhachHang"] != DBNull.Value) maKH = Convert.ToInt32(row["MaKhachHang"]);
                    if (row["MaVoucher"] != DBNull.Value) maVC = Convert.ToInt32(row["MaVoucher"]);
                    diemCong = Convert.ToInt32(row["DiemCong"]);
                }

                const string sqlHoanTon = @"
                    UPDATE l SET l.SoLuongTon = l.SoLuongTon + ct.SoLuong
                    FROM dbo.LoHang l
                    INNER JOIN dbo.ChiTietHoaDon ct ON l.MaLo = ct.MaLo
                    WHERE ct.MaHoaDon = @MaHD";
                DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlHoanTon, new SqlParameter("@MaHD", maHoaDon));

                if (maKH.HasValue && diemCong > 0)
                {
                    const string sqlTruDiem = "UPDATE dbo.KhachHang SET DiemTichLuy = CASE WHEN DiemTichLuy >= @Diem THEN DiemTichLuy - @Diem ELSE 0 END WHERE MaKhachHang = @MaKH";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlTruDiem,
                        new SqlParameter("@Diem", diemCong),
                        new SqlParameter("@MaKH", maKH.Value));
                }

                if (maVC.HasValue)
                {
                    const string sqlHoanVC = "UPDATE dbo.Voucher SET SoLuotDaDung = CASE WHEN SoLuotDaDung > 0 THEN SoLuotDaDung - 1 ELSE 0 END WHERE MaVoucher = @MaVC";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlHoanVC, new SqlParameter("@MaVC", maVC.Value));
                }

                DataProvider.Instance.ExecuteNonQuery(conn, tran,
                    "UPDATE dbo.HoaDon SET TrangThai = N'Đã hủy' WHERE MaHoaDon = @MaHD",
                    new SqlParameter("@MaHD", maHoaDon));

                DataProvider.Instance.ExecuteNonQuery(conn, tran,
                    "UPDATE dbo.YeuCauHuyHoaDon SET TrangThai = N'Đã duyệt', MaNhanVienDuyet = @QL, NgayDuyet = GETDATE() WHERE MaHoaDon = @MaHD AND TrangThai = N'Chờ duyệt'",
                    new SqlParameter("@QL", maQuanLy),
                    new SqlParameter("@MaHD", maHoaDon));
            });
        }
    }
}
