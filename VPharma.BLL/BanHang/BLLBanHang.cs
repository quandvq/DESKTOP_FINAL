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

        // Lấy danh sách sản phẩm đang kinh doanh để nạp gợi ý tìm kiếm
        public DataTable LayDanhSachSanPham() => _dal.LayDanhSachSanPham();

        public GioHangItemDTO TimSanPhamThemVaoGio(string tuKhoa)
        {
            DataTable dt = _dal.TimSanPhamFEFO(tuKhoa);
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

        public int ThemKhachHang(string hoTen, string sdt)
        {
            if (string.IsNullOrWhiteSpace(sdt))
                throw new Exception("Vui lòng nhập số điện thoại!");
            if (string.IsNullOrWhiteSpace(hoTen))
                hoTen = "Khách hàng " + sdt;

            return _dal.ThemKhachHang(hoTen.Trim(), sdt.Trim());
        }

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