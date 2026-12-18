// Lớp truy cập dữ liệu TraHangDAL
// Chức năng:
// - Đọc tham số hệ thống, tra hóa đơn gốc theo số hóa đơn và các dòng hàng có thể trả.
// - Lưu phiếu trả hàng trong một giao dịch: sinh số phiếu, thêm phiếu và chi tiết, tăng số lượng đã trả,
//   nhập lại kho hàng nguyên vẹn, trừ điểm khách hàng.
// - Mọi lệnh SQL chạy qua DataProvider.

using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using VPharma.DTO;

namespace VPharma.DAL
{
    // Lớp truy cập dữ liệu cho màn hình Khách trả hàng.
    public class TraHangDAL
    {
        // Đọc giá trị một tham số hệ thống; không có thì trả về giá trị mặc định.
        public string LayThamSo(string maThamSo, string macDinh)
        {
            const string sql = "SELECT GiaTri FROM dbo.ThamSoHeThong WHERE MaThamSo = @MaThamSo";

            object giaTri = DataProvider.Instance.ExecuteScalar(sql, new SqlParameter("@MaThamSo", maThamSo));
            if (giaTri == null || giaTri == DBNull.Value) return macDinh;
            return Convert.ToString(giaTri);
        }

        // Tìm hóa đơn gốc theo số hóa đơn; không có thì trả về null.
        public HoaDonTraDTO LayHoaDon(string soHoaDon)
        {
            const string sql = @"
                SELECT h.MaHoaDon, h.SoHoaDon, h.NgayLap, h.MaKhachHang,
                       ISNULL(k.HoTen, N'Khách lẻ') AS TenKhachHang, h.TrangThai
                FROM dbo.HoaDon h
                LEFT JOIN dbo.KhachHang k ON k.MaKhachHang = h.MaKhachHang
                WHERE h.SoHoaDon = @SoHoaDon";

            DataTable dt = DataProvider.Instance.ExecuteQuery(sql, new SqlParameter("@SoHoaDon", soHoaDon));
            if (dt.Rows.Count == 0) return null;
            return MapHoaDonTra(dt.Rows[0]);
        }

        // Lấy các dòng của hóa đơn kèm đơn giá hoàn thực tế: chia số tiền khách đã trả theo tỷ lệ thành tiền từng dòng.
        public List<ChiTietTraDTO> LayChiTiet(int maHoaDon)
        {
            const string sqlDong = @"
                SELECT ct.MaCTHD, ct.MaLo, s.TenSanPham, s.LaThuocKeDon, ct.SoLuong, ct.SoLuongDaTra,
                       ct.SoLuong * ct.DonGia - ISNULL(ct.TienGiam, 0) AS ThanhTien
                FROM dbo.ChiTietHoaDon ct
                INNER JOIN dbo.LoHang l ON ct.MaLo = l.MaLo
                INNER JOIN dbo.SanPham s ON l.MaSanPham = s.MaSanPham
                WHERE ct.MaHoaDon = @MaHoaDon
                ORDER BY ct.MaCTHD";
            const string sqlDaTra = "SELECT TongThanhToan FROM dbo.HoaDon WHERE MaHoaDon = @MaHoaDon";

            DataTable dtDong = DataProvider.Instance.ExecuteQuery(sqlDong, new SqlParameter("@MaHoaDon", maHoaDon));
            object daTra = DataProvider.Instance.ExecuteScalar(sqlDaTra, new SqlParameter("@MaHoaDon", maHoaDon));
            if (daTra == null || daTra == DBNull.Value)
                throw new InvalidOperationException("Không tìm thấy hóa đơn.");
            decimal khachDaTra = Convert.ToDecimal(daTra);

            decimal tongCacDong = 0;
            foreach (DataRow row in dtDong.Rows)
                tongCacDong += Convert.ToDecimal(row["ThanhTien"]);

            List<ChiTietTraDTO> ketQua = new List<ChiTietTraDTO>();
            foreach (DataRow row in dtDong.Rows)
            {
                decimal thanhTien = Convert.ToDecimal(row["ThanhTien"]);
                int soLuong = Convert.ToInt32(row["SoLuong"]);

                decimal tienThucTra = 0;
                if (tongCacDong > 0)
                    tienThucTra = thanhTien * khachDaTra / tongCacDong;

                ChiTietTraDTO dong = MapChiTietTra(row);
                dong.DonGiaHoan = Math.Round(tienThucTra / soLuong, 4);
                ketQua.Add(dong);
            }
            return ketQua;
        }

        // Lưu phiếu trả hàng trong một giao dịch; trả về số phiếu vừa tạo.
        public string LuuPhieuTra(HoaDonTraDTO hd, List<ChiTietTraDTO> dsTra, string lyDo,
                                  decimal tongTienHoan, int diemThuHoi, int maNhanVien, string tinhTrangNguyenVen)
        {
            string soPhieu = null;

            DataProvider.Instance.ExecuteTransaction((conn, tran) =>
            {
                soPhieu = TaoSoPhieu(conn, tran);

                const string sqlPhieu = @"
                    INSERT INTO dbo.PhieuTraHang (SoPhieu, MaHoaDon, MaNhanVien, NgayTra, TongTienHoan, DiemThuHoi, LyDo)
                    VALUES (@SoPhieu, @MaHoaDon, @MaNhanVien, @NgayTra, @TongTienHoan, @DiemThuHoi, @LyDo);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";
                int maPhieuTra = Convert.ToInt32(DataProvider.Instance.ExecuteScalar(conn, tran, sqlPhieu,
                    new SqlParameter("@SoPhieu", soPhieu),
                    new SqlParameter("@MaHoaDon", hd.MaHoaDon),
                    new SqlParameter("@MaNhanVien", maNhanVien),
                    new SqlParameter("@NgayTra", DateTime.Now),
                    new SqlParameter("@TongTienHoan", tongTienHoan),
                    new SqlParameter("@DiemThuHoi", diemThuHoi),
                    new SqlParameter("@LyDo", lyDo)));

                const string sqlChiTiet = @"
                    INSERT INTO dbo.ChiTietTraHang (MaPhieuTra, MaCTHD, SoLuongTra, TienHoan, TinhTrangHang, DaNhapLaiKho)
                    VALUES (@MaPhieuTra, @MaCTHD, @SoLuongTra, @TienHoan, @TinhTrangHang, @DaNhapLaiKho)";

                foreach (ChiTietTraDTO dong in dsTra)
                {
                    bool nguyenVen = dong.TinhTrang == tinhTrangNguyenVen;

                    TangSoLuongDaTra(conn, tran, dong);

                    DataProvider.Instance.ExecuteNonQuery(conn, tran, sqlChiTiet,
                        new SqlParameter("@MaPhieuTra", maPhieuTra),
                        new SqlParameter("@MaCTHD", dong.MaCTHD),
                        new SqlParameter("@SoLuongTra", dong.SoLuongTra),
                        new SqlParameter("@TienHoan", dong.TienHoan),
                        new SqlParameter("@TinhTrangHang", dong.TinhTrang),
                        new SqlParameter("@DaNhapLaiKho", nguyenVen));

                    if (nguyenVen) CongTon(conn, tran, dong.MaLo, dong.SoLuongTra);
                }

                if (hd.MaKhachHang != null) TruDiem(conn, tran, hd.MaKhachHang.Value, diemThuHoi);
            });

            return soPhieu;
        }

        // Sinh số phiếu trả kế tiếp (TH + 5 chữ số); khóa bảng tới hết giao dịch để hai quầy không trùng số.
        private static string TaoSoPhieu(SqlConnection conn, SqlTransaction tran)
        {
            const string sql = "SELECT MAX(SoPhieu) FROM dbo.PhieuTraHang WITH (UPDLOCK, HOLDLOCK)";

            object soLonNhat = DataProvider.Instance.ExecuteScalar(conn, tran, sql);
            if (soLonNhat == null || soLonNhat == DBNull.Value)
                return "TH00001";

            int so = int.Parse(Convert.ToString(soLonNhat).Substring(2));
            return "TH" + (so + 1).ToString("D5");
        }

        // Tăng số lượng đã trả của dòng hóa đơn; vượt quá số đã mua thì hủy cả giao dịch.
        private static void TangSoLuongDaTra(SqlConnection conn, SqlTransaction tran, ChiTietTraDTO dong)
        {
            const string sql = @"
                UPDATE dbo.ChiTietHoaDon SET SoLuongDaTra = SoLuongDaTra + @SoLuongTra
                WHERE MaCTHD = @MaCTHD AND SoLuongDaTra + @SoLuongTra <= SoLuong";

            int soDong = DataProvider.Instance.ExecuteNonQuery(conn, tran, sql,
                new SqlParameter("@SoLuongTra", dong.SoLuongTra),
                new SqlParameter("@MaCTHD", dong.MaCTHD));
            if (soDong == 0)
                throw new InvalidOperationException("Số lượng trả của \"" + dong.TenSanPham + "\" vượt quá số đã mua.");
        }

        // Cộng lại tồn cho lô khi hàng trả còn nguyên vẹn.
        private static void CongTon(SqlConnection conn, SqlTransaction tran, int maLo, int soLuong)
        {
            const string sql = "UPDATE dbo.LoHang SET SoLuongTon = SoLuongTon + @SoLuong WHERE MaLo = @MaLo";

            DataProvider.Instance.ExecuteNonQuery(conn, tran, sql,
                new SqlParameter("@SoLuong", soLuong),
                new SqlParameter("@MaLo", maLo));
        }

        // Trừ điểm tích lũy đã cộng cho phần hàng trả, không để điểm âm.
        private static void TruDiem(SqlConnection conn, SqlTransaction tran, int maKhachHang, int diem)
        {
            const string sql = @"
                UPDATE dbo.KhachHang
                SET DiemTichLuy = CASE WHEN DiemTichLuy - @Diem < 0 THEN 0 ELSE DiemTichLuy - @Diem END
                WHERE MaKhachHang = @MaKhachHang";

            DataProvider.Instance.ExecuteNonQuery(conn, tran, sql,
                new SqlParameter("@Diem", diem),
                new SqlParameter("@MaKhachHang", maKhachHang));
        }

        // Chuyển một dòng kết quả tra hóa đơn thành HoaDonTraDTO.
        private static HoaDonTraDTO MapHoaDonTra(DataRow row)
        {
            return new HoaDonTraDTO
            {
                MaHoaDon = Convert.ToInt32(row["MaHoaDon"]),
                SoHoaDon = Convert.ToString(row["SoHoaDon"]),
                NgayLap = Convert.ToDateTime(row["NgayLap"]),
                MaKhachHang = row["MaKhachHang"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["MaKhachHang"]),
                TenKhachHang = Convert.ToString(row["TenKhachHang"]),
                TrangThai = Convert.ToString(row["TrangThai"])
            };
        }

        // Chuyển một dòng chi tiết hóa đơn thành ChiTietTraDTO (chưa có đơn giá hoàn).
        private static ChiTietTraDTO MapChiTietTra(DataRow row)
        {
            return new ChiTietTraDTO
            {
                MaCTHD = Convert.ToInt32(row["MaCTHD"]),
                MaLo = Convert.ToInt32(row["MaLo"]),
                TenSanPham = Convert.ToString(row["TenSanPham"]),
                KeDon = Convert.ToBoolean(row["LaThuocKeDon"]),
                DaMua = Convert.ToInt32(row["SoLuong"]),
                DaTra = Convert.ToInt32(row["SoLuongDaTra"])
            };
        }
    }
}
