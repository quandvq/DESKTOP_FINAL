using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class DashboardDAL
    {
        // Lấy số ngày cảnh báo hạn sử dụng từ ThamSoHeThong (mặc định 90)
        public int LayNgayCanhBaoHSD()
        {
            const string sql = @"
                SELECT GiaTri
                FROM dbo.ThamSoHeThong
                WHERE MaThamSo = @MaThamSo";

            object val = DataProvider.Instance.ExecuteScalar(
                sql,
                new SqlParameter("@MaThamSo", SqlDbType.VarChar, 50) { Value = "NGAY_CANH_BAO_HSD" });

            int soNgay;
            if (val != null && val != DBNull.Value && int.TryParse(Convert.ToString(val), out soNgay))
                return soNgay;

            return 90;
        }

        // Lấy danh sách mã chức năng được phép của vai trò từ bảng PhanQuyen
        public List<string> LayQuyenTheoVaiTro(int maVaiTro)
        {
            const string sql = @"
                SELECT cn.MaCode
                FROM dbo.PhanQuyen pq
                INNER JOIN dbo.ChucNang cn ON cn.MaChucNang = pq.MaChucNang
                WHERE pq.MaVaiTro = @MaVaiTro AND pq.DuocPhep = 1";

            DataTable dt = DataProvider.Instance.ExecuteQuery(
                sql,
                new SqlParameter("@MaVaiTro", SqlDbType.Int) { Value = maVaiTro });

            var ds = new List<string>();
            foreach (DataRow row in dt.Rows)
            {
                ds.Add(Convert.ToString(row["MaCode"]));
            }
            return ds;
        }

        public DashboardThongKeDTO LayThongKeTongQuan(int ngayCanhBao)
        {
            var kq = new DashboardThongKeDTO();

            // 1. Doanh thu & số hóa đơn hôm nay / hôm qua (chỉ tính hóa đơn Đã thanh toán)
            const string sqlHoaDon = @"
                SELECT
                    ISNULL(SUM(CASE WHEN CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE) THEN TongThanhToan ELSE 0 END), 0) AS DoanhThuHomNay,
                    ISNULL(SUM(CASE WHEN CAST(NgayLap AS DATE) = DATEADD(DAY, -1, CAST(GETDATE() AS DATE)) THEN TongThanhToan ELSE 0 END), 0) AS DoanhThuHomQua,
                    ISNULL(SUM(CASE WHEN CAST(NgayLap AS DATE) = CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END), 0) AS SoHoaDonHomNay
                FROM dbo.HoaDon
                WHERE TrangThai = @TrangThaiDaThanhToan";

            DataTable dtHd = DataProvider.Instance.ExecuteQuery(
                sqlHoaDon,
                new SqlParameter("@TrangThaiDaThanhToan", SqlDbType.NVarChar, 20)
                { Value = AppConstants.TrangThaiDaThanhToan });

            if (dtHd.Rows.Count > 0)
            {
                DataRow r = dtHd.Rows[0];
                kq.DoanhThuHomNay = Convert.ToDecimal(r["DoanhThuHomNay"]);
                decimal doanhThuHomQua = Convert.ToDecimal(r["DoanhThuHomQua"]);
                kq.SoHoaDonHomNay = Convert.ToInt32(r["SoHoaDonHomNay"]);

                if (doanhThuHomQua > 0)
                    kq.PhanTramSoVoiHomQua = (double)((kq.DoanhThuHomNay - doanhThuHomQua) / doanhThuHomQua * 100);
                else
                    kq.PhanTramSoVoiHomQua = kq.DoanhThuHomNay > 0 ? 100 : 0;
            }

            // 2. Khách hàng mới hôm nay
            const string sqlKhachMoi = @"
                SELECT COUNT(*)
                FROM dbo.KhachHang
                WHERE CAST(NgayTao AS DATE) = CAST(GETDATE() AS DATE)";

            kq.SoKhachMoiHomNay = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(sqlKhachMoi));

            // 3. Số sản phẩm sắp hết hàng (tồn bán được <= mức tối thiểu)
            const string sqlSapHetHang = @"
                SELECT COUNT(*)
                FROM dbo.SanPham sp
                WHERE sp.TrangThai = @TrangThaiDangKD
                  AND ISNULL((
                        SELECT SUM(l.SoLuongTon)
                        FROM dbo.LoHang l
                        WHERE l.MaSanPham = sp.MaSanPham
                          AND l.HanSuDung >= CAST(GETDATE() AS DATE)
                  ), 0) <= sp.MucTonToiThieu";

            kq.SoSanPhamSapHetHang = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(
                sqlSapHetHang,
                new SqlParameter("@TrangThaiDangKD", SqlDbType.NVarChar, 20)
                { Value = AppConstants.TrangThaiDangKinhDoanh }));

            // 4. Số lô sắp hết hạn (<= ngayCanhBao) và số lô đã hết hạn
            const string sqlHanDung = @"
                SELECT
                    ISNULL(SUM(CASE WHEN SoLuongTon > 0
                                     AND HanSuDung >= CAST(GETDATE() AS DATE)
                                     AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), HanSuDung) <= @NgayCanhBao
                                    THEN 1 ELSE 0 END), 0) AS SapHetHan,
                    ISNULL(SUM(CASE WHEN SoLuongTon > 0
                                     AND HanSuDung < CAST(GETDATE() AS DATE)
                                    THEN 1 ELSE 0 END), 0) AS DaHetHan
                FROM dbo.LoHang";

            DataTable dtHan = DataProvider.Instance.ExecuteQuery(
                sqlHanDung,
                new SqlParameter("@NgayCanhBao", SqlDbType.Int) { Value = ngayCanhBao });

            if (dtHan.Rows.Count > 0)
            {
                kq.SoLoSapHetHan = Convert.ToInt32(dtHan.Rows[0]["SapHetHan"]);
                kq.SoLoDaHetHan = Convert.ToInt32(dtHan.Rows[0]["DaHetHan"]);
            }

            return kq;
        }

        public List<DoanhThuNgayDTO> LayDoanhThu7NgayGanNhat()
        {
            const string sql = @"
                SELECT CAST(NgayLap AS DATE) AS Ngay, SUM(TongThanhToan) AS DoanhThu
                FROM dbo.HoaDon
                WHERE TrangThai = @TrangThaiDaThanhToan
                  AND CAST(NgayLap AS DATE) >= DATEADD(DAY, -6, CAST(GETDATE() AS DATE))
                GROUP BY CAST(NgayLap AS DATE)";

            DataTable dt = DataProvider.Instance.ExecuteQuery(
                sql,
                new SqlParameter("@TrangThaiDaThanhToan", SqlDbType.NVarChar, 20)
                { Value = AppConstants.TrangThaiDaThanhToan });

            var map = new Dictionary<DateTime, decimal>();
            foreach (DataRow row in dt.Rows)
            {
                DateTime ngay = Convert.ToDateTime(row["Ngay"]).Date;
                map[ngay] = Convert.ToDecimal(row["DoanhThu"]);
            }

            var ds = new List<DoanhThuNgayDTO>();
            for (int i = 6; i >= 0; i--)
            {
                DateTime ngay = DateTime.Today.AddDays(-i);
                ds.Add(new DoanhThuNgayDTO
                {
                    Ngay = ngay,
                    ThuHienThi = DoiThuTiengViet(ngay.DayOfWeek),
                    DoanhThu = map.ContainsKey(ngay) ? map[ngay] : 0
                });
            }
            return ds;
        }

        public List<CanhBaoKhoDTO> LayDanhSachCanhBaoKho(int ngayCanhBao)
        {
            const string sql = @"
                SELECT TOP 15 * FROM (
                    SELECT
                        sp.TenSanPham,
                        l.SoLo,
                        l.HanSuDung,
                        l.SoLuongTon,
                        DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) AS SoNgayConLai,
                        CASE
                            WHEN l.HanSuDung < CAST(GETDATE() AS DATE) THEN 'HET_HAN'
                            ELSE 'SAP_HET_HAN'
                        END AS LoaiCanhBao
                    FROM dbo.LoHang l
                    INNER JOIN dbo.SanPham sp ON sp.MaSanPham = l.MaSanPham
                    WHERE l.SoLuongTon > 0
                      AND DATEDIFF(DAY, CAST(GETDATE() AS DATE), l.HanSuDung) <= @NgayCanhBao

                    UNION ALL

                    SELECT
                        sp.TenSanPham,
                        NULL AS SoLo,
                        NULL AS HanSuDung,
                        ISNULL((
                            SELECT SUM(l2.SoLuongTon)
                            FROM dbo.LoHang l2
                            WHERE l2.MaSanPham = sp.MaSanPham
                              AND l2.HanSuDung >= CAST(GETDATE() AS DATE)
                        ), 0) AS SoLuongTon,
                        9999 AS SoNgayConLai,
                        'SAP_HET_HANG' AS LoaiCanhBao
                    FROM dbo.SanPham sp
                    WHERE sp.TrangThai = @TrangThaiDangKD
                      AND ISNULL((
                            SELECT SUM(l2.SoLuongTon)
                            FROM dbo.LoHang l2
                            WHERE l2.MaSanPham = sp.MaSanPham
                              AND l2.HanSuDung >= CAST(GETDATE() AS DATE)
                      ), 0) <= sp.MucTonToiThieu
                ) AS T
                ORDER BY T.SoNgayConLai ASC, T.SoLuongTon ASC";

            DataTable dt = DataProvider.Instance.ExecuteQuery(
                sql,
                new SqlParameter("@NgayCanhBao", SqlDbType.Int) { Value = ngayCanhBao },
                new SqlParameter("@TrangThaiDangKD", SqlDbType.NVarChar, 20)
                { Value = AppConstants.TrangThaiDangKinhDoanh });

            var ds = new List<CanhBaoKhoDTO>();
            foreach (DataRow row in dt.Rows)
            {
                int ton = Convert.ToInt32(row["SoLuongTon"]);
                DateTime? hanSuDung = row["HanSuDung"] == DBNull.Value
                    ? (DateTime?)null
                    : Convert.ToDateTime(row["HanSuDung"]);
                string soLo = row["SoLo"] == DBNull.Value ? "—" : Convert.ToString(row["SoLo"]);
                string loai = Convert.ToString(row["LoaiCanhBao"]);

                string trangThai;
                int mau;

                if (loai == "HET_HAN")
                {
                    trangThai = "Đã hết hạn";
                    mau = 1; // Đỏ
                }
                else if (loai == "SAP_HET_HAN")
                {
                    int soNgay = Convert.ToInt32(row["SoNgayConLai"]);
                    trangThai = "Còn " + soNgay + " ngày";
                    mau = soNgay <= 30 ? 2 : 3; // <= 30 ngày: Cam, còn lại: Vàng
                }
                else
                {
                    trangThai = ton == 0 ? "Hết hàng" : "Tồn ≤ mức tối thiểu";
                    mau = ton == 0 ? 1 : 2; // Hết hàng: Đỏ, dưới/bằng tối thiểu: Cam
                }

                ds.Add(new CanhBaoKhoDTO
                {
                    TenSanPham = Convert.ToString(row["TenSanPham"]),
                    SoLo = soLo,
                    HanSuDung = hanSuDung,
                    SoLuongTon = ton,
                    TrangThaiCanhBao = trangThai,
                    LoaiCanhBao = loai,
                    MauCanhBao = mau
                });
            }

            return ds;
        }

        private string DoiThuTiengViet(DayOfWeek thu)
        {
            switch (thu)
            {
                case DayOfWeek.Monday: return "T2";
                case DayOfWeek.Tuesday: return "T3";
                case DayOfWeek.Wednesday: return "T4";
                case DayOfWeek.Thursday: return "T5";
                case DayOfWeek.Friday: return "T6";
                case DayOfWeek.Saturday: return "T7";
                default: return "CN";
            }
        }
    }
}