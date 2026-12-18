// Lớp truy cập dữ liệu BaoCaoDAL
// Chức năng:
// - Tổng hợp số liệu cho 5 báo cáo: doanh thu theo ngày (kèm tiền trả hàng), doanh số theo nhân viên,
//   sản phẩm bán chạy, tồn kho theo lô, nhập hàng theo nhà cung cấp.
// - Đọc tham số hệ thống dùng khi lập báo cáo.
// - Mọi lệnh SQL chạy qua DataProvider. Khoảng thời gian luôn là [tu, truocNgay).

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    // Lớp truy cập dữ liệu cho màn hình Báo cáo.
    public class BaoCaoDAL
    {
        // Số hóa đơn và doanh thu theo từng ngày, chỉ tính hóa đơn có trạng thái cho trước.
        public List<DoanhThuDTO> LayBanHang(DateTime tu, DateTime truocNgay, string trangThai)
        {
            const string sql = @"
                SELECT CAST(h.NgayLap AS DATE) AS Ngay,
                       COUNT(*) AS SoHoaDon,
                       SUM(h.TongThanhToan) AS DoanhThu
                FROM dbo.HoaDon h
                WHERE h.NgayLap >= @Tu AND h.NgayLap < @TruocNgay AND h.TrangThai = @TrangThai
                GROUP BY CAST(h.NgayLap AS DATE)";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@Tu", tu),
                new SqlParameter("@TruocNgay", truocNgay),
                new SqlParameter("@TrangThai", trangThai));

            List<DoanhThuDTO> danhSach = new List<DoanhThuDTO>();
            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapDoanhThuBan(row));
            return danhSach;
        }

        // Tổng tiền hoàn cho khách theo từng ngày trả hàng.
        public List<DoanhThuDTO> LayTraHang(DateTime tu, DateTime truocNgay)
        {
            const string sql = @"
                SELECT CAST(p.NgayTra AS DATE) AS Ngay,
                       SUM(p.TongTienHoan) AS TraHang
                FROM dbo.PhieuTraHang p
                WHERE p.NgayTra >= @Tu AND p.NgayTra < @TruocNgay
                GROUP BY CAST(p.NgayTra AS DATE)";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@Tu", tu),
                new SqlParameter("@TruocNgay", truocNgay));

            List<DoanhThuDTO> danhSach = new List<DoanhThuDTO>();
            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapDoanhThuTra(row));
            return danhSach;
        }

        // Số hóa đơn và doanh thu theo nhân viên, doanh thu cao xếp trước.
        public List<BaoCaoNhanVienDTO> LayTheoNhanVien(DateTime tu, DateTime truocNgay, string trangThai)
        {
            const string sql = @"
                SELECT nv.HoTen AS TenNhanVien,
                       COUNT(*) AS SoHoaDon,
                       SUM(h.TongThanhToan) AS DoanhThu
                FROM dbo.HoaDon h
                INNER JOIN dbo.NhanVien nv ON h.MaNhanVien = nv.MaNhanVien
                WHERE h.NgayLap >= @Tu AND h.NgayLap < @TruocNgay AND h.TrangThai = @TrangThai
                GROUP BY nv.MaNhanVien, nv.HoTen
                ORDER BY SUM(h.TongThanhToan) DESC";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@Tu", tu),
                new SqlParameter("@TruocNgay", truocNgay),
                new SqlParameter("@TrangThai", trangThai));

            List<BaoCaoNhanVienDTO> danhSach = new List<BaoCaoNhanVienDTO>();
            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapNhanVien(row));
            return danhSach;
        }

        // 20 sản phẩm bán chạy nhất (đã trừ số lượng khách trả), số lượng cao xếp trước.
        public List<BaoCaoBanChayDTO> LayBanChay(DateTime tu, DateTime truocNgay, string trangThai)
        {
            const string sql = @"
                SELECT TOP 20
                       s.TenSanPham,
                       SUM(ct.SoLuong - ct.SoLuongDaTra) AS SoLuongBan,
                       SUM((ct.SoLuong - ct.SoLuongDaTra) * ct.DonGia) AS DoanhThu
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.HoaDon h ON ct.MaHoaDon = h.MaHoaDon
                INNER JOIN dbo.LoHang l ON ct.MaLo = l.MaLo
                INNER JOIN dbo.SanPham s ON l.MaSanPham = s.MaSanPham
                WHERE h.NgayLap >= @Tu AND h.NgayLap < @TruocNgay AND h.TrangThai = @TrangThai
                GROUP BY s.MaSanPham, s.TenSanPham
                ORDER BY SUM(ct.SoLuong - ct.SoLuongDaTra) DESC";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@Tu", tu),
                new SqlParameter("@TruocNgay", truocNgay),
                new SqlParameter("@TrangThai", trangThai));

            List<BaoCaoBanChayDTO> danhSach = new List<BaoCaoBanChayDTO>();
            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapBanChay(row));
            return danhSach;
        }

        // Tồn kho theo lô còn hàng, hạn sử dụng gần nhất xếp trước.
        public List<BaoCaoTonKhoDTO> LayTonKho()
        {
            const string sql = @"
                SELECT s.TenSanPham, l.SoLo, l.HanSuDung, l.SoLuongTon,
                       l.SoLuongTon * l.GiaNhap AS GiaTri
                FROM dbo.LoHang l
                INNER JOIN dbo.SanPham s ON l.MaSanPham = s.MaSanPham
                WHERE l.SoLuongTon > 0
                ORDER BY l.HanSuDung";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);
            List<BaoCaoTonKhoDTO> danhSach = new List<BaoCaoTonKhoDTO>();
            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapTonKho(row));
            return danhSach;
        }

        // Số phiếu nhập và tổng tiền nhập theo nhà cung cấp, tổng tiền cao xếp trước.
        public List<BaoCaoNhapHangDTO> LayNhapHang(DateTime tu, DateTime truocNgay)
        {
            const string sql = @"
                SELECT n.TenNCC,
                       COUNT(*) AS SoPhieu,
                       SUM(p.TongTien) AS TongTien
                FROM dbo.PhieuNhap p
                INNER JOIN dbo.NhaCungCap n ON p.MaNCC = n.MaNCC
                WHERE p.NgayNhap >= @Tu AND p.NgayNhap < @TruocNgay
                GROUP BY n.MaNCC, n.TenNCC
                ORDER BY SUM(p.TongTien) DESC";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql,
                new SqlParameter("@Tu", tu),
                new SqlParameter("@TruocNgay", truocNgay));

            List<BaoCaoNhapHangDTO> danhSach = new List<BaoCaoNhapHangDTO>();
            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapNhapHang(row));
            return danhSach;
        }

        // Đọc giá trị một tham số hệ thống; không có thì trả về null.
        public string LayThamSo(string maThamSo)
        {
            const string sql = "SELECT GiaTri FROM dbo.ThamSoHeThong WHERE MaThamSo = @MaThamSo";

            object giaTri = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@MaThamSo", maThamSo));
            if (giaTri == null || giaTri == DBNull.Value) return null;
            return Convert.ToString(giaTri);
        }

        // Chuyển một dòng doanh thu bán hàng theo ngày thành DoanhThuDTO.
        private static DoanhThuDTO MapDoanhThuBan(DataRow row)
        {
            return new DoanhThuDTO
            {
                Ngay = Convert.ToDateTime(row["Ngay"]),
                SoHoaDon = Convert.ToInt32(row["SoHoaDon"]),
                DoanhThu = Convert.ToDecimal(row["DoanhThu"])
            };
        }

        // Chuyển một dòng tiền trả hàng theo ngày thành DoanhThuDTO.
        private static DoanhThuDTO MapDoanhThuTra(DataRow row)
        {
            return new DoanhThuDTO
            {
                Ngay = Convert.ToDateTime(row["Ngay"]),
                TraHang = Convert.ToDecimal(row["TraHang"])
            };
        }

        // Chuyển một dòng doanh số nhân viên thành BaoCaoNhanVienDTO.
        private static BaoCaoNhanVienDTO MapNhanVien(DataRow row)
        {
            return new BaoCaoNhanVienDTO
            {
                TenNhanVien = Convert.ToString(row["TenNhanVien"]),
                SoHoaDon = Convert.ToInt32(row["SoHoaDon"]),
                DoanhThu = Convert.ToDecimal(row["DoanhThu"])
            };
        }

        // Chuyển một dòng sản phẩm bán chạy thành BaoCaoBanChayDTO.
        private static BaoCaoBanChayDTO MapBanChay(DataRow row)
        {
            return new BaoCaoBanChayDTO
            {
                TenSanPham = Convert.ToString(row["TenSanPham"]),
                SoLuongBan = Convert.ToInt32(row["SoLuongBan"]),
                DoanhThu = Convert.ToDecimal(row["DoanhThu"])
            };
        }

        // Chuyển một dòng tồn kho theo lô thành BaoCaoTonKhoDTO.
        private static BaoCaoTonKhoDTO MapTonKho(DataRow row)
        {
            return new BaoCaoTonKhoDTO
            {
                TenSanPham = Convert.ToString(row["TenSanPham"]),
                SoLo = Convert.ToString(row["SoLo"]),
                HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                SoLuongTon = Convert.ToInt32(row["SoLuongTon"]),
                GiaTri = Convert.ToDecimal(row["GiaTri"])
            };
        }

        // Chuyển một dòng nhập hàng theo nhà cung cấp thành BaoCaoNhapHangDTO.
        private static BaoCaoNhapHangDTO MapNhapHang(DataRow row)
        {
            return new BaoCaoNhapHangDTO
            {
                TenNCC = Convert.ToString(row["TenNCC"]),
                SoPhieu = Convert.ToInt32(row["SoPhieu"]),
                TongTien = Convert.ToDecimal(row["TongTien"])
            };
        }
    }
}
