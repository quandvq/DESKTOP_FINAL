using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VPharma.BLL.Kho;
using VPharma.DTO.Kho;
using VPharma.GUI;

namespace VPharma.GUI.Kho
{
    public partial class FrmXuatHuy : ModuleFormBase
    {
        private readonly XuatHuyBLL bll = new XuatHuyBLL();
        private List<LoHangDTO> dsLo;                                   
        private readonly List<ChiTietHuyDTO> dsHuy = new List<ChiTietHuyDTO>(); 

        
        private readonly int maNhanVien = 1;

        public FrmXuatHuy()
        {
            InitializeComponent();
            CaiDatDieuKhien();
            CaiDatLuoi();

            btnThemDong.Click += btnThemDong_Click;
            btnLayLoHetHan.Click += btnLayLoHetHan_Click;
            btnPhieuMoi.Click += btnPhieuMoi_Click;
            btnLuuPhieu.Click += btnLuuPhieu_Click;
        }

        
        private void CaiDatDieuKhien()
        {
            dtpNgayLap.Format = DateTimePickerFormat.Custom;
            dtpNgayLap.CustomFormat = "dd/MM/yyyy";
            txtSoPhieu.ReadOnly = true;
            nudSoLuong.Maximum = 100000;
            nudSoLuong.Minimum = 1;
            cboLoHang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLyDo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLyDo.Items.Clear();
            cboLyDo.Items.Add("Hết hạn sử dụng");
            cboLyDo.Items.Add("Hư hỏng");
            cboLyDo.Items.Add("Khác");
        }

        private void CaiDatLuoi()
        {
            dgvChiTiet.Columns.Clear();
            dgvChiTiet.AutoGenerateColumns = false;
            ThemCot("SoLo", "Lô", "");
            ThemCot("TenSanPham", "Sản phẩm", "");
            ThemCot("HanSuDung", "Hạn dùng", "dd/MM/yyyy");
            ThemCot("SoLuong", "SL hủy", "");
            ThemCot("GiaNhap", "Giá nhập", "N0");
            ThemCot("GiaTri", "Giá trị", "N0");
            ThemCot("LyDo", "Lý do", "");
            dgvChiTiet.AllowUserToAddRows = false;
            dgvChiTiet.ReadOnly = true;
        }

        private void ThemCot(string tenCot, string tieuDe, string dinhDang)
        {
            var cot = new DataGridViewTextBoxColumn();
            cot.Name = "col" + tenCot;
            cot.HeaderText = tieuDe;
            cot.DataPropertyName = tenCot;
            cot.DefaultCellStyle.Format = dinhDang;
            dgvChiTiet.Columns.Add(cot);
        }

        protected override void ApplyTheme()
        {
            ThemeManager.StyleButton(btnLuuPhieu, ThemeManager.ButtonKind.Primary);

            ThemeManager.StylePageTitle(label1);
            ThemeManager.StyleSectionTitle(label2);
            // Khung "Thêm dòng hủy": tiêu đề dạng mục, các ô nhập bên trong dùng phông nội dung
            ThemeManager.StyleSectionTitle(pnlThemDong);
            foreach (var c in new Control[] { dtpNgayLap, nudSoLuong, cboLyDo, cboLoHang })
                c.Font = ThemeManager.BodyFont;
            foreach (var lbl in new[] { label3, label4, label5, label7, label8, label9, label10 })
                ThemeManager.StyleCaption(lbl);

            lblTongGiaTri.Font = ThemeManager.PageTitleFont;
            lblTongGiaTri.ForeColor = ThemeManager.Accent;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            try
            {
                PhieuMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được dữ liệu: " + ex.Message);
            }
        }

        

        private void PhieuMoi()
        {
            dsLo = bll.LayLoConTon();
            cboLoHang.DisplayMember = "HienThi";
            cboLoHang.ValueMember = "MaLo";
            cboLoHang.DataSource = dsLo;

            txtSoPhieu.Text = bll.LaySoPhieuMoi();
            dtpNgayLap.Value = DateTime.Now;
            txtGhiChu.Clear();
            nudSoLuong.Value = 1;
            cboLyDo.SelectedIndex = 0;
            dsHuy.Clear();
            LamMoiLuoi();
        }

     
        private void LamMoiLuoi()
        {
            dgvChiTiet.DataSource = null;
            dgvChiTiet.DataSource = dsHuy;
            lblTongGiaTri.Text = bll.TinhTongGiaTri(dsHuy).ToString("N0") + " đ";
        }

      

        private void btnThemDong_Click(object sender, EventArgs e)
        {
            LoHangDTO lo = cboLoHang.SelectedItem as LoHangDTO;
            if (lo == null) return;

            try
            {
                dsHuy.Add(bll.TaoDongHuy(dsHuy, lo, (int)nudSoLuong.Value, cboLyDo.Text));
                LamMoiLuoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnLayLoHetHan_Click(object sender, EventArgs e)
        {
            if (dsLo == null) return;

            dsHuy.AddRange(bll.LayDongLoHetHan(dsLo, dsHuy));
            LamMoiLuoi();
        }

        private void btnPhieuMoi_Click(object sender, EventArgs e)
        {
            PhieuMoi();
        }

        private void btnLuuPhieu_Click(object sender, EventArgs e)
        {
            try
            {
                bll.LuuPhieu(txtSoPhieu.Text, dtpNgayLap.Value, maNhanVien, txtGhiChu.Text, dsHuy);
                MessageBox.Show("Đã lưu phiếu " + txtSoPhieu.Text + ".");
                PhieuMoi();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lưu được phiếu: " + ex.Message);
            }
        }

        private void lblTongGiaTri_Click(object sender, EventArgs e)
        {

        }

        private void FrmXuatHuy_Load(object sender, EventArgs e)
        {

        }
    }
}
