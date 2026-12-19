using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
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
        private readonly ListBox _lstGoiY = new ListBox();
        private DataTable _dtDanhSachSP;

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
            this.Load += FrmBanHang_Load;
        }

        private void FrmBanHang_Load(object sender, EventArgs e)
        {
            NapGoiYTimKiemSanPham();
        }

        // Cấu hình ListBox danh sách gợi ý thả xuống ngay dưới ô txtTimSP
        private void NapGoiYTimKiemSanPham()
        {
            try
            {
                _dtDanhSachSP = _bll.LayDanhSachSanPham();
            }
            catch
            {
                _dtDanhSachSP = new DataTable();
            }

            txtTimSP.AutoCompleteMode = AutoCompleteMode.None;

            _lstGoiY.Visible = false;
            _lstGoiY.Font = ThemeManager.BodyFont;
            _lstGoiY.Height = 180;
            _lstGoiY.Width = txtTimSP.Width;
            _lstGoiY.IntegralHeight = false;

            if (!this.Controls.Contains(_lstGoiY))
            {
                this.Controls.Add(_lstGoiY);
                _lstGoiY.BringToFront();
            }

            txtTimSP.TextChanged += TxtTimSP_TextChanged;
            txtTimSP.Leave += (s, e) =>
            {
                if (!_lstGoiY.Focused) _lstGoiY.Visible = false;
            };

            _lstGoiY.Click += (s, e) => ChonSanPhamTuGoiY();
            _lstGoiY.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    ChonSanPhamTuGoiY();
                }
                else if (e.KeyCode == Keys.Escape)
                {
                    _lstGoiY.Visible = false;
                    txtTimSP.Focus();
                }
            };
        }

        private void TxtTimSP_TextChanged(object sender, EventArgs e)
        {
            string kw = txtTimSP.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(kw) || _dtDanhSachSP == null || _dtDanhSachSP.Rows.Count == 0)
            {
                _lstGoiY.Visible = false;
                return;
            }

            var ketQua = _dtDanhSachSP.AsEnumerable()
                .Where(r =>
                    (r.Table.Columns.Contains("TenSanPham") && r["TenSanPham"] != DBNull.Value && r["TenSanPham"].ToString().ToLower().Contains(kw)) ||
                    (r.Table.Columns.Contains("MaVach") && r["MaVach"] != DBNull.Value && r["MaVach"].ToString().ToLower().Contains(kw)))
                .Select(r => r["TenSanPham"].ToString())
                .Distinct()
                .Take(15)
                .ToList();

            if (ketQua.Count == 0)
            {
                _lstGoiY.Visible = false;
                return;
            }

            Point viTri = this.PointToClient(txtTimSP.Parent.PointToScreen(
                new Point(txtTimSP.Left, txtTimSP.Bottom + 2)));
            _lstGoiY.Location = viTri;
            _lstGoiY.Width = txtTimSP.Width;

            _lstGoiY.DataSource = null;
            _lstGoiY.DataSource = ketQua;
            _lstGoiY.BringToFront();
            _lstGoiY.Visible = true;
        }

        private void ChonSanPhamTuGoiY()
        {
            if (_lstGoiY.SelectedItem == null) return;
            txtTimSP.Text = _lstGoiY.SelectedItem.ToString();
            _lstGoiY.Visible = false;
            btnThemSP.PerformClick();
        }

        // Đánh dấu tên sản phẩm kê đơn trong lưới; phần đuôi này được vẽ thành badge "Kê đơn".
        private const string DAU_KE_DON = " [Kê đơn]";

        protected override void ApplyTheme()
        {
            lblKhachPhaiTra.Font = ThemeManager.AmountFont;
            lblKhachPhaiTra.ForeColor = ThemeManager.Primary;
            lblKhachPhaiTraTitle.ForeColor = ThemeManager.TextMain;
            lblTongTienHangTitle.ForeColor = ThemeManager.TextMuted;
            lblTienGiamTitle.ForeColor = ThemeManager.TextMuted;
            lblTienThoi.BackColor = ThemeManager.HeaderBackground;
            lblTienThoi.Font = ThemeManager.BodyBoldFont;

            UiHelpers.DatGoiY(txtTimSP, "Quét mã vạch hoặc gõ tên sản phẩm (Enter để thêm)");
            UiHelpers.DatGoiY(txtSDTKH, "Số điện thoại");
            UiHelpers.DatGoiY(txtMaVoucher, "Mã voucher");

            ToMauNutPhuongThuc();
        }

        private void ToMauNutPhuongThuc()
        {
            ToMauNutChon(rdoTienMat);
            ToMauNutChon(rdoChuyenKhoan);
        }

        private static void ToMauNutChon(RadioButton nut)
        {
            nut.FlatStyle = FlatStyle.Flat;
            nut.Font = ThemeManager.ButtonFont;
            nut.FlatAppearance.BorderSize = 1;
            nut.FlatAppearance.CheckedBackColor = ThemeManager.MenuActiveBackground;
            nut.FlatAppearance.MouseOverBackColor = ThemeManager.MenuHover;
            nut.FlatAppearance.MouseDownBackColor = ThemeManager.MenuActiveBackground;
            nut.FlatAppearance.BorderColor = nut.Checked ? ThemeManager.Primary : ThemeManager.Border;
            nut.BackColor = ThemeManager.Surface;
            nut.ForeColor = nut.Checked ? ThemeManager.MenuActiveText : ThemeManager.TextMain;
        }

        private void rdoPhuongThuc_CheckedChanged(object sender, EventArgs e)
        {
            ToMauNutPhuongThuc();
        }

        private void chkXacNhanKeDon_CheckedChanged(object sender, EventArgs e)
        {
            CapNhatHopKeDon();
        }

        private void CapNhatHopKeDon()
        {
            string tenThuoc = string.Join(", ", _gioHang.Where(x => x.LaThuocKeDon).Select(x => x.TenSanPham).Distinct());
            if (chkXacNhanKeDon.Checked)
            {
                pnlKeDonInfo.Loai = VLoaiInfo.Tot;
                pnlKeDonInfo.NoiDung = $"Đơn có thuốc kê đơn ({tenThuoc}). Đã xác nhận kiểm tra đơn thuốc lúc {DateTime.Now:HH:mm}.";
            }
            else
            {
                pnlKeDonInfo.Loai = VLoaiInfo.ChuY;
                pnlKeDonInfo.NoiDung = $"Đơn có thuốc kê đơn ({tenThuoc}). Cần xác nhận đã kiểm tra đơn thuốc trước khi thanh toán.";
            }
        }

        private void dgvGioHang_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != 0) return;
            string giaTri = Convert.ToString(e.Value);
            if (!giaTri.EndsWith(DAU_KE_DON)) return;

            string ten = giaTri.Substring(0, giaTri.Length - DAU_KE_DON.Length);
            e.PaintBackground(e.CellBounds, true);
            bool dangChon = (e.State & DataGridViewElementStates.Selected) != 0;
            var mauChu = dangChon ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor;
            const int RONG_BADGE = 66;
            int rongToiDa = Math.Max(20, e.CellBounds.Width - 6 - RONG_BADGE - 8);
            int rongTen = Math.Min(rongToiDa, TextRenderer.MeasureText(e.Graphics, ten, e.CellStyle.Font,
                new System.Drawing.Size(int.MaxValue, e.CellBounds.Height), TextFormatFlags.NoPrefix).Width);
            var khungChu = new System.Drawing.Rectangle(e.CellBounds.X + 6, e.CellBounds.Y, rongTen, e.CellBounds.Height);
            TextRenderer.DrawText(e.Graphics, ten, e.CellStyle.Font, khungChu, mauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            int xBadge = khungChu.Right + 6;
            var khungBadge = new System.Drawing.Rectangle(xBadge, e.CellBounds.Y, e.CellBounds.Right - xBadge, e.CellBounds.Height);
            var mau = ThemeManager.LayMauBadge(MucTrangThai.ChuY);
            ThemeManager.VeVienThuoc(e.Graphics, khungBadge, "Kê đơn", ThemeManager.StatusFont, mau.Nen, mau.Chu,
                System.Drawing.ContentAlignment.MiddleLeft, 8);
            e.Handled = true;
        }

        private void btnScan_Click(object sender, EventArgs e)
        {
            txtTimSP.Focus();
        }

        private void txtTimSP_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && _lstGoiY.Visible && _lstGoiY.Items.Count > 0)
            {
                e.SuppressKeyPress = true;
                _lstGoiY.Focus();
                _lstGoiY.SelectedIndex = 0;
                return;
            }
            if (e.KeyCode == Keys.Escape && _lstGoiY.Visible)
            {
                _lstGoiY.Visible = false;
                return;
            }
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                _lstGoiY.Visible = false;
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
            _lstGoiY.Visible = false;
            CapNhatGiaoDienGioHang();
        }

        private void btnTimKH_Click(object sender, EventArgs e)
        {
            lblTenKH.Visible = true;
            lblTenKH.AutoSize = true;
            lblTenKH.BringToFront();

            string sdt = txtSDTKH.Text.Trim();
            if (string.IsNullOrEmpty(sdt))
            {
                _maKhachHang = null;
                lblTenKH.ForeColor = Color.Red;
                lblTenKH.Text = "Tìm thất bại: Vui lòng nhập số điện thoại!";
                return;
            }

            try
            {
                var dt = _bll.TimKhachHang(sdt);
                if (dt.Rows.Count > 0)
                {
                    _maKhachHang = (int)dt.Rows[0]["MaKhachHang"];
                    lblTenKH.ForeColor = Color.Green;
                    lblTenKH.Text = $"Tìm thấy: {dt.Rows[0]["HoTen"]} · {dt.Rows[0]["DiemTichLuy"]} điểm tích lũy";
                }
                else
                {
                    _maKhachHang = null;
                    lblTenKH.ForeColor = Color.Red;
                    lblTenKH.Text = "Không tìm thấy khách hàng với SĐT này (Khách lẻ)";
                }
            }
            catch (Exception ex)
            {
                _maKhachHang = null;
                lblTenKH.ForeColor = Color.Red;
                lblTenKH.Text = "Tìm thất bại: " + ex.Message;
            }
        }

        private void btnKhachMoi_Click(object sender, EventArgs e)
        {
            lblTenKH.Visible = true;
            lblTenKH.AutoSize = true;
            lblTenKH.BringToFront();

            string sdt = txtSDTKH.Text.Trim();
            if (string.IsNullOrEmpty(sdt))
            {
                lblTenKH.ForeColor = Color.Red;
                lblTenKH.Text = "Thêm thất bại: Vui lòng nhập số điện thoại!";
                return;
            }

            try
            {
                string hoTen = "Khách hàng " + sdt;
                int maKH = _bll.ThemKhachHang(hoTen, sdt);
                _maKhachHang = maKH;

                lblTenKH.ForeColor = Color.Green;
                lblTenKH.Text = $"Thêm khách hàng thành công: {hoTen} · 0 điểm";
            }
            catch (Exception ex)
            {
                lblTenKH.ForeColor = Color.Red;
                lblTenKH.Text = "Thêm thất bại: " + ex.Message;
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
                SanPham = x.TenSanPham + (x.LaThuocKeDon ? DAU_KE_DON : ""),
                LoFEFO = x.SoLo,
                SL = x.SoLuong,
                DonGia = x.DonGia,
                Giam = x.GiamGiaDong,
                ThanhTien = x.ThanhTien
            }).ToList();
            DatTieuDeCotGioHang();

            bool coKeDon = _gioHang.Any(x => x.LaThuocKeDon);
            pnlKeDon.Visible = coKeDon;
            if (!coKeDon) chkXacNhanKeDon.Checked = false;
            if (coKeDon) CapNhatHopKeDon();

            CapNhatTongTien();
        }

        private void DatTieuDeCotGioHang()
        {
            if (dgvGioHang.Columns.Count < 6) return;
            dgvGioHang.Columns["SanPham"].HeaderText = "Sản phẩm";
            dgvGioHang.Columns["SanPham"].FillWeight = 300;
            dgvGioHang.Columns["LoFEFO"].FillWeight = 90;
            dgvGioHang.Columns["SL"].FillWeight = 50;
            dgvGioHang.Columns["DonGia"].FillWeight = 90;
            dgvGioHang.Columns["Giam"].FillWeight = 80;
            dgvGioHang.Columns["ThanhTien"].FillWeight = 100;
            dgvGioHang.Columns["LoFEFO"].HeaderText = "Lô (FEFO)";
            dgvGioHang.Columns["LoFEFO"].DefaultCellStyle.Font = ThemeManager.MonoFont;
            dgvGioHang.Columns["SL"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvGioHang.Columns["DonGia"].HeaderText = "Đơn giá";
            dgvGioHang.Columns["Giam"].HeaderText = "Giảm";
            dgvGioHang.Columns["ThanhTien"].HeaderText = "Thành tiền";
            dgvGioHang.Columns["ThanhTien"].DefaultCellStyle.Font = ThemeManager.BodyBoldFont;
        }

        private void CapNhatTongTien()
        {
            decimal tongHang = _gioHang.Sum(x => x.ThanhTien);
            var kmDon = _bll.TinhKMDonHangTotNhat(tongHang);

            if (_voucherApDung != null)
            {
                _maKMDon = null;
                _tienGiamKMDon = 0;
                lblKMInfo.Loai = VLoaiInfo.Tot;
                lblKMInfo.NoiDung = $"Đang dùng voucher: {_voucherApDung.MaCode} (-{_tienGiamVoucher:N0} ₫)";
            }
            else
            {
                _maKMDon = kmDon.MaKM;
                _tienGiamKMDon = kmDon.TienGiam;
                lblKMInfo.Loai = kmDon.MaKM.HasValue ? VLoaiInfo.Tot : VLoaiInfo.ThongTin;
                lblKMInfo.NoiDung = kmDon.MaKM.HasValue ? $"Đang áp dụng: {kmDon.TenKM}" : "Không có KM đơn hàng";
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
            lblTenKH.ForeColor = ThemeManager.TextMain;
            lblTenKH.Text = "Khách lẻ";
            _lstGoiY.Visible = false;
            CapNhatGiaoDienGioHang();
        }
    }
}