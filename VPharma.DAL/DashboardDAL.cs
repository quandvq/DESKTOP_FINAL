using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    public class DashboardDAL
    {
        public string LayThongTinKetNoi()
        {
            var setting = ConfigurationManager.ConnectionStrings["VPharmaConn"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                return "Chưa cấu hình kết nối";

            var builder = new SqlConnectionStringBuilder(setting.ConnectionString);
            return "Máy chủ: " + builder.DataSource + " · " + builder.InitialCatalog;
        }

        public int LayNgayCanhBaoHSD()
        {
            const string sql = @"SELECT GiaTri FROM dbo.ThamSoHeThong WHERE MaThamSo = @MaThamSo";
            object val = DataProvider.Instance.ExecuteScalar(
                sql, new SqlParameter("@MaThamSo", SqlDbType.VarChar, 50) { Value = "NGAY_CANH_BAO_HSD" });

            int soNgay;
            return (val != null && val != DBNull.Value && int.TryParse(Convert.ToString(val), out soNgay))
                ? soNgay : 90;
        }

        public List<string> LayQuyenTheoVaiTro(int maVaiTro)
        {
            const string sql = @"
                SELECT cn.MaCode
                FROM dbo.PhanQuyen pq
                INNER JOIN dbo.ChucNang cn ON cn.MaChucNang = pq.MaChucNang
                WHERE pq.MaVaiTro = @MaVaiTro AND pq.DuocPhep = 1";

            DataTable dt = DataProvider.Instance.ExecuteQuery(
                sql, new SqlParameter("@MaVaiTro", SqlDbType.Int) { Value = maVaiTro });

            var ds = new List<string>();
            foreach (DataRow row in dt.Rows)
                ds.Add(Convert.ToString(row["MaCode"]));
            return ds;
        }

        public DashboardThongKeDTO LayDuLieuThongKeTho(DateTime ngayHienTai, int ngayCanhBao)
        {
            var kq = new DashboardThongKeDTO { NgayCanhBao = ngayCanhBao };

            // 1. Doanh thu & hóa đơn hôm nay / hôm qua
            const string sqlHoaDon = @"
                SELECT
                    ISNULL(SUM(CASE WHEN CAST(NgayLap AS DATE) = @Ngay THEN TongThanhToan ELSE 0 END), 0) AS DoanhThuHomNay,
                    ISNULL(SUM(CASE WHEN CAST(NgayLap AS DATE) = DATEADD(DAY, -1, @Ngay) THEN TongThanhToan ELSE 0 END), 0) AS DoanhThuHomQua,
                    ISNULL(SUM(CASE WHEN CAST(NgayLap AS DATE) = @Ngay THEN 1 ELSE 0 END), 0) AS SoHoaDonHomNay
                FROM dbo.HoaDon
                WHERE TrangThai = @TrangThaiDaThanhToan";

            DataTable dtHd = DataProvider.Instance.ExecuteQuery(
                sqlHoaDon,
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngayHienTai.Date },
                new SqlParameter("@TrangThaiDaThanhToan", SqlDbType.NVarChar, 20) { Value = AppConstants.TrangThaiDaThanhToan });

            if (dtHd.Rows.Count > 0)
            {
                DataRow r = dtHd.Rows[0];
                kq.DoanhThuHomNay = Convert.ToDecimal(r["DoanhThuHomNay"]);
                kq.DoanhThuHomQua = Convert.ToDecimal(r["DoanhThuHomQua"]);
                kq.SoHoaDonHomNay = Convert.ToInt32(r["SoHoaDonHomNay"]);
            }

            // 2. Khách hàng mới hôm nay
            const string sqlKhachMoi = @"SELECT COUNT(*) FROM dbo.KhachHang WHERE CAST(NgayTao AS DATE) = @Ngay";
            kq.SoKhachMoiHomNay = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(
                sqlKhachMoi, new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngayHienTai.Date }));

            // 3. Sản phẩm sắp hết hàng (tồn bán được <= mức tối thiểu)
            const string sqlSapHetHang = @"
                SELECT COUNT(*)
                FROM dbo.SanPham sp
                WHERE sp.TrangThai = @TrangThaiDangKD
                  AND ISNULL((
                        SELECT SUM(l.SoLuongTon) FROM dbo.LoHang l
                        WHERE l.MaSanPham = sp.MaSanPham AND l.HanSuDung >= @Ngay
                  ), 0) <= sp.MucTonToiThieu";

            kq.SoSanPhamSapHetHang = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(
                sqlSapHetHang,
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngayHienTai.Date },
                new SqlParameter("@TrangThaiDangKD", SqlDbType.NVarChar, 20) { Value = AppConstants.TrangThaiDangKinhDoanh }));

            // 4. Lô sắp hết hạn và lô đã hết hạn
            const string sqlHanDung = @"
                SELECT
                    ISNULL(SUM(CASE WHEN SoLuongTon > 0 AND HanSuDung >= @Ngay
                                     AND DATEDIFF(DAY, @Ngay, HanSuDung) <= @NgayCanhBao THEN 1 ELSE 0 END), 0) AS SapHetHan,
                    ISNULL(SUM(CASE WHEN SoLuongTon > 0 AND HanSuDung < @Ngay THEN 1 ELSE 0 END), 0) AS DaHetHan
                FROM dbo.LoHang";

            DataTable dtHan = DataProvider.Instance.ExecuteQuery(
                sqlHanDung,
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngayHienTai.Date },
                new SqlParameter("@NgayCanhBao", SqlDbType.Int) { Value = ngayCanhBao });

            if (dtHan.Rows.Count > 0)
            {
                kq.SoLoSapHetHan = Convert.ToInt32(dtHan.Rows[0]["SapHetHan"]);
                kq.SoLoDaHetHan = Convert.ToInt32(dtHan.Rows[0]["DaHetHan"]);
            }

            return kq;
        }

        public Dictionary<DateTime, decimal> LayDoanhThu7NgayTho(DateTime ngayHienTai)
        {
            const string sql = @"
                SELECT CAST(NgayLap AS DATE) AS Ngay, SUM(TongThanhToan) AS DoanhThu
                FROM dbo.HoaDon
                WHERE TrangThai = @TrangThaiDaThanhToan
                  AND CAST(NgayLap AS DATE) BETWEEN DATEADD(DAY, -6, @Ngay) AND @Ngay
                GROUP BY CAST(NgayLap AS DATE)";

            DataTable dt = DataProvider.Instance.ExecuteQuery(
                sql,
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngayHienTai.Date },
                new SqlParameter("@TrangThaiDaThanhToan", SqlDbType.NVarChar, 20) { Value = AppConstants.TrangThaiDaThanhToan });

            var map = new Dictionary<DateTime, decimal>();
            foreach (DataRow row in dt.Rows)
                map[Convert.ToDateTime(row["Ngay"]).Date] = Convert.ToDecimal(row["DoanhThu"]);
            return map;
        }

        public List<CanhBaoKhoDTO> LayDuLieuCanhBaoTho(DateTime ngayHienTai, int ngayCanhBao)
        {
            const string sql = @"
                SELECT
                    sp.TenSanPham,
                    l.SoLo,
                    l.HanSuDung,
                    l.SoLuongTon,
                    sp.MucTonToiThieu,
                    DATEDIFF(DAY, @Ngay, l.HanSuDung) AS SoNgayConLai,
                    CASE WHEN l.HanSuDung < @Ngay THEN 'HET_HAN' ELSE 'SAP_HET_HAN' END AS LoaiCanhBao
                FROM dbo.LoHang l
                INNER JOIN dbo.SanPham sp ON sp.MaSanPham = l.MaSanPham
                WHERE l.SoLuongTon > 0
                  AND DATEDIFF(DAY, @Ngay, l.HanSuDung) <= @NgayCanhBao

                UNION ALL

                SELECT
                    sp.TenSanPham,
                    NULL AS SoLo,
                    NULL AS HanSuDung,
                    ISNULL((
                        SELECT SUM(l2.SoLuongTon) FROM dbo.LoHang l2
                        WHERE l2.MaSanPham = sp.MaSanPham AND l2.HanSuDung >= @Ngay
                    ), 0) AS SoLuongTon,
                    sp.MucTonToiThieu,
                    0 AS SoNgayConLai,
                    'SAP_HET_HANG' AS LoaiCanhBao
                FROM dbo.SanPham sp
                WHERE sp.TrangThai = @TrangThaiDangKD
                  AND ISNULL((
                        SELECT SUM(l2.SoLuongTon) FROM dbo.LoHang l2
                        WHERE l2.MaSanPham = sp.MaSanPham AND l2.HanSuDung >= @Ngay
                  ), 0) <= sp.MucTonToiThieu";

            DataTable dt = DataProvider.Instance.ExecuteQuery(
                sql,
                new SqlParameter("@Ngay", SqlDbType.Date) { Value = ngayHienTai.Date },
                new SqlParameter("@NgayCanhBao", SqlDbType.Int) { Value = ngayCanhBao },
                new SqlParameter("@TrangThaiDangKD", SqlDbType.NVarChar, 20) { Value = AppConstants.TrangThaiDangKinhDoanh });

            var ds = new List<CanhBaoKhoDTO>();
            foreach (DataRow row in dt.Rows)
            {
                ds.Add(new CanhBaoKhoDTO
                {
                    TenSanPham = Convert.ToString(row["TenSanPham"]),
                    SoLo = row["SoLo"] == DBNull.Value ? null : Convert.ToString(row["SoLo"]),
                    HanSuDung = row["HanSuDung"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["HanSuDung"]),
                    SoLuongTon = Convert.ToInt32(row["SoLuongTon"]),
                    MucTonToiThieu = Convert.ToInt32(row["MucTonToiThieu"]),
                    SoNgayConLai = Convert.ToInt32(row["SoNgayConLai"]),
                    LoaiCanhBao = Convert.ToString(row["LoaiCanhBao"])
                });
            }
            return ds;
        }
    }
}