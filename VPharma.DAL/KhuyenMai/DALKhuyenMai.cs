using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO.KhuyenMai;

namespace VPharma.DAL.KhuyenMai
{
    public class KhuyenMaiDAL
    {
        private readonly string _connStr = ConfigurationManager.ConnectionStrings["VPharmaConn"].ConnectionString;

        public DataTable LayTatCaKhuyenMai()
        {
            string sql = @"
                SELECT 
                    MaKhuyenMai,
                    TenKhuyenMai AS [Tên chương trình],
                    LoaiApDung AS [Loại],
                    CASE 
                        WHEN HinhThucGiam = N'Phần trăm' THEN CAST(CAST(GiaTriGiam AS INT) AS NVARCHAR(20)) + N'%'
                        ELSE FORMAT(GiaTriGiam, 'N0') + N'₫'
                    END AS [Giảm],
                    FORMAT(TuNgay, 'dd/MM') + N' – ' + FORMAT(DenNgay, 'dd/MM') AS [Thời gian],
                    CASE 
                        WHEN DangBat = 0 THEN N'Đã tắt'
                        WHEN GETDATE() < TuNgay THEN N'Sắp diễn ra'
                        WHEN GETDATE() > DenNgay THEN N'Đã kết thúc'
                        ELSE N'Đang chạy'
                    END AS [TT],
                    LoaiApDung, HinhThucGiam, GiaTriGiam, GiamToiDa, TuNgay, DenNgay, DangBat
                FROM dbo.KhuyenMai
                ORDER BY DenNgay DESC";

            using (var da = new SqlDataAdapter(sql, _connStr))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable LayTatCaVoucher()
        {
            string sql = "SELECT * FROM dbo.Voucher ORDER BY DenNgay DESC";
            using (var da = new SqlDataAdapter(sql, _connStr))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void BatTatKhuyenMai(int maKM, bool dangBat)
        {
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand("UPDATE dbo.KhuyenMai SET DangBat = @Bat WHERE MaKhuyenMai = @Ma", conn))
            {
                cmd.Parameters.AddWithValue("@Bat", dangBat);
                cmd.Parameters.AddWithValue("@Ma", maKM);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void LuuKhuyenMai(KhuyenMaiDTO km)
        {
            string sql = km.MaKhuyenMai == 0
                ? @"INSERT INTO dbo.KhuyenMai (TenKhuyenMai, LoaiApDung, HinhThucGiam, GiaTriGiam, GiamToiDa, DonToiThieu, TuNgay, DenNgay, DangBat)
                    VALUES (@Ten, @Loai, @HinhThuc, @GiaTri, @ToiDa, @DonMin, @Tu, @Den, @Bat)"
                : @"UPDATE dbo.KhuyenMai SET TenKhuyenMai=@Ten, LoaiApDung=@Loai, HinhThucGiam=@HinhThuc,
                    GiaTriGiam=@GiaTri, GiamToiDa=@ToiDa, DonToiThieu=@DonMin, TuNgay=@Tu, DenNgay=@Den, DangBat=@Bat
                    WHERE MaKhuyenMai=@Ma";
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (km.MaKhuyenMai != 0) cmd.Parameters.AddWithValue("@Ma", km.MaKhuyenMai);
                cmd.Parameters.AddWithValue("@Ten", km.TenKhuyenMai);
                cmd.Parameters.AddWithValue("@Loai", km.LoaiApDung);
                cmd.Parameters.AddWithValue("@HinhThuc", km.HinhThucGiam);
                cmd.Parameters.AddWithValue("@GiaTri", km.GiaTriGiam);
                cmd.Parameters.AddWithValue("@ToiDa", (object)km.GiamToiDa ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@DonMin", (object)km.DonToiThieu ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Tu", km.TuNgay.Date);
                cmd.Parameters.AddWithValue("@Den", km.DenNgay.Date);
                cmd.Parameters.AddWithValue("@Bat", km.DangBat);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
        public DataTable LaySanPhamTheoKhuyenMai(int maKhuyenMai)
        {
            string sql = @"
        SELECT sp.TenSanPham
        FROM dbo.KhuyenMaiSanPham kmsp
        INNER JOIN dbo.SanPham sp ON kmsp.MaSanPham = sp.MaSanPham
        WHERE kmsp.MaKhuyenMai = @MaKM
        ORDER BY sp.TenSanPham";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@MaKM", maKhuyenMai);
                var da = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // ===== Dùng cho Bán hàng =====

        // Các KM "Sản phẩm" đang bật, còn hiệu lực hôm nay và áp dụng cho sản phẩm này
        public DataTable LayKMSanPhamDangChay(int maSanPham)
        {
            string sql = @"
                SELECT km.MaKhuyenMai, km.TenKhuyenMai, km.HinhThucGiam, km.GiaTriGiam, km.GiamToiDa
                FROM dbo.KhuyenMai km
                INNER JOIN dbo.KhuyenMaiSanPham kmsp ON kmsp.MaKhuyenMai = km.MaKhuyenMai
                WHERE kmsp.MaSanPham = @MaSP
                  AND km.LoaiApDung = N'Sản phẩm'
                  AND km.DangBat = 1
                  AND CAST(GETDATE() AS DATE) BETWEEN km.TuNgay AND km.DenNgay";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            using (var da = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddWithValue("@MaSP", maSanPham);
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Các KM "Đơn hàng" đang bật và còn hiệu lực hôm nay
        public DataTable LayKMDonHangDangChay()
        {
            string sql = @"
                SELECT MaKhuyenMai, TenKhuyenMai, HinhThucGiam, GiaTriGiam, GiamToiDa, DonToiThieu
                FROM dbo.KhuyenMai
                WHERE LoaiApDung = N'Đơn hàng'
                  AND DangBat = 1
                  AND CAST(GETDATE() AS DATE) BETWEEN TuNgay AND DenNgay";

            using (var da = new SqlDataAdapter(sql, _connStr))
            {
                var dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Voucher dùng được: đúng mã, đang bật, còn hạn, còn lượt. Không có thì trả về null.
        public VoucherDTO LayVoucherTheoCode(string maCode)
        {
            if (string.IsNullOrWhiteSpace(maCode)) return null;

            string sql = @"
                SELECT MaVoucher, MaCode, HinhThucGiam, GiaTriGiam, GiamToiDa, DonToiThieu,
                       SoLuotToiDa, SoLuotDaDung, TuNgay, DenNgay, DangBat
                FROM dbo.Voucher
                WHERE MaCode = @Code
                  AND DangBat = 1
                  AND CAST(GETDATE() AS DATE) BETWEEN TuNgay AND DenNgay
                  AND SoLuotDaDung < SoLuotToiDa";

            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@Code", SqlDbType.VarChar, 20).Value = maCode.Trim();
                conn.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return new VoucherDTO
                    {
                        MaVoucher = (int)rd["MaVoucher"],
                        MaCode = rd["MaCode"].ToString(),
                        HinhThucGiam = rd["HinhThucGiam"].ToString(),
                        GiaTriGiam = (decimal)rd["GiaTriGiam"],
                        GiamToiDa = rd["GiamToiDa"] == DBNull.Value ? (decimal?)null : (decimal)rd["GiamToiDa"],
                        DonToiThieu = (decimal)rd["DonToiThieu"],
                        SoLuotToiDa = (int)rd["SoLuotToiDa"],
                        SoLuotDaDung = (int)rd["SoLuotDaDung"],
                        TuNgay = (DateTime)rd["TuNgay"],
                        DenNgay = (DateTime)rd["DenNgay"],
                        DangBat = (bool)rd["DangBat"]
                    };
                }
            }
        }
    }
}