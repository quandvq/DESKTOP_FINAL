using System;
using System.Collections.Generic;

namespace VPharma.DTO
{
    public class DashboardThongKeDTO
    {
        public decimal DoanhThuHomNay { get; set; }
        public double PhanTramSoVoiHomQua { get; set; }
        public int SoHoaDonHomNay { get; set; }
        public int SoKhachMoiHomNay { get; set; }
        public int SoSanPhamSapHetHang { get; set; } // Tồn bán được <= MucTonToiThieu
        public int SoLoSapHetHan { get; set; }       // Còn hạn <= 90 ngày (theo ThamSoHeThong)
        public int SoLoDaHetHan { get; set; }        // Đã quá hạn, vẫn còn tồn
    }

    public class DoanhThuNgayDTO
    {
        public string ThuHienThi { get; set; }
        public DateTime Ngay { get; set; }
        public decimal DoanhThu { get; set; }
    }

    public class CanhBaoKhoDTO
    {
        public string TenSanPham { get; set; }
        public string SoLo { get; set; }
        public DateTime? HanSuDung { get; set; }
        public int SoLuongTon { get; set; }
        public string TrangThaiCanhBao { get; set; }
        public string LoaiCanhBao { get; set; } // "HET_HAN" | "SAP_HET_HAN" | "SAP_HET_HANG"
        public int MauCanhBao { get; set; }     // 1 = Đỏ, 2 = Cam, 3 = Vàng (khớp TonKhoBLL)
    }

    public class NguoiDungHienTaiDTO
    {
        public int MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public int MaVaiTro { get; set; }
        public string TenVaiTro { get; set; }
        public string TenDangNhap { get; set; }
        public List<string> DanhSachMaQuyen { get; set; } = new List<string>();

        public bool CoQuyen(string maCode)
        {
            if (DanhSachMaQuyen != null && DanhSachMaQuyen.Count > 0)
                return DanhSachMaQuyen.Contains(maCode);

            return TenVaiTro == "Chủ nhà thuốc";
        }
    }
}