// Lớp truy cập dữ liệu XuatHuyDAL
// Chức năng:
// - Lấy các lô còn tồn (hạn gần nhất trước) và số phiếu xuất hủy kế tiếp để hiển thị.
// - Lưu phiếu xuất hủy trong một giao dịch: kiểm tra số phiếu chưa bị dùng, thêm phiếu và chi tiết, trừ tồn lô.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO.Kho;

namespace VPharma.DAL.Kho
{
    // Lớp truy cập dữ liệu cho màn hình Lập phiếu xuất hủy.
    public class XuatHuyDAL
    {
        // Lấy các lô còn tồn, hạn sử dụng gần nhất xếp trước.
        public List<LoHangDTO> LayLoConTon()
        {
            const string sql = @"
                SELECT l.MaLo, l.SoLo, s.TenSanPham, l.HanSuDung, l.GiaNhap, l.SoLuongTon
                FROM dbo.LoHang l
                INNER JOIN dbo.SanPham s ON l.MaSanPham = s.MaSanPham
                WHERE l.SoLuongTon > 0
                ORDER BY l.HanSuDung";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql);
            List<LoHangDTO> danhSach = new List<LoHangDTO>();
            foreach (DataRow row in dt.Rows)
                danhSach.Add(MapLoHang(row));
            return danhSach;
        }

        // Số phiếu xuất hủy kế tiếp (XH + 5 chữ số) để hiển thị trên màn hình.
        public string LaySoPhieuMoi()
        {
            const string sql = "SELECT MAX(SoPhieu) FROM dbo.PhieuXuatHuy";

            object soLonNhat = DataProvider.Instance.ExecuteScalar(sql);
            if (soLonNhat == null || soLonNhat == DBNull.Value)
                return "XH" + 1.ToString("D5");

            int so = int.Parse(Convert.ToString(soLonNhat).Substring(2)); // bỏ chữ "XH"
            return "XH" + (so + 1).ToString("D5");
        }

        // Lưu phiếu xuất hủy và trừ tồn các lô trong một giao dịch.
        // Số phiếu do màn hình lấy trước bằng LaySoPhieuMoi; nếu quầy khác vừa dùng số này thì báo lỗi và hoàn tác.
        public void LuuPhieu(string soPhieu, DateTime ngayLap, int maNhanVien, string ghiChu,
                             decimal tongGiaTri, List<ChiTietHuyDTO> dsHuy)
        {
            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                const string sqlDaDung = "SELECT COUNT(*) FROM dbo.PhieuXuatHuy WITH (UPDLOCK, HOLDLOCK) WHERE SoPhieu = @SoPhieu";
                int daDung = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlDaDung,
                    new SqlParameter("@SoPhieu", soPhieu)));
                if (daDung > 0)
                    throw new InvalidOperationException("Số phiếu " + soPhieu + " đã được dùng, hãy bấm Phiếu mới để lấy số khác.");

                const string sqlPhieu = @"
                    INSERT INTO dbo.PhieuXuatHuy (SoPhieu, NgayLap, MaNhanVien, TongGiaTri, GhiChu)
                    VALUES (@SoPhieu, @NgayLap, @MaNhanVien, @TongGiaTri, @GhiChu);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                int maPhieuHuy = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlPhieu,
                    new SqlParameter("@SoPhieu", soPhieu),
                    new SqlParameter("@NgayLap", ngayLap),
                    new SqlParameter("@MaNhanVien", maNhanVien),
                    new SqlParameter("@TongGiaTri", tongGiaTri),
                    new SqlParameter("@GhiChu", string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim())));

                const string sqlChiTiet = @"
                    INSERT INTO dbo.ChiTietXuatHuy (MaPhieuHuy, MaLo, SoLuong, GiaNhap, LyDo)
                    VALUES (@MaPhieuHuy, @MaLo, @SoLuong, @GiaNhap, @LyDo)";

                foreach (ChiTietHuyDTO dong in dsHuy)
                {
                    TruTon(conn, tran, dong.MaLo, dong.SoLuong);

                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlChiTiet,
                        new SqlParameter("@MaPhieuHuy", maPhieuHuy),
                        new SqlParameter("@MaLo", dong.MaLo),
                        new SqlParameter("@SoLuong", dong.SoLuong),
                        new SqlParameter("@GiaNhap", dong.GiaNhap),
                        new SqlParameter("@LyDo", dong.LyDo));
                }
            });
        }

        // Trừ tồn của lô; lô không đủ tồn thì hủy cả giao dịch.
        private static void TruTon(SqlConnection conn, SqlTransaction tran, int maLo, int soLuong)
        {
            const string sql = @"
                UPDATE dbo.LoHang SET SoLuongTon = SoLuongTon - @SoLuong
                WHERE MaLo = @MaLo AND SoLuongTon >= @SoLuong";

            int soDong = DataProvider.Instance.ExecuteNonQuery(conn, tran, sql,
                new SqlParameter("@SoLuong", soLuong),
                new SqlParameter("@MaLo", maLo));
            if (soDong == 0)
                throw new InvalidOperationException("Số lượng hủy vượt quá tồn của lô.");
        }

        // Chuyển một dòng lô hàng thành LoHangDTO.
        private static LoHangDTO MapLoHang(DataRow row)
        {
            return new LoHangDTO
            {
                MaLo = Convert.ToInt32(row["MaLo"]),
                SoLo = Convert.ToString(row["SoLo"]),
                TenSanPham = Convert.ToString(row["TenSanPham"]),
                HanSuDung = Convert.ToDateTime(row["HanSuDung"]),
                GiaNhap = Convert.ToDecimal(row["GiaNhap"]),
                SoLuongTon = Convert.ToInt32(row["SoLuongTon"])
            };
        }
    }
}
