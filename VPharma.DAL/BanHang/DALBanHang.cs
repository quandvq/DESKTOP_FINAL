// Lớp truy cập dữ liệu BanHangDAL
// Chức năng:
// - Lấy danh sách sản phẩm đang kinh doanh để nạp gợi ý tìm kiếm.
// - Tìm lô hàng để bán theo nguyên tắc FEFO và tìm/thêm khách hàng theo số điện thoại.
// - Lưu hóa đơn trong một giao dịch: sinh số hóa đơn, thêm hóa đơn và chi tiết, trừ tồn lô,
//   cộng điểm khách hàng, tăng lượt dùng voucher.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO.BanHang;

namespace VPharma.DAL.BanHang
{
    // Lớp truy cập dữ liệu cho màn hình Bán hàng.
    public class BanHangDAL
    {
        // Lấy danh sách tên và mã vạch sản phẩm đang kinh doanh để nạp gợi ý tìm kiếm.
        public DataTable LayDanhSachSanPham()
        {
            const string sql = @"
                SELECT TenSanPham, MaVach
                FROM dbo.SanPham
                WHERE TrangThai = N'Đang kinh doanh'
                ORDER BY TenSanPham";

            return DataProvider.Instance.ExecuteQuery(sql);
        }

        // Lấy lô hàng bán theo nguyên tắc FEFO (hạn sử dụng gần nhất, còn hạn, tồn > 0).
        public DataTable TimSanPhamFEFO(string tuKhoa)
        {
            const string sql = @"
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

            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@kw", tuKhoa));
        }

        // Tìm khách hàng theo số điện thoại.
        public DataTable TimKhachHangTheoSDT(string sdt)
        {
            const string sql = @"SELECT MaKhachHang, HoTen, SoDienThoai, DiemTichLuy
                                 FROM dbo.KhachHang WHERE SoDienThoai = @sdt";

            return DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@sdt", sdt));
        }

        // Lưu hóa đơn trong một giao dịch: HoaDon + ChiTietHoaDon + trừ LoHang + cộng điểm + tăng lượt voucher.
        // Trả về số hóa đơn vừa tạo.
        public string ThanhToanHoaDon(HoaDonDTO hd, List<GioHangItemDTO> items)
        {
            string soHoaDon = null;

            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                // 1. Sinh số hóa đơn (HD + 7 chữ số); khóa bảng tới hết giao dịch để hai quầy không trùng số.
                const string sqlMax = "SELECT ISNULL(MAX(MaHoaDon), 0) + 1 FROM dbo.HoaDon WITH (UPDLOCK, HOLDLOCK)";
                int nextId = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlMax));
                soHoaDon = "HD" + nextId.ToString("D7");

                // 2. Thêm hóa đơn, lấy mã vừa tạo.
                const string sqlHD = @"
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
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int maHoaDon = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlHD,
                    new SqlParameter("@SoHD", soHoaDon),
                    new SqlParameter("@MaNV", hd.MaNhanVien),
                    new SqlParameter("@MaKH", hd.MaKhachHang),
                    new SqlParameter("@MaKM", hd.MaKhuyenMai),
                    new SqlParameter("@MaVC", hd.MaVoucher),
                    new SqlParameter("@TongHang", hd.TongTienHang),
                    new SqlParameter("@GiamKM", hd.TienGiamKhuyenMai),
                    new SqlParameter("@GiamVC", hd.TienGiamVoucher),
                    new SqlParameter("@TongTT", hd.TongThanhToan),
                    new SqlParameter("@PTTT", hd.PhuongThucTT),
                    new SqlParameter("@KhachDua", hd.TienKhachDua),
                    new SqlParameter("@TienThoi", hd.TienThoi),
                    new SqlParameter("@DiemCong", hd.DiemCong),
                    new SqlParameter("@XacNhanKD", hd.DaXacNhanKeDon),
                    new SqlParameter("@ThoiDiemXN", hd.ThoiDiemXacNhan)));

                // 3. Trừ tồn đúng lô rồi thêm chi tiết; lô không đủ tồn thì hủy cả giao dịch.
                const string sqlTruLo = @"
                    UPDATE dbo.LoHang SET SoLuongTon = SoLuongTon - @SL
                    WHERE MaLo = @MaLo AND SoLuongTon >= @SL";
                const string sqlCT = @"
                    INSERT INTO dbo.ChiTietHoaDon (MaHoaDon, MaLo, SoLuong, DonGia, TienGiam, ThanhTien, SoLuongDaTra)
                    VALUES (@MaHD, @MaLo, @SL, @DonGia, @Giam, @ThanhTien, 0)";

                foreach (var item in items)
                {
                    int soDong = DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlTruLo,
                        new SqlParameter("@SL", item.SoLuong),
                        new SqlParameter("@MaLo", item.MaLo));
                    if (soDong == 0)
                        throw new Exception("Lô " + item.SoLo + " của sản phẩm " + item.TenSanPham + " không đủ tồn kho!");

                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlCT,
                        new SqlParameter("@MaHD", maHoaDon),
                        new SqlParameter("@MaLo", item.MaLo),
                        new SqlParameter("@SL", item.SoLuong),
                        new SqlParameter("@DonGia", item.DonGia),
                        new SqlParameter("@Giam", item.GiamGiaDong),
                        new SqlParameter("@ThanhTien", item.ThanhTien));
                }

                // 4. Cộng điểm khách hàng (10.000đ = 1 điểm).
                if (hd.MaKhachHang.HasValue && hd.DiemCong > 0)
                {
                    const string sqlDiem = "UPDATE dbo.KhachHang SET DiemTichLuy = DiemTichLuy + @Diem WHERE MaKhachHang = @MaKH";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlDiem,
                        new SqlParameter("@Diem", hd.DiemCong),
                        new SqlParameter("@MaKH", hd.MaKhachHang.Value));
                }

                // 5. Tăng số lượt đã dùng của voucher.
                if (hd.MaVoucher.HasValue)
                {
                    const string sqlVC = "UPDATE dbo.Voucher SET SoLuotDaDung = SoLuotDaDung + 1 WHERE MaVoucher = @MaVC";
                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlVC,
                        new SqlParameter("@MaVC", hd.MaVoucher.Value));
                }
            });

            return soHoaDon;
        }

        // Thêm khách hàng mới vào bảng KhachHang, trả về MaKhachHang vừa tạo.
        public int ThemKhachHang(string hoTen, string sdt)
        {
            const string sqlCheck = "SELECT COUNT(1) FROM dbo.KhachHang WHERE SoDienThoai = @sdt";
            int daTonTai = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sqlCheck, new SqlParameter("@sdt", sdt)));
            if (daTonTai > 0)
                throw new Exception("Số điện thoại này đã tồn tại trong hệ thống!");

            const string sqlInsert = @"
                INSERT INTO dbo.KhachHang (HoTen, SoDienThoai, DiemTichLuy)
                VALUES (@hoTen, @sdt, 0);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            return Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sqlInsert,
                new SqlParameter("@hoTen", hoTen),
                new SqlParameter("@sdt", sdt)));
        }
    }
}