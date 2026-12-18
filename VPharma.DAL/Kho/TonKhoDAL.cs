using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class TonKhoDAL
    {
        // Số ngày cảnh báo hạn dùng, lấy từ ThamSoHeThong (mặc định 90).
        public int LayNgayCanhBao()
        {
            const string sql = @"
                SELECT GiaTri
                FROM ThamSoHeThong
                WHERE MaThamSo = @MaThamSo";

            object ketQua = DataProvider.Instance.ExecuteScalar(
                sql, new SqlParameter("@MaThamSo", SqlDbType.VarChar, 50)
                { Value = "NGAY_CANH_BAO_HSD" });

            int soNgay;
            if (ketQua != null && ketQua != DBNull.Value &&
                int.TryParse(Convert.ToString(ketQua), out soNgay))
                return soNgay;

            return 90;
        }

        // Danh sách nhóm cho combobox.
        public List<NhomDTO> LayDanhSachNhom()
        {
            const string sql = @"
                SELECT MaNhom, TenNhom
                FROM NhomSanPham
                ORDER BY TenNhom";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);
            List<NhomDTO> danhSach = new List<NhomDTO>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(new NhomDTO
                {
                    MaNhom = Convert.ToInt32(row["MaNhom"]),
                    TenNhom = Convert.ToString(row["TenNhom"])
                });
            }
            return danhSach;
        }

        // Tham số tìm kiếm dùng chung cho các tab.
        // Chọn nhóm cha sẽ bao gồm sản phẩm thuộc nhóm con trực tiếp.
        private SqlParameter[] TaoThamSoLoc(string tuKhoa, int? maNhom)
        {
            SqlParameter pTuKhoa = new SqlParameter("@TuKhoa", SqlDbType.NVarChar, 200);
            pTuKhoa.Value = string.IsNullOrWhiteSpace(tuKhoa)
                ? (object)DBNull.Value : tuKhoa.Trim();

            SqlParameter pMaNhom = new SqlParameter("@MaNhom", SqlDbType.Int);
            pMaNhom.Value = maNhom.HasValue
                ? (object)maNhom.Value : DBNull.Value;

            return new SqlParameter[] { pTuKhoa, pMaNhom };
        }

        private string DieuKienLoc(string aliasSanPham, string aliasNhom)
        {
            return @"
                AND (@TuKhoa IS NULL
                     OR " + aliasSanPham + @".TenSanPham LIKE N'%' + @TuKhoa + N'%'
                     OR " + aliasSanPham + @".MaVach LIKE '%' + @TuKhoa + '%')
                AND (@MaNhom IS NULL
                     OR " + aliasSanPham + @".MaNhom = @MaNhom
                     OR " + aliasNhom + @".MaNhomCha = @MaNhom)";
        }

        // ===== Tab 1: Theo sản phẩm =====
        public List<TonKhoSanPhamDTO> LayTheoSanPham(string tuKhoa, int? maNhom)
        {
            string sql = @"
                SELECT
                    sp.MaSanPham,
                    sp.TenSanPham,
                    nh.TenNhom,
                    sp.MucTonToiThieu,
                    ISNULL((
                        SELECT SUM(l.SoLuongTon)
                        FROM LoHang l
                        WHERE l.MaSanPham = sp.MaSanPham
                          AND l.HanSuDung >= CAST(GETDATE() AS DATE)
                    ), 0) AS TonBanDuoc,
                    ISNULL((
                        SELECT SUM(l.SoLuongTon)
                        FROM LoHang l
                        WHERE l.MaSanPham = sp.MaSanPham
                          AND l.HanSuDung < CAST(GETDATE() AS DATE)
                    ), 0) AS TonHetHan
                FROM SanPham sp
                INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                WHERE sp.TrangThai = N'Đang kinh doanh'
                " + DieuKienLoc("sp", "nh") + @"
                ORDER BY sp.TenSanPham";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, TaoThamSoLoc(tuKhoa, maNhom));
            List<TonKhoSanPhamDTO> danhSach = new List<TonKhoSanPhamDTO>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(new TonKhoSanPhamDTO
                {
                    MaSanPham = Convert.ToInt32(row["MaSanPham"]),
                    TenSanPham = Convert.ToString(row["TenSanPham"]),
                    TenNhom = Convert.ToString(row["TenNhom"]),
                    MucTonToiThieu = Convert.ToInt32(row["MucTonToiThieu"]),
                    TonBanDuoc = Convert.ToInt32(row["TonBanDuoc"]),
                    TonHetHan = Convert.ToInt32(row["TonHetHan"])
                });
            }
            return danhSach;
        }

        // ===== Tab 2: Theo lô =====
        public List<TonKhoLoDTO> LayTheoLo(string tuKhoa, int? maNhom)
        {
            string sql = @"
                SELECT
                    l.MaLo,
                    sp.TenSanPham,
                    l.SoLo,
                    l.HanSuDung,
                    l.SoLuongTon,
                    l.GiaNhap,
                    (
                        SELECT MIN(pn.NgayNhap)
                        FROM ChiTietPhieuNhap ct
                        INNER JOIN PhieuNhap pn ON pn.MaPhieuNhap = ct.MaPhieuNhap
                        WHERE ct.MaLo = l.MaLo
                    ) AS NgayNhap
                FROM LoHang l
                INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                WHERE l.SoLuongTon > 0
                " + DieuKienLoc("sp", "nh") + @"
                ORDER BY l.HanSuDung";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, TaoThamSoLoc(tuKhoa, maNhom));
            List<TonKhoLoDTO> danhSach = new List<TonKhoLoDTO>();

            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(new TonKhoLoDTO
                {
                    MaLo = Convert.ToInt32(row["MaLo"]),
                    TenSanPham = Convert.ToString(row["TenSanPham"]),
                    SoLo = Convert.ToString(row["SoLo"]),
                    HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                    NgayNhap = row["NgayNhap"] == DBNull.Value
                        ? (DateTime?)null : Convert.ToDateTime(row["NgayNhap"]),
                    SoLuongTon = Convert.ToInt32(row["SoLuongTon"]),
                    GiaNhap = Convert.ToDecimal(row["GiaNhap"])
                });
            }
            return danhSach;
        }

        // ===== Tab 4: Lịch sử nhập – xuất (mỗi nguồn lấy 100 dòng mới nhất) =====
        public List<LichSuKhoDTO> LayLichSu(string tuKhoa, int? maNhom)
        {
            List<LichSuKhoDTO> ketQua = new List<LichSuKhoDTO>();
            SqlParameter[] thamSo;
            DataTable dt;

            // 1. Nhập kho (+)
            string sqlNhap = @"
                SELECT TOP 100
                    pn.NgayNhap AS Ngay, N'Nhập kho' AS Loai,
                    pn.SoPhieu AS SoChungTu, sp.TenSanPham, l.SoLo,
                    ct.SoLuong AS SoLuong
                FROM ChiTietPhieuNhap ct
                INNER JOIN PhieuNhap pn ON pn.MaPhieuNhap = ct.MaPhieuNhap
                INNER JOIN LoHang l ON l.MaLo = ct.MaLo
                INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                WHERE 1 = 1 " + DieuKienLoc("sp", "nh") + @"
                ORDER BY pn.NgayNhap DESC";
            thamSo = TaoThamSoLoc(tuKhoa, maNhom);
            dt = DataProvider.Instance.ExecuteQuery(sqlNhap, thamSo);
            ThemLichSu(ketQua, dt);

            // 2. Bán hàng (-), bỏ qua hóa đơn đã hủy.
            string sqlBan = @"
                SELECT TOP 100
                    hd.NgayLap AS Ngay, N'Bán hàng' AS Loai,
                    hd.SoHoaDon AS SoChungTu, sp.TenSanPham, l.SoLo,
                    -ct.SoLuong AS SoLuong
                FROM ChiTietHoaDon ct
                INNER JOIN HoaDon hd ON hd.MaHoaDon = ct.MaHoaDon
                INNER JOIN LoHang l ON l.MaLo = ct.MaLo
                INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                WHERE hd.TrangThai = N'Đã thanh toán' " + DieuKienLoc("sp", "nh") + @"
                ORDER BY hd.NgayLap DESC";
            thamSo = TaoThamSoLoc(tuKhoa, maNhom);
            dt = DataProvider.Instance.ExecuteQuery(sqlBan, thamSo);
            ThemLichSu(ketQua, dt);

            // 3. Xuất hủy (-).
            string sqlHuy = @"
                SELECT TOP 100
                    ph.NgayLap AS Ngay, N'Xuất hủy' AS Loai,
                    ph.SoPhieu AS SoChungTu, sp.TenSanPham, l.SoLo,
                    -ct.SoLuong AS SoLuong
                FROM ChiTietXuatHuy ct
                INNER JOIN PhieuXuatHuy ph ON ph.MaPhieuHuy = ct.MaPhieuHuy
                INNER JOIN LoHang l ON l.MaLo = ct.MaLo
                INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                WHERE 1 = 1 " + DieuKienLoc("sp", "nh") + @"
                ORDER BY ph.NgayLap DESC";
            thamSo = TaoThamSoLoc(tuKhoa, maNhom);
            dt = DataProvider.Instance.ExecuteQuery(sqlHuy, thamSo);
            ThemLichSu(ketQua, dt);

            // 4. Khách trả hàng nguyên vẹn đã nhập lại kho (+).
            string sqlTra = @"
                SELECT TOP 100
                    pt.NgayTra AS Ngay, N'Khách trả hàng' AS Loai,
                    pt.SoPhieu AS SoChungTu, sp.TenSanPham, l.SoLo,
                    tr.SoLuongTra AS SoLuong
                FROM ChiTietTraHang tr
                INNER JOIN PhieuTraHang pt ON pt.MaPhieuTra = tr.MaPhieuTra
                INNER JOIN ChiTietHoaDon cthd ON cthd.MaCTHD = tr.MaCTHD
                INNER JOIN LoHang l ON l.MaLo = cthd.MaLo
                INNER JOIN SanPham sp ON sp.MaSanPham = l.MaSanPham
                INNER JOIN NhomSanPham nh ON nh.MaNhom = sp.MaNhom
                WHERE tr.DaNhapLaiKho = 1 " + DieuKienLoc("sp", "nh") + @"
                ORDER BY pt.NgayTra DESC";
            thamSo = TaoThamSoLoc(tuKhoa, maNhom);
            dt = DataProvider.Instance.ExecuteQuery(sqlTra, thamSo);
            ThemLichSu(ketQua, dt);

            ketQua.Sort(delegate(LichSuKhoDTO a, LichSuKhoDTO b)
            {
                return b.Ngay.CompareTo(a.Ngay);
            });
            if (ketQua.Count > 200)
                ketQua.RemoveRange(200, ketQua.Count - 200);

            return ketQua;
        }

        private void ThemLichSu(List<LichSuKhoDTO> danhSach, DataTable dt)
        {
            foreach (DataRow row in dt.Rows)
            {
                danhSach.Add(new LichSuKhoDTO
                {
                    Ngay = Convert.ToDateTime(row["Ngay"]),
                    Loai = Convert.ToString(row["Loai"]),
                    SoChungTu = Convert.ToString(row["SoChungTu"]),
                    TenSanPham = Convert.ToString(row["TenSanPham"]),
                    SoLo = Convert.ToString(row["SoLo"]),
                    SoLuong = Convert.ToInt32(row["SoLuong"])
                });
            }
        }
    }
}
