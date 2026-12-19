using System;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using VPharma.DAL.NhanVien;
using VPharma.DTO.NhanVien;

namespace VPharma.BLL.NhanVien
{
    public class NhanVienBLL
    {
        private readonly NhanVienDAL _dal = new NhanVienDAL();

        public DataTable GetDanhSachVaiTro() => _dal.GetDanhSachVaiTro();

        public DataTable GetDanhSachNhanVien(string tuKhoa, int? maVaiTro, string trangThai)
            => _dal.GetDanhSachNhanVien(tuKhoa, maVaiTro, trangThai);

        public DataTable GetDoanhSoNhanVien(DateTime tuNgay, DateTime denNgay)
            => _dal.GetDoanhSoNhanVien(tuNgay, denNgay);

        public string ThemNhanVien(NhanVienDTO nv, string matKhau)
        {
            string loi = KiemTraDuLieuCoBan(nv, false);
            if (!string.IsNullOrEmpty(loi)) return loi;

            if (string.IsNullOrWhiteSpace(nv.TenDangNhap))
                return "Vui lòng nhập tên đăng nhập.";
            if (string.IsNullOrWhiteSpace(matKhau) || matKhau.Length < 6)
                return "Mật khẩu phải có ít nhất 6 ký tự.";
            if (_dal.KiemTraTrungTenDangNhap(nv.TenDangNhap.Trim()))
                return "Tên đăng nhập đã tồn tại.";
            if (_dal.KiemTraTrungSoDienThoai(nv.SoDienThoai.Trim()))
                return "Số điện thoại đã được sử dụng.";

            nv.HoTen = nv.HoTen.Trim();
            nv.SoDienThoai = nv.SoDienThoai.Trim();
            nv.TenDangNhap = nv.TenDangNhap.Trim();
            nv.TrangThai = string.IsNullOrEmpty(nv.TrangThai) ? "Hoạt động" : nv.TrangThai;

            // Tạo Salt 16 byte và băm mật khẩu SHA-256 (32 byte)
            byte[] salt = new byte[16];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }
            nv.MatKhauSalt = salt;
            nv.MatKhauHash = HashMatKhau(matKhau, salt);

            return _dal.ThemNhanVien(nv) > 0 ? string.Empty : "Không thể thêm nhân viên.";
        }

        public string SuaNhanVien(NhanVienDTO nv, int maNhanVienDangDangNhap)
        {
            string loi = KiemTraDuLieuCoBan(nv, true);
            if (!string.IsNullOrEmpty(loi)) return loi;

            if (_dal.KiemTraTrungSoDienThoai(nv.SoDienThoai.Trim(), nv.MaNhanVien))
                return "Số điện thoại đã được sử dụng bởi nhân viên khác.";

            // Ràng buộc: không cho tự khóa/ngừng hoạt động chính mình
            if (nv.MaNhanVien == maNhanVienDangDangNhap && nv.TrangThai != "Hoạt động")
                return "Bạn không thể tự khóa hoặc chuyển trạng thái nghỉ việc cho chính mình.";

            // Ràng buộc: luôn còn ít nhất 1 Chủ nhà thuốc đang hoạt động
            bool vanLaChu = _dal.LaChuNhaThuoc(nv.MaVaiTro) && nv.TrangThai == "Hoạt động";
            if (!vanLaChu && _dal.DemChuNhaThuocHoatDong(nv.MaNhanVien) == 0)
                return "Hệ thống phải luôn còn ít nhất 1 Chủ nhà thuốc đang hoạt động.";

            nv.HoTen = nv.HoTen.Trim();
            nv.SoDienThoai = nv.SoDienThoai.Trim();

            return _dal.SuaNhanVien(nv) > 0 ? string.Empty : "Không thể cập nhật thông tin nhân viên.";
        }

        public string KhoaMoKhoa(int maNhanVien, string trangThaiMoi, int maNhanVienDangDangNhap)
        {
            if (trangThaiMoi != "Hoạt động" && maNhanVien == maNhanVienDangDangNhap)
                return "Bạn không thể tự khóa tài khoản của chính mình.";

            if (trangThaiMoi != "Hoạt động" && _dal.DemChuNhaThuocHoatDong(maNhanVien) == 0)
                return "Không thể khóa Chủ nhà thuốc cuối cùng đang hoạt động.";

            return _dal.CapNhatTrangThai(maNhanVien, trangThaiMoi) > 0
                ? string.Empty
                : "Không thể cập nhật trạng thái tài khoản.";
        }

        private string KiemTraDuLieuCoBan(NhanVienDTO nv, bool laSua)
        {
            if (laSua && nv.MaNhanVien <= 0)
                return "Vui lòng chọn nhân viên cần sửa.";
            if (string.IsNullOrWhiteSpace(nv.HoTen))
                return "Vui lòng nhập họ tên nhân viên.";
            if (string.IsNullOrWhiteSpace(nv.SoDienThoai))
                return "Vui lòng nhập số điện thoại.";
            if (nv.MaVaiTro <= 0)
                return "Vui lòng chọn vai trò.";
            return string.Empty;
        }

        private byte[] HashMatKhau(string matKhau, byte[] salt)
        {
            using (var sha = SHA256.Create())
            {
                byte[] pwdBytes = Encoding.UTF8.GetBytes(matKhau);
                byte[] combined = new byte[salt.Length + pwdBytes.Length];
                Buffer.BlockCopy(salt, 0, combined, 0, salt.Length);
                Buffer.BlockCopy(pwdBytes, 0, combined, salt.Length, pwdBytes.Length);
                return sha.ComputeHash(combined);
            }
        }
    }
}