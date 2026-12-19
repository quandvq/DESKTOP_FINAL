using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI
{
    public partial class FrmDanhMuc : ModuleFormBase
    {
        private NhomSanPhamBLL nhomBll = new NhomSanPhamBLL();
        private NhaSanXuatBLL nsxBll = new NhaSanXuatBLL();
        private DonViTinhBLL dvtBll = new DonViTinhBLL();

        private List<NhomSanPhamDTO> dsNhom;
        private int maNhomDangChon = 0; 
        private int maNSXDangChon = 0;
        private int maDVTDangChon = 0;

        public FrmDanhMuc()
        {
            InitializeComponent();

            WireClick(btnThemNhom, btnThemNhom_Click);
            WireClick(btnLuuNhom, btnLuuNhom_Click);
            WireClick(btnXoaNhom, btnXoaNhom_Click);
            tvNhom.AfterSelect += (sender, e) => SafeRun(HienThongTinNhom);

            WireClick(btnThemNSX, btnThemNSX_Click);
            WireClick(btnLuuNSX, btnLuuNSX_Click);
            WireClick(btnXoaNSX, btnXoaNSX_Click);
            WireSelectionChanged(dgvNSX, dgvNSX_SelectionChanged);

            WireClick(btnThemDVT, btnThemDVT_Click);
            WireClick(btnLuuDVT, btnLuuDVT_Click);
            WireClick(btnXoaDVT, btnXoaDVT_Click);
            WireSelectionChanged(dgvDVT, dgvDVT_SelectionChanged);
        }

        protected override void ApplyTheme()
        {
            ThemeManager.StyleButton(btnLuuNhom, ThemeManager.ButtonKind.Primary);
            ThemeManager.StyleButton(btnXoaNhom, ThemeManager.ButtonKind.Danger);
            ThemeManager.StyleButton(btnLuuNSX, ThemeManager.ButtonKind.Primary);
            ThemeManager.StyleButton(btnXoaNSX, ThemeManager.ButtonKind.Danger);
            ThemeManager.StyleButton(btnLuuDVT, ThemeManager.ButtonKind.Primary);
            ThemeManager.StyleButton(btnXoaDVT, ThemeManager.ButtonKind.Danger);

            tabNhom.BackColor = ThemeManager.PageBackground;
            tabNSX.BackColor = ThemeManager.PageBackground;
            tabDVT.BackColor = ThemeManager.PageBackground;
            lblTieuDe.Font = ThemeManager.LargeTitleFont;
            lblSoSanPham.ForeColor = ThemeManager.TextMuted;
            lblSoSanPhamNSX.ForeColor = ThemeManager.TextMuted;
            lblSoSanPhamDVT.ForeColor = ThemeManager.TextMuted;
        }

        protected override void OnRuntimeLoad()
        {
            TaiNhom();
            TaiNSX();
            TaiDVT();
        }

        private bool XacNhanXoa(string ten)
        {
            DialogResult traLoi = MessageBox.Show("Bạn có chắc muốn xóa " + ten + "?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return traLoi == DialogResult.Yes;
        }


        private void TaiNhom()
        {
            dsNhom = nhomBll.LayTatCa();

            tvNhom.Nodes.Clear();
            ThemNut(tvNhom.Nodes, null);
            tvNhom.ExpandAll();

            List<NhomSanPhamDTO> dsCha = new List<NhomSanPhamDTO>();
            dsCha.Add(new NhomSanPhamDTO { MaNhom = 0, TenNhom = "Không có" });
            dsCha.AddRange(dsNhom);

            cboNhomCha.DataSource = dsCha;
            cboNhomCha.DisplayMember = "TenNhom";
            cboNhomCha.ValueMember = "MaNhom";

            LamMoiNhom();
        }

        private void ThemNut(TreeNodeCollection cacNut, int? maCha)
        {
            foreach (NhomSanPhamDTO nhom in dsNhom)
            {
                if (nhom.MaNhomCha == maCha)
                {
                    TreeNode nut = cacNut.Add(nhom.TenNhom);
                    nut.Tag = nhom;
                    ThemNut(nut.Nodes, nhom.MaNhom);
                }
            }
        }

        private void LamMoiNhom()
        {
            maNhomDangChon = 0;
            tvNhom.SelectedNode = null;
            txtTenNhom.Clear();
            cboNhomCha.SelectedIndex = 0;
            lblSoSanPham.Text = "";
            btnXoaNhom.Enabled = false;
        }

        private void HienThongTinNhom()
        {
            if (tvNhom.SelectedNode == null) return;

            NhomSanPhamDTO nhom = (NhomSanPhamDTO)tvNhom.SelectedNode.Tag;

            maNhomDangChon = nhom.MaNhom;
            txtTenNhom.Text = nhom.TenNhom;
            cboNhomCha.SelectedValue = nhom.MaNhomCha ?? 0;
            lblSoSanPham.Text = "Số sản phẩm thuộc nhóm này: " + nhomBll.DemSanPham(nhom.MaNhom);
            btnXoaNhom.Enabled = true;
        }

        private void btnThemNhom_Click(object sender, EventArgs e)
        {
            LamMoiNhom();
            txtTenNhom.Focus();
        }

        private void btnLuuNhom_Click(object sender, EventArgs e)
        {
            int maCha = (int)cboNhomCha.SelectedValue;

            NhomSanPhamDTO nhom = new NhomSanPhamDTO();
            nhom.MaNhom = maNhomDangChon;
            nhom.TenNhom = txtTenNhom.Text;
            if (maCha != 0) nhom.MaNhomCha = maCha;

            string loi = nhomBll.Luu(nhom);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiNhom();
            Info("Đã lưu nhóm sản phẩm.");
        }

        private void btnXoaNhom_Click(object sender, EventArgs e)
        {
            if (!XacNhanXoa("nhóm này")) return;

            string loi = nhomBll.Xoa(maNhomDangChon);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiNhom();
            Info("Đã xóa nhóm sản phẩm.");
        }


        private void TaiNSX()
        {
            dgvNSX.DataSource = nsxBll.LayTatCa();
            LamMoiNSX();
        }

        private void LamMoiNSX()
        {
            maNSXDangChon = 0;
            dgvNSX.ClearSelection();
            txtTenNSX.Clear();
            txtQuocGia.Clear();
            lblSoSanPhamNSX.Text = "";
            btnXoaNSX.Enabled = false;
        }

        private void dgvNSX_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNSX.SelectedRows.Count == 0) return;

            NhaSanXuatDTO nsx = (NhaSanXuatDTO)dgvNSX.SelectedRows[0].DataBoundItem;

            maNSXDangChon = nsx.MaNSX;
            txtTenNSX.Text = nsx.TenNSX;
            txtQuocGia.Text = nsx.QuocGia;
            lblSoSanPhamNSX.Text = "Số sản phẩm của nhà sản xuất này: " + nsxBll.DemSanPham(nsx.MaNSX);
            btnXoaNSX.Enabled = true;
        }

        private void btnThemNSX_Click(object sender, EventArgs e)
        {
            LamMoiNSX();
            txtTenNSX.Focus();
        }

        private void btnLuuNSX_Click(object sender, EventArgs e)
        {
            NhaSanXuatDTO nsx = new NhaSanXuatDTO();
            nsx.MaNSX = maNSXDangChon;
            nsx.TenNSX = txtTenNSX.Text;
            nsx.QuocGia = txtQuocGia.Text;

            string loi = nsxBll.Luu(nsx);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiNSX();
            Info("Đã lưu nhà sản xuất.");
        }

        private void btnXoaNSX_Click(object sender, EventArgs e)
        {
            if (!XacNhanXoa("nhà sản xuất này")) return;

            string loi = nsxBll.Xoa(maNSXDangChon);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiNSX();
            Info("Đã xóa nhà sản xuất.");
        }


        private void TaiDVT()
        {
            dgvDVT.DataSource = dvtBll.LayTatCa();
            LamMoiDVT();
        }

        private void LamMoiDVT()
        {
            maDVTDangChon = 0;
            dgvDVT.ClearSelection();
            txtTenDVT.Clear();
            lblSoSanPhamDVT.Text = "";
            btnXoaDVT.Enabled = false;
        }

        private void dgvDVT_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDVT.SelectedRows.Count == 0) return;

            DonViTinhDTO dvt = (DonViTinhDTO)dgvDVT.SelectedRows[0].DataBoundItem;

            maDVTDangChon = dvt.MaDVT;
            txtTenDVT.Text = dvt.TenDVT;
            lblSoSanPhamDVT.Text = "Số sản phẩm dùng đơn vị này: " + dvtBll.DemSanPham(dvt.MaDVT);
            btnXoaDVT.Enabled = true;
        }

        private void btnThemDVT_Click(object sender, EventArgs e)
        {
            LamMoiDVT();
            txtTenDVT.Focus();
        }

        private void btnLuuDVT_Click(object sender, EventArgs e)
        {
            DonViTinhDTO dvt = new DonViTinhDTO();
            dvt.MaDVT = maDVTDangChon;
            dvt.TenDVT = txtTenDVT.Text;

            string loi = dvtBll.Luu(dvt);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiDVT();
            Info("Đã lưu đơn vị tính.");
        }

        private void btnXoaDVT_Click(object sender, EventArgs e)
        {
            if (!XacNhanXoa("đơn vị tính này")) return;

            string loi = dvtBll.Xoa(maDVTDangChon);
            if (loi != null)
            {
                UiHelpers.ShowWarning(loi);
                return;
            }

            TaiDVT();
            Info("Đã xóa đơn vị tính.");
        }
    }
}