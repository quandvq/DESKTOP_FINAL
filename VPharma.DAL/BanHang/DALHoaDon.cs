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
        // Bảng HoaDon chỉ lưu "Đã thanh toán"/"Đã hủy"; hóa đơn đã thanh toán đang có yêu cầu hủy chờ duyệt
        // được trả về (và lọc) với trạng thái "Chờ duyệt hủy".
        public DataTable TraCuuHoaDon(DateTime tuNgay, DateTime denNgay, int? maNV, string sdtKH, string trangThai)
        {
            const string sql = @"
                WITH DanhSach AS (
                    SELECT hd.MaHoaDon, hd.SoHoaDon, hd.NgayLap, nv.HoTen AS TenNhanVien,
                           ISNULL(kh.HoTen, N'Khách lẻ') AS TenKhachHang,
                           hd.TongThanhToan, hd.PhuongThucTT,
                           CASE WHEN hd.TrangThai = N'Đã thanh toán'
                                     AND EXISTS (SELECT 1 FROM dbo.YeuCauHuyHoaDon yc
                                                 WHERE yc.MaHoaDon = hd.MaHoaDon AND yc.TrangThai = N'Chờ duyệt')
                                THEN N'Chờ duyệt hủy'
                                ELSE hd.TrangThai END AS TrangThai
                    FROM dbo.HoaDon hd
                    INNER JOIN dbo.NhanVien nv ON hd.MaNhanVien = nv.MaNhanVien
                    LEFT JOIN dbo.KhachHang kh ON hd.MaKhachHang = kh.MaKhachHang
                    WHERE CAST(hd.NgayLap AS DATE) BETWEEN @Tu AND @Den
                      AND (@MaNV IS NULL OR hd.MaNhanVien = @MaNV)
                      AND (@SDT = '' OR kh.SoDienThoai LIKE '%' + @SDT + '%')
                )
                SELECT MaHoaDon, SoHoaDon, NgayLap, TenNhanVien, TenKhachHang, TongThanhToan, PhuongThucTT, TrangThai
                FROM DanhSach
                WHERE (@TT = N'Tất cả' OR TrangThai = @TT)
                ORDER BY NgayLap DESC";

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

        // Gửi yêu cầu hủy: chỉ thêm yêu cầu "Chờ duyệt" khi hóa đơn đã thanh toán và chưa có yêu cầu nào đang chờ.
        // Hóa đơn giữ trạng thái "Đã thanh toán" tới khi được duyệt (bảng HoaDon không có trạng thái chờ hủy).
        public void GuiYeuCauHuy(int maHoaDon, int maNhanVien, string lyDo)
        {
            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                const string sql = @"
                    INSERT INTO dbo.YeuCauHuyHoaDon (MaHoaDon, MaNVYeuCau, NgayYeuCau, LyDo, TrangThai)
                    SELECT hd.MaHoaDon, @MaNV, GETDATE(), @LyDo, N'Chờ duyệt'
                    FROM dbo.HoaDon hd WITH (UPDLOCK, HOLDLOCK)
                    WHERE hd.MaHoaDon = @MaHD
                      AND hd.TrangThai = N'Đã thanh toán'
                      AND NOT EXISTS (SELECT 1 FROM dbo.YeuCauHuyHoaDon yc WITH (UPDLOCK, HOLDLOCK)
                                      WHERE yc.MaHoaDon = @MaHD AND yc.TrangThai = N'Chờ duyệt')";

                int soDong = DataProvider.Instance.ExecuteNonQuery(conn, tran, sql,
                    new SqlParameter("@MaHD", maHoaDon),
                    new SqlParameter("@MaNV", maNhanVien),
                    new SqlParameter("@LyDo", lyDo));
                if (soDong == 0)
                    throw new Exception("Chỉ có thể gửi yêu cầu hủy với hóa đơn Đã thanh toán.");
            });
        }

        // Duyệt hủy hóa đơn: hoàn tồn lô, trừ điểm đã cộng, hoàn lượt voucher, đổi trạng thái hóa đơn và yêu cầu.
        // Chỉ chạy khi hóa đơn còn "Đã thanh toán" và có yêu cầu đang chờ, để không hoàn tồn hai lần.
        public void DuyetHuyHoaDon(int maHoaDon, int maQuanLy)
        {
            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                int soYeuCau = DataProvider.Instance.ExecuteNonQuery(conn, tran,
                    "UPDATE dbo.YeuCauHuyHoaDon SET TrangThai = N'Đã duyệt', MaNVDuyet = @QL, NgayDuyet = GETDATE() WHERE MaHoaDon = @MaHD AND TrangThai = N'Chờ duyệt'",
                    new SqlParameter("@QL", maQuanLy),
                    new SqlParameter("@MaHD", maHoaDon));
                int soHoaDon = DataProvider.Instance.ExecuteNonQuery(conn, tran,
                    "UPDATE dbo.HoaDon SET TrangThai = N'Đã hủy' WHERE MaHoaDon = @MaHD AND TrangThai = N'Đã thanh toán'",
                    new SqlParameter("@MaHD", maHoaDon));
                if (soYeuCau == 0 || soHoaDon == 0)
                    throw new Exception("Hóa đơn không có yêu cầu hủy đang chờ duyệt.");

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
            });
        }
    }
}
