using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using VPharma.BLL.BanHang;
using VPharma.DTO.BanHang;
using VPharma.DTO.KhuyenMai;

namespace VPharma.GUI.BanHang
{
    public partial class FrmBanHang : ModuleFormBase
    {
        private readonly BanHangBLL _bll = new BanHangBLL();
        private readonly List<GioHangItemDTO> _gioHang = new List<GioHangItemDTO>();
        private int _maNhanVienHienTai;
        private int? _maKhachHang = null;
        private VoucherDTO _voucherApDung = null;
        private decimal _tienGiamVoucher = 0;
        private int? _maKMDon = null;
        private decimal _tienGiamKMDon = 0;

        public FrmBanHang(int maNhanVien)
        {
            InitializeComponent();
            _maNhanVienHienTai = maNhanVien;
            this.KeyPreview = true;
            this.KeyDown += (s, e) => { if (e.KeyCode == Keys.F9) btnThanhToan.PerformClick(); };
        }

        // Form xếp điều khiển theo tọa độ cố định: giữ chiều cao và lề nút như Designer
        protected override bool GiuBoCucNutTheoDesigner
        {
            get { return true; }
        }

        protected override void ApplyTheme()
        {
            // Nút nhỏ (cao 26px) cạnh ô nhập: phông nhỏ hơn ButtonFont để không bị cắt chữ
            foreach (var nut in new[] { btnTimKH, btnKhachMoi, btnApDungVoucher })
                nut.Font = ThemeManager.NoteFont;

            // Nút quét mã vạch tự vẽ icon: nền xám nhạt, viền mảnh, không chữ
            btnScan.BackColor = ThemeManager.HeaderBackground;
            btnScan.FlatAppearance.BorderColor = ThemeManager.Border;
            btnScan.FlatAppearance.MouseOverBackColor = ThemeManager.MenuHover;
            btnScan.Padding = Padding.Empty;
        }

        // Vẽ icon mã vạch trên nút quét: 4 góc khung, các vạch và đường laser đỏ ở giữa.
        private void btnScan_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            using (var pen = new System.Drawing.Pen(ThemeManager.Primary, 2f))
            {
                // 4 góc khung scan
                g.DrawLine(pen, 5, 10, 5, 5); g.DrawLine(pen, 5, 5, 10, 5);
                g.DrawLine(pen, 26, 5, 31, 5); g.DrawLine(pen, 31, 5, 31, 10);
                g.DrawLine(pen, 5, 20, 5, 25); g.DrawLine(pen, 5, 25, 10, 25);
                g.DrawLine(pen, 26, 25, 31, 25); g.DrawLine(pen, 31, 25, 31, 20);
            }
            using (var brush = new System.Drawing.SolidBrush(ThemeManager.TextMain))
            {
                // Các vạch mã vạch
                g.FillRectangle(brush, 10, 9, 2, 12);
                g.FillRectangle(brush, 14, 9, 1, 12);
                g.FillRectangle(brush, 17, 9, 3, 12);
                g.FillRectangle(brush, 22, 9, 1, 12);
                g.FillRectangle(brush, 25, 9, 2, 12);
            }
            // Đường laser đỏ giữa
            using (var laser = new System.Drawing.Pen(ThemeManager.Danger, 1.5f))
            {
                g.DrawLine(laser, 8, 15, 28, 15);
            }
        }

        // Bấm nút quét: đưa con trỏ về ô tìm sản phẩm để nhận mã từ máy quét.
        private void btnScan_Click(object sender, EventArgs e)
        {
            txtTimSP.Focus();
        }

        private void txtTimSP_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnThemSP.PerformClick();
            }
        }

        private void btnThemSP_Click(object sender, EventArgs e)
        {
            string kw = txtTimSP.Text.Trim();
            if (string.IsNullOrEmpty(kw)) return;

            var sp = _bll.TimSanPhamThemVaoGio(kw);
            if (sp == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm còn hạn/tồn kho!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exist = _gioHang.FirstOrDefault(x => x.MaLo == sp.MaLo);
            if (exist != null)
            {
                if (exist.SoLuong + 1 > exist.TonKhoLo)
                {
                    MessageBox.Show($"Lô {exist.SoLo} chỉ còn {exist.TonKhoLo} sản phẩm!", "Cảnh báo");
                    return;
                }
                exist.SoLuong++;
                _bll.TinhKhuyenMaiDong(exist);
            }
            else
            {
                _gioHang.Add(sp);
            }

            txtTimSP.Clear();
            CapNhatGiaoDienGioHang();
        }

        private void btnTimKH_Click(object sender, EventArgs e)
        {
            var dt = _bll.TimKhachHang(txtSDTKH.Text.Trim());
            if (dt.Rows.Count > 0)
            {
                _maKhachHang = (int)dt.Rows[0]["MaKhachHang"];
                lblTenKH.Text = $"{dt.Rows[0]["HoTen"]} - {dt.Rows[0]["DiemTichLuy"]} điểm tích lũy";
            }
            else
            {
                _maKhachHang = null;
                lblTenKH.Text = "Khách lẻ (không tìm thấy SĐT)";
            }
        }

        private void btnApDungVoucher_Click(object sender, EventArgs e)
        {
            try
            {
                decimal tongSauKMSP = _gioHang.Sum(x => x.ThanhTien);
                var kq = _bll.KiemTraVoucher(txtMaVoucher.Text, tongSauKMSP);
                _voucherApDung = kq.Voucher;
                _tienGiamVoucher = kq.TienGiam;
                CapNhatTongTien();
                MessageBox.Show($"Áp dụng voucher {_voucherApDung.MaCode} thành công! (Không cộng dồn KM đơn hàng)");
            }
            catch (Exception ex)
            {
                _voucherApDung = null;
                _tienGiamVoucher = 0;
                MessageBox.Show(ex.Message, "Không thể áp dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CapNhatTongTien();
            }
        }

        private void CapNhatGiaoDienGioHang()
        {
            dgvGioHang.DataSource = null;
            dgvGioHang.DataSource = _gioHang.Select(x => new
            {
                Sản_Phẩm = x.TenSanPham + (x.LaThuocKeDon ? " [Kê đơn]" : ""),
                Lô_FEFO = x.SoLo,
                SL = x.SoLuong,
                Đơn_Giá = x.DonGia.ToString("N0"),
                Giảm = x.GiamGiaDong.ToString("N0"),
                Thành_Tiền = x.ThanhTien.ToString("N0")
            }).ToList();

            bool coKeDon = _gioHang.Any(x => x.LaThuocKeDon);
            chkXacNhanKeDon.Visible = coKeDon;
            if (!coKeDon) chkXacNhanKeDon.Checked = false;

            CapNhatTongTien();
        }

        private void CapNhatTongTien()
        {
            decimal tongHang = _gioHang.Sum(x => x.ThanhTien);
            var kmDon = _bll.TinhKMDonHangTotNhat(tongHang);

            // Voucher không cộng dồn với KM đơn hàng
            if (_voucherApDung != null)
            {
                _maKMDon = null;
                _tienGiamKMDon = 0;
                lblKMInfo.Text = $"Đang dùng voucher: {_voucherApDung.MaCode} (-{_tienGiamVoucher:N0} ₫)";
            }
            else
            {
                _maKMDon = kmDon.MaKM;
                _tienGiamKMDon = kmDon.TienGiam;
                lblKMInfo.Text = kmDon.MaKM.HasValue ? $"Đang áp dụng: {kmDon.TenKM}" : "Không có KM đơn hàng";
            }

            decimal phaiTra = Math.Max(0, tongHang - _tienGiamKMDon - _tienGiamVoucher);
            lblTongTienHang.Text = tongHang.ToString("N0");
            lblTienGiam.Text = $"-{(_tienGiamKMDon + _tienGiamVoucher):N0}";
            lblKhachPhaiTra.Text = $"{phaiTra:N0} ₫";
            TinhTienThoi();
        }

        private void txtKhachDua_TextChanged(object sender, EventArgs e) => TinhTienThoi();

        private void TinhTienThoi()
        {
            decimal tongHang = _gioHang.Sum(x => x.ThanhTien);
            decimal phaiTra = Math.Max(0, tongHang - _tienGiamKMDon - _tienGiamVoucher);
            if (decimal.TryParse(txtKhachDua.Text.Replace(",", "").Replace(".", ""), out decimal khachDua))
            {
                lblTienThoi.Text = Math.Max(0, khachDua - phaiTra).ToString("N0");
            }
            else lblTienThoi.Text = "0";
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_gioHang.Any(x => x.LaThuocKeDon) && !chkXacNhanKeDon.Checked)
            {
                MessageBox.Show("Đơn hàng có thuốc kê đơn. Vui lòng tích xác nhận đã kiểm tra đơn thuốc!", "Quy định bắt buộc", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                decimal tongHang = _gioHang.Sum(x => x.ThanhTien);
                decimal phaiTra = Math.Max(0, tongHang - _tienGiamKMDon - _tienGiamVoucher);
                decimal khachDua = rdoChuyenKhoan.Checked ? phaiTra : decimal.Parse(txtKhachDua.Text.Replace(",", "").Replace(".", ""));

                var hd = new HoaDonDTO
                {
                    MaNhanVien = _maNhanVienHienTai,
                    MaKhachHang = _maKhachHang,
                    MaKhuyenMai = _maKMDon,
                    MaVoucher = _voucherApDung?.MaVoucher,
                    TongTienHang = tongHang,
                    TienGiamKhuyenMai = _tienGiamKMDon,
                    TienGiamVoucher = _tienGiamVoucher,
                    TongThanhToan = phaiTra,
                    PhuongThucTT = rdoChuyenKhoan.Checked ? "Chuyển khoản" : "Tiền mặt",
                    TienKhachDua = khachDua,
                    TienThoi = Math.Max(0, khachDua - phaiTra),
                    DaXacNhanKeDon = chkXacNhanKeDon.Checked,
                    ThoiDiemXacNhan = chkXacNhanKeDon.Checked ? (DateTime?)DateTime.Now : null
                };

                string soHD = _bll.ThanhToan(hd, _gioHang);
                MessageBox.Show($"Thanh toán thành công! Số hóa đơn: {soHD}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnDonMoi.PerformClick();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDonMoi_Click(object sender, EventArgs e)
        {
            _gioHang.Clear();
            _maKhachHang = null;
            _voucherApDung = null;
            _tienGiamVoucher = 0;
            txtSDTKH.Clear();
            txtMaVoucher.Clear();
            txtKhachDua.Clear();
            lblTenKH.Text = "Khách lẻ";
            CapNhatGiaoDienGioHang();
        }
    }
}