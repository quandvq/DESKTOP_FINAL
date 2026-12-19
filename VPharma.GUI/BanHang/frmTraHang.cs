using System;
using System.Globalization;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI.BanHang
{
    public partial class frmTraHang : ModuleFormBase
    {
        private static readonly CultureInfo VN = new CultureInfo("vi-VN");
        private const string GachNgang = "—";
        // Đuôi đánh dấu thuốc kê đơn trong ô Sản phẩm; được vẽ thành badge mức Lỗi.
        private const string DAU_KE_DON = "  [Kê đơn – không nhận trả]";

        private readonly TraHangBLL _bll = new TraHangBLL();
        private HoaDonTraDTO _hoaDon;  
        private bool _dangNap;         

        
        private readonly int maNhanVien = 1;

        

        public frmTraHang()
        {
            InitializeComponent();
            CaiDatLuoi();
            GanSuKien();
            LamLai();
        }

        private void CaiDatLuoi()
        {
            var cot = (DataGridViewComboBoxColumn)dgvSanPham.Columns["colTinhTrang"];
            cot.Items.Clear();
            cot.Items.Add(AppConstants.TinhTrangNguyenVen);
            cot.Items.Add(AppConstants.TinhTrangHuHong);
        }

        private void GanSuKien()
        {
            btnTraCuu.Click += btnTraCuu_Click;
            btnLuuPhieu.Click += btnLuuPhieu_Click;
            btnLamLai.Click += btnLamLai_Click;
            txtSoHoaDon.KeyDown += txtSoHoaDon_KeyDown;
            dgvSanPham.CellValueChanged += dgvSanPham_CellValueChanged;
            dgvSanPham.CurrentCellDirtyStateChanged += dgvSanPham_CurrentCellDirtyStateChanged;
        }

        protected override void ApplyTheme()
        {
            // Khối tổng: nền HeaderBackground; điểm thu hồi màu OnWarning, tổng tiền hoàn AmountFont màu Primary.
            groupBox2.BackColor = ThemeManager.HeaderBackground;
            groupBox2.Paint += (s, e) => ControlPaint.DrawBorder(e.Graphics, groupBox2.ClientRectangle, ThemeManager.Border, ButtonBorderStyle.Solid);
            label5.Font = ThemeManager.CaptionFont;
            label5.ForeColor = ThemeManager.TextMuted;
            lblGiaTriDiem.Font = ThemeManager.BodyBoldFont;
            lblGiaTriDiem.ForeColor = ThemeManager.OnWarning;
            lblGiaTriTien.Font = ThemeManager.AmountFont;
            lblGiaTriTien.ForeColor = ThemeManager.Primary;
            colTienHoan.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTienHoan.DefaultCellStyle.Font = ThemeManager.BodyBoldFont;
            colDaMua.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colDaTra.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSLTra.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            UiHelpers.DatGoiY(txtSoHoaDon, "Nhập số hóa đơn (Enter để tra cứu)");
            UiHelpers.DatGoiY(txtLyDo, "Nhập lý do khách trả hàng");
        }

        // Ô Sản phẩm của thuốc kê đơn: vẽ tên rồi badge "Kê đơn – không nhận trả" mức Lỗi.
        private void dgvSanPham_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != colSanPham.Index) return;
            string giaTri = Convert.ToString(e.Value);
            if (!giaTri.EndsWith(DAU_KE_DON)) return;

            string ten = giaTri.Substring(0, giaTri.Length - DAU_KE_DON.Length);
            string nhan = DAU_KE_DON.Trim().Trim('[', ']');
            e.PaintBackground(e.CellBounds, true);
            bool dangChon = (e.State & DataGridViewElementStates.Selected) != 0;
            var mauChu = dangChon ? e.CellStyle.SelectionForeColor : e.CellStyle.ForeColor;

            int rongBadge = TextRenderer.MeasureText(nhan, ThemeManager.StatusFont).Width + 16;
            int rongToiDa = Math.Max(20, e.CellBounds.Width - 6 - rongBadge - 8);
            int rongTen = Math.Min(rongToiDa, TextRenderer.MeasureText(e.Graphics, ten, e.CellStyle.Font,
                new System.Drawing.Size(int.MaxValue, e.CellBounds.Height), TextFormatFlags.NoPrefix).Width);
            var khungChu = new System.Drawing.Rectangle(e.CellBounds.X + 6, e.CellBounds.Y, rongTen, e.CellBounds.Height);
            TextRenderer.DrawText(e.Graphics, ten, e.CellStyle.Font, khungChu, mauChu,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            int xBadge = khungChu.Right + 6;
            var khungBadge = new System.Drawing.Rectangle(xBadge, e.CellBounds.Y, e.CellBounds.Right - xBadge, e.CellBounds.Height);
            var mau = ThemeManager.LayMauBadge(MucTrangThai.Loi);
            ThemeManager.VeVienThuoc(e.Graphics, khungBadge, nhan, ThemeManager.StatusFont, mau.Nen, mau.Chu,
                System.Drawing.ContentAlignment.MiddleLeft, 8);
            e.Handled = true;
        }

      
        private void txtSoHoaDon_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;   
            btnTraCuu.PerformClick();
        }

        private void btnTraCuu_Click(object sender, EventArgs e)
        {
            try
            {
                _hoaDon = _bll.TraCuu(txtSoHoaDon.Text);
                HienThongTinHoaDon();
                NapLuoi();
                CapNhatTong();
            }
            catch (Exception ex)
            {
                XoaHoaDon();
                MessageBox.Show(ex.Message, "Tra cứu hóa đơn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                dgvSanPham.EndEdit();   
                string soPhieu = _bll.LuuPhieu(_hoaDon, txtLyDo.Text, maNhanVien);
                MessageBox.Show("Đã lưu phiếu trả " + soPhieu + ".", "Khách trả hàng",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LamLai();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Không lưu được phiếu trả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnLamLai_Click(object sender, EventArgs e)
        {
            LamLai();
        }

       

        private void dgvSanPham_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
           
            if (dgvSanPham.IsCurrentCellDirty && dgvSanPham.CurrentCell is DataGridViewComboBoxCell)
                dgvSanPham.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvSanPham_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_dangNap || e.RowIndex < 0) return;

            DataGridViewRow row = dgvSanPham.Rows[e.RowIndex];
            ChiTietTraDTO ct = row.Tag as ChiTietTraDTO;
            if (ct == null || !ct.ChoPhepTra) return;

            _dangNap = true;
            ct.SoLuongTra = DocSoLuongTra(row, ct);
            ct.TinhTrang = Convert.ToString(row.Cells["colTinhTrang"].Value);
            ct.TienHoan = _bll.TinhTienHoan(ct);

            row.Cells["colSLTra"].Value = ct.SoLuongTra;
            row.Cells["colTienHoan"].Value = ct.TienHoan.ToString("N0", VN);
            _dangNap = false;

            CapNhatTong();
        }

      
        private int DocSoLuongTra(DataGridViewRow row, ChiTietTraDTO ct)
        {
            int sl;
            if (!int.TryParse(Convert.ToString(row.Cells["colSLTra"].Value), out sl) || sl < 0)
                return 0;

            if (sl > ct.ConLai)
            {
                MessageBox.Show("\"" + ct.TenSanPham + "\" chỉ còn trả được tối đa " + ct.ConLai + ".",
                    "Số lượng trả", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return ct.ConLai;
            }
            return sl;
        }

       
        private void HienThongTinHoaDon()
        {
            string hanTra = "Còn " + _hoaDon.SoNgayConLai + " ngày được trả";
            if (_hoaDon.SoNgayConLai == 0)
                hanTra = "Hôm nay là ngày cuối được trả";

            lblThongTinHoaDon.Text = string.Format("Ngày mua {0:dd/MM/yyyy} · Khách: {1} · {2}",
                _hoaDon.NgayLap, _hoaDon.TenKhachHang, hanTra);
            lblThongTinHoaDon.Visible = true;
        }

        private void NapLuoi()
        {
            _dangNap = true;
            dgvSanPham.Rows.Clear();

            foreach (ChiTietTraDTO ct in _hoaDon.ChiTiet)
            {
                DataGridViewRow row = dgvSanPham.Rows[dgvSanPham.Rows.Add()];
                row.Tag = ct;   // nhớ dòng này ứng với sản phẩm nào
                row.Cells["colSanPham"].Value = ct.TenSanPham;
                row.Cells["colDaMua"].Value = ct.DaMua;
                row.Cells["colDaTra"].Value = ct.DaTra;

                if (ct.KeDon)
                {
                    row.Cells["colSanPham"].Value = ct.TenSanPham + DAU_KE_DON;
                    row.DefaultCellStyle.BackColor = ThemeManager.HeaderBackground;
                }

                if (ct.ChoPhepTra)
                {
                    row.Cells["colSLTra"].Value = 0;
                    row.Cells["colTinhTrang"].Value = ct.TinhTrang;
                    row.Cells["colTienHoan"].Value = "0";
                }
                else
                {
                    KhoaDong(row);
                }
            }

            _dangNap = false;
        }

        private void KhoaDong(DataGridViewRow row)
        {
            row.Cells["colSLTra"] = new DataGridViewTextBoxCell { Value = GachNgang };
            row.Cells["colTinhTrang"] = new DataGridViewTextBoxCell { Value = GachNgang };
            row.Cells["colTienHoan"].Value = GachNgang;
            row.Cells["colSLTra"].ReadOnly = true;
            row.Cells["colTinhTrang"].ReadOnly = true;
        }

        private void CapNhatTong()
        {
            decimal tong = 0;
            if (_hoaDon != null)
                tong = _bll.TinhTongHoan(_hoaDon.ChiTiet);

            lblGiaTriTien.Text = tong.ToString("N0", VN) + " đ";
            lblGiaTriDiem.Text = _bll.TinhDiemThuHoi(_hoaDon, tong) + " điểm";
        }

       
        private void XoaHoaDon()
        {
            _hoaDon = null;
            dgvSanPham.Rows.Clear();
            lblThongTinHoaDon.Text = "";
            lblThongTinHoaDon.Visible = false;
            CapNhatTong();
        }

        private void LamLai()
        {
            txtSoHoaDon.Clear();
            txtLyDo.Clear();
            XoaHoaDon();
            txtSoHoaDon.Focus();
        }
    }
}
