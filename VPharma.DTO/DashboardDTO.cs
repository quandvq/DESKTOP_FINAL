using System;
using System.Collections.Generic;

namespace VPharma.DTO
{
    public class DashboardThongKeDTO
    {
        public decimal DoanhThuHomNay { get; set; }
        public decimal DoanhThuHomQua { get; set; }
        public double PhanTramSoVoiHomQua { get; set; } // BLL tính
        public int SoHoaDonHomNay { get; set; }
        public int SoKhachMoiHomNay { get; set; }
        public int SoSanPhamSapHetHang { get; set; }
        public int SoLoSapHetHan { get; set; }
        public int SoLoDaHetHan { get; set; }
        public int NgayCanhBao { get; set; }            // Lấy từ ThamSoHeThong để GUI không hardcode 90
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
        public int SoNgayConLai { get; set; }   // Dữ liệu thô từ DAL
        public int MucTonToiThieu { get; set; } // Dữ liệu thô từ DAL
        public string TrangThaiCanhBao { get; set; } // BLL điền
        public string LoaiCanhBao { get; set; }      // "HET_HAN" | "SAP_HET_HAN" | "SAP_HET_HANG"
        public int MauCanhBao { get; set; }          // BLL điền: 1 = Đỏ, 2 = Cam, 3 = Vàng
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