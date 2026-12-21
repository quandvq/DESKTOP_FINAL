using System;
using System.Collections.Generic;
using System.Data;
using VPharma.DAL.BanHang;
using VPharma.DAL.KhuyenMai;
using VPharma.DTO.BanHang;
using VPharma.DTO.KhuyenMai;

namespace VPharma.BLL.BanHang
{
    public class BanHangBLL
    {
        private readonly BanHangDAL _dal = new BanHangDAL();
        private readonly KhuyenMaiDAL _kmDal = new KhuyenMaiDAL();

        // ===== Chuyển khoản (VietQR) =====
        // Tài khoản nhận tiền; null nếu ThamSoHeThong chưa cấu hình đủ hoặc sai định dạng.
        public TaiKhoanNhanTienDTO LayTaiKhoanNhanTien()
        {
            var ts = new Dictionary<string, string>();
            foreach (DataRow r in _dal.LayThamSoChuyenKhoan().Rows)
                ts[r["MaThamSo"].ToString()] = r["GiaTri"].ToString().Trim();

            string ten, bin, soTk, chuTk;
            ts.TryGetValue("NGAN_HANG_TEN", out ten);
            ts.TryGetValue("NGAN_HANG_BIN", out bin);
            ts.TryGetValue("NGAN_HANG_SO_TK", out soTk);
            ts.TryGetValue("NGAN_HANG_CHU_TK", out chuTk);
            if (string.IsNullOrEmpty(bin) || string.IsNullOrEmpty(soTk)) return null;

            return new TaiKhoanNhanTienDTO
            {
                TenNganHang = string.IsNullOrEmpty(ten) ? "Mã ngân hàng " + bin : ten,
                MaBin = bin,
                SoTaiKhoan = soTk,
                TenChuTaiKhoan = chuTk ?? ""
            };
        }

        // Nội dung chuyển khoản cho một lần thanh toán: "VPHARMA yyMMddHHmmss" (số hóa đơn chỉ có sau khi lưu).
        public string TaoNoiDungChuyenKhoan(DateTime thoiDiem)
        {
            return "VPHARMA " + thoiDiem.ToString("yyMMddHHmmss");
        }

        public string TaoChuoiVietQR(TaiKhoanNhanTienDTO tk, decimal soTien, string noiDung)
        {
            return VietQR.TaoChuoi(tk.MaBin, tk.SoTaiKhoan, soTien, noiDung);
        }

        // ===== In hóa đơn =====
        public HoaDonInDTO LayHoaDonDeIn(string soHoaDon)
        {
            return TaoHoaDonIn(_dal.LayDauHoaDonDeIn(null, soHoaDon));
        }

        public HoaDonInDTO LayHoaDonDeIn(int maHoaDon)
        {
            return TaoHoaDonIn(_dal.LayDauHoaDonDeIn(maHoaDon, null));
        }

        private HoaDonInDTO TaoHoaDonIn(DataTable dtDau)
        {
            if (dtDau.Rows.Count == 0) return null;
            DataRow r = dtDau.Rows[0];
            var hd = new HoaDonInDTO
            {
                TenNhaThuoc = r["TenNhaThuoc"] == DBNull.Value ? "Nhà thuốc V-Pharma" : r["TenNhaThuoc"].ToString(),
                DiaChiNhaThuoc = r["DiaChiNhaThuoc"] == DBNull.Value ? null : r["DiaChiNhaThuoc"].ToString(),
                MaHoaDon = (int)r["MaHoaDon"],
                SoHoaDon = r["SoHoaDon"].ToString(),
                NgayLap = (DateTime)r["NgayLap"],
                TenNhanVien = r["TenNhanVien"].ToString(),
                TenKhachHang = r["TenKhachHang"] == DBNull.Value ? null : r["TenKhachHang"].ToString(),
                SoDienThoaiKhach = r["SoDienThoai"] == DBNull.Value ? null : r["SoDienThoai"].ToString(),
                TongTienHang = Convert.ToDecimal(r["TongTienHang"]),
                TienGiamKhuyenMai = Convert.ToDecimal(r["TienGiamKhuyenMai"]),
                TenKhuyenMai = r["TenKhuyenMai"] == DBNull.Value ? null : r["TenKhuyenMai"].ToString(),
                TienGiamVoucher = Convert.ToDecimal(r["TienGiamVoucher"]),
                MaVoucher = r["MaCode"] == DBNull.Value ? null : r["MaCode"].ToString(),
                TongThanhToan = Convert.ToDecimal(r["TongThanhToan"]),
                PhuongThucTT = r["PhuongThucTT"].ToString(),
                TienKhachDua = Convert.ToDecimal(r["TienKhachDua"]),
                TienThoi = Convert.ToDecimal(r["TienThoi"]),
                DiemCong = Convert.ToInt32(r["DiemCong"]),
                TrangThai = r["TrangThai"].ToString()
            };

            foreach (DataRow d in _dal.LayDongHoaDonDeIn(hd.MaHoaDon).Rows)
            {
                hd.Dong.Add(new HoaDonInDongDTO
                {
                    TenSanPham = d["TenSanPham"].ToString(),
                    SoLo = d["SoLo"].ToString(),
                    SoLuong = Convert.ToInt32(d["SoLuong"]),
                    DonGia = Convert.ToDecimal(d["DonGia"]),
                    TienGiam = Convert.ToDecimal(d["TienGiam"]),
                    ThanhTien = Convert.ToDecimal(d["ThanhTien"])
                });
            }
            return hd;
        }

        // Số dòng tối đa của danh sách gợi ý khi gõ tìm sản phẩm.
        public const int SO_DONG_GOI_Y = 10;

        // Gợi ý sản phẩm khi gõ (từ 2 ký tự). Thoát ký tự đại diện của LIKE để gõ "%" hay "_" vẫn tìm đúng chữ đó.
        public List<GoiYSanPhamDTO> GoiYSanPham(string tuKhoa)
        {
            var ds = new List<GoiYSanPhamDTO>();
            tuKhoa = (tuKhoa ?? "").Trim();
            if (tuKhoa.Length < 2) return ds;

            string kw = tuKhoa.Replace("[", "[[]").Replace("%", "[%]").Replace("_", "[_]");
            foreach (DataRow r in _dal.GoiYSanPham(kw, SO_DONG_GOI_Y).Rows)
            {
                ds.Add(new GoiYSanPhamDTO
                {
                    MaSanPham = (int)r["MaSanPham"],
                    MaVach = r["MaVach"].ToString(),
                    TenSanPham = r["TenSanPham"].ToString(),
                    GiaBan = (decimal)r["GiaBan"],
                    LaThuocKeDon = (bool)r["LaThuocKeDon"],
                    TonBanDuoc = Convert.ToInt32(r["TonBanDuoc"]),
                    HanGanNhat = (DateTime)r["HanGanNhat"]
                });
            }
            return ds;
        }

        // Thêm đúng sản phẩm đã chọn trong danh sách gợi ý (lô FEFO của sản phẩm đó).
        public GioHangItemDTO TimSanPhamThemVaoGio(int maSanPham)
        {
            return TaoDongGioHang(_dal.TimSanPhamFEFOTheoMa(maSanPham));
        }

        public GioHangItemDTO TimSanPhamThemVaoGio(string tuKhoa)
        {
            return TaoDongGioHang(_dal.TimSanPhamFEFO(tuKhoa));
        }

        private GioHangItemDTO TaoDongGioHang(DataTable dt)
        {
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            var item = new GioHangItemDTO
            {
                MaSanPham = (int)r["MaSanPham"],
                MaVach = r["MaVach"].ToString(),
                TenSanPham = r["TenSanPham"].ToString(),
                LaThuocKeDon = (bool)r["LaThuocKeDon"],
                MaLo = (int)r["MaLo"],
                SoLo = r["SoLo"].ToString(),
                HanSuDung = (DateTime)r["HanSuDung"],
                TonKhoLo = (int)r["SoLuongTon"],
                SoLuong = 1,
                DonGia = (decimal)r["GiaBan"]
            };

            TinhKhuyenMaiDong(item);
            return item;
        }

        // Tính mức giảm KM sản phẩm cao nhất cho 1 dòng
        public void TinhKhuyenMaiDong(GioHangItemDTO item)
        {
            decimal tienGoc = item.SoLuong * item.DonGia;
            DataTable dtKM = _kmDal.LayKMSanPhamDangChay(item.MaSanPham);
            decimal maxGiam = 0;
            int? maKM = null;

            foreach (DataRow r in dtKM.Rows)
            {
                string hinhThuc = r["HinhThucGiam"].ToString();
                decimal giaTri = (decimal)r["GiaTriGiam"];
                decimal? toiDa = r["GiamToiDa"] == DBNull.Value ? (decimal?)null : (decimal)r["GiamToiDa"];

                decimal giam = hinhThuc == "Phần trăm" ? Math.Round(tienGoc * giaTri / 100m, 0) : giaTri * item.SoLuong;
                if (toiDa.HasValue && giam > toiDa.Value) giam = toiDa.Value;

                if (giam > maxGiam)
                {
                    maxGiam = giam;
                    maKM = (int)r["MaKhuyenMai"];
                }
            }

            item.GiamGiaDong = Math.Min(maxGiam, tienGoc);
            item.MaKhuyenMaiSP = maKM;
        }

        // Tính KM đơn hàng tốt nhất (không cộng dồn với Voucher)
        public (int? MaKM, decimal TienGiam, string TenKM) TinhKMDonHangTotNhat(decimal tongTienSauKMSP)
        {
            DataTable dt = _kmDal.LayKMDonHangDangChay();
            decimal maxGiam = 0;
            int? maKM = null;
            string tenKM = "";

            foreach (DataRow r in dt.Rows)
            {
                decimal donMin = r["DonToiThieu"] == DBNull.Value ? 0 : (decimal)r["DonToiThieu"];
                if (tongTienSauKMSP < donMin) continue;

                string hinhThuc = r["HinhThucGiam"].ToString();
                decimal giaTri = (decimal)r["GiaTriGiam"];
                decimal? toiDa = r["GiamToiDa"] == DBNull.Value ? (decimal?)null : (decimal)r["GiamToiDa"];

                decimal giam = hinhThuc == "Phần trăm" ? Math.Round(tongTienSauKMSP * giaTri / 100m, 0) : giaTri;
                if (toiDa.HasValue && giam > toiDa.Value) giam = toiDa.Value;

                if (giam > maxGiam)
                {
                    maxGiam = giam;
                    maKM = (int)r["MaKhuyenMai"];
                    tenKM = r["TenKhuyenMai"].ToString();
                }
            }

            return (maKM, maxGiam, tenKM);
        }

        public (VoucherDTO Voucher, decimal TienGiam) KiemTraVoucher(string code, decimal tongTienHang)
        {
            var vc = _kmDal.LayVoucherTheoCode(code);
            if (vc == null) throw new Exception("Mã voucher không tồn tại, đã tắt hoặc hết hạn/lượt dùng.");
            if (tongTienHang < vc.DonToiThieu)
                throw new Exception($"Voucher {vc.MaCode} yêu cầu đơn tối thiểu {vc.DonToiThieu:N0} ₫.");

            decimal giam = vc.HinhThucGiam == "Phần trăm"
                ? Math.Round(tongTienHang * vc.GiaTriGiam / 100m, 0)
                : vc.GiaTriGiam;

            if (vc.GiamToiDa.HasValue && giam > vc.GiamToiDa.Value) giam = vc.GiamToiDa.Value;
            return (vc, giam);
        }

        public DataTable TimKhachHang(string sdt) => _dal.TimKhachHangTheoSDT(sdt);

        public string ThanhToan(HoaDonDTO hd, List<GioHangItemDTO> gioHang)
        {
            if (gioHang.Count == 0) throw new Exception("Giỏ hàng đang trống.");
            if (hd.PhuongThucTT == "Tiền mặt" && hd.TienKhachDua < hd.TongThanhToan)
                throw new Exception("Số tiền khách đưa chưa đủ.");

            // Quy ước: 10.000đ thanh toán = 1 điểm
            hd.DiemCong = hd.MaKhachHang.HasValue ? (int)Math.Floor(hd.TongThanhToan / 10000m) : 0;
            return _dal.ThanhToanHoaDon(hd, gioHang);
        }
    }
}