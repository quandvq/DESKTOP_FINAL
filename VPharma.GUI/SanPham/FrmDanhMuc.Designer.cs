namespace VPharma.GUI
{
    partial class FrmDanhMuc
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.tabDanhMuc = new System.Windows.Forms.TabControl();
            this.tabNhom = new System.Windows.Forms.TabPage();
            this.tabNSX = new System.Windows.Forms.TabPage();
            this.tabDVT = new System.Windows.Forms.TabPage();
            // Tab Nhóm sản phẩm
            this.tvNhom = new System.Windows.Forms.TreeView();
            this.lblTenNhom = new System.Windows.Forms.Label();
            this.txtTenNhom = new System.Windows.Forms.TextBox();
            this.lblNhomCha = new System.Windows.Forms.Label();
            this.cboNhomCha = new System.Windows.Forms.ComboBox();
            this.lblSoSanPham = new System.Windows.Forms.Label();
            this.btnThemNhom = new VPharma.GUI.VButton();
            this.btnLuuNhom = new VPharma.GUI.VButton();
            this.btnXoaNhom = new VPharma.GUI.VButton();
            // Tab Nhà sản xuất
            this.dgvNSX = new VPharma.GUI.VGrid();
            this.colTenNSX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colQuocGia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTenNSX = new System.Windows.Forms.Label();
            this.txtTenNSX = new System.Windows.Forms.TextBox();
            this.lblQuocGia = new System.Windows.Forms.Label();
            this.txtQuocGia = new System.Windows.Forms.TextBox();
            this.lblSoSanPhamNSX = new System.Windows.Forms.Label();
            this.btnThemNSX = new VPharma.GUI.VButton();
            this.btnLuuNSX = new VPharma.GUI.VButton();
            this.btnXoaNSX = new VPharma.GUI.VButton();
            // Tab Đơn vị tính
            this.dgvDVT = new VPharma.GUI.VGrid();
            this.colTenDVT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTenDVT = new System.Windows.Forms.Label();
            this.txtTenDVT = new System.Windows.Forms.TextBox();
            this.lblSoSanPhamDVT = new System.Windows.Forms.Label();
            this.btnThemDVT = new VPharma.GUI.VButton();
            this.btnLuuDVT = new VPharma.GUI.VButton();
            this.btnXoaDVT = new VPharma.GUI.VButton();
            this.tabDanhMuc.SuspendLayout();
            this.tabNhom.SuspendLayout();
            this.tabNSX.SuspendLayout();
            this.tabDVT.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNSX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDVT)).BeginInit();
            this.SuspendLayout();
            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new System.Drawing.Point(20, 15);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Quản lý danh mục";
            // tabDanhMuc
            this.tabDanhMuc.Controls.Add(this.tabNhom);
            this.tabDanhMuc.Controls.Add(this.tabNSX);
            this.tabDanhMuc.Controls.Add(this.tabDVT);
            this.tabDanhMuc.Location = new System.Drawing.Point(20, 65);
            this.tabDanhMuc.Name = "tabDanhMuc";
            this.tabDanhMuc.SelectedIndex = 0;
            this.tabDanhMuc.Size = new System.Drawing.Size(960, 515);
            // tabNhom
            this.tabNhom.Controls.Add(this.tvNhom);
            this.tabNhom.Controls.Add(this.lblTenNhom);
            this.tabNhom.Controls.Add(this.txtTenNhom);
            this.tabNhom.Controls.Add(this.lblNhomCha);
            this.tabNhom.Controls.Add(this.cboNhomCha);
            this.tabNhom.Controls.Add(this.lblSoSanPham);
            this.tabNhom.Controls.Add(this.btnThemNhom);
            this.tabNhom.Controls.Add(this.btnLuuNhom);
            this.tabNhom.Controls.Add(this.btnXoaNhom);
            this.tabNhom.Location = new System.Drawing.Point(4, 26);
            this.tabNhom.Name = "tabNhom";
            this.tabNhom.Size = new System.Drawing.Size(952, 485);
            this.tabNhom.Text = "Nhóm sản phẩm";
            // tabNSX
            this.tabNSX.Controls.Add(this.dgvNSX);
            this.tabNSX.Controls.Add(this.lblTenNSX);
            this.tabNSX.Controls.Add(this.txtTenNSX);
            this.tabNSX.Controls.Add(this.lblQuocGia);
            this.tabNSX.Controls.Add(this.txtQuocGia);
            this.tabNSX.Controls.Add(this.lblSoSanPhamNSX);
            this.tabNSX.Controls.Add(this.btnThemNSX);
            this.tabNSX.Controls.Add(this.btnLuuNSX);
            this.tabNSX.Controls.Add(this.btnXoaNSX);
            this.tabNSX.Location = new System.Drawing.Point(4, 26);
            this.tabNSX.Name = "tabNSX";
            this.tabNSX.Size = new System.Drawing.Size(952, 485);
            this.tabNSX.Text = "Nhà sản xuất";
            // tabDVT
            this.tabDVT.Controls.Add(this.dgvDVT);
            this.tabDVT.Controls.Add(this.lblTenDVT);
            this.tabDVT.Controls.Add(this.txtTenDVT);
            this.tabDVT.Controls.Add(this.lblSoSanPhamDVT);
            this.tabDVT.Controls.Add(this.btnThemDVT);
            this.tabDVT.Controls.Add(this.btnLuuDVT);
            this.tabDVT.Controls.Add(this.btnXoaDVT);
            this.tabDVT.Location = new System.Drawing.Point(4, 26);
            this.tabDVT.Name = "tabDVT";
            this.tabDVT.Size = new System.Drawing.Size(952, 485);
            this.tabDVT.Text = "Đơn vị tính";

            // ----- Tab Nhóm sản phẩm -----
            this.tvNhom.HideSelection = false;
            this.tvNhom.ItemHeight = 28;
            this.tvNhom.Location = new System.Drawing.Point(15, 15);
            this.tvNhom.Name = "tvNhom";
            this.tvNhom.Size = new System.Drawing.Size(450, 450);
            this.lblTenNhom.AutoSize = true;
            this.lblTenNhom.Location = new System.Drawing.Point(490, 15);
            this.lblTenNhom.Name = "lblTenNhom";
            this.lblTenNhom.Text = "Tên nhóm";
            this.txtTenNhom.Location = new System.Drawing.Point(490, 40);
            this.txtTenNhom.MaxLength = 100;
            this.txtTenNhom.Name = "txtTenNhom";
            this.txtTenNhom.Size = new System.Drawing.Size(440, 25);
            this.lblNhomCha.AutoSize = true;
            this.lblNhomCha.Location = new System.Drawing.Point(490, 85);
            this.lblNhomCha.Name = "lblNhomCha";
            this.lblNhomCha.Text = "Nhóm cha";
            this.cboNhomCha.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhomCha.Location = new System.Drawing.Point(490, 110);
            this.cboNhomCha.Name = "cboNhomCha";
            this.cboNhomCha.Size = new System.Drawing.Size(440, 25);
            this.lblSoSanPham.AutoSize = true;
            this.lblSoSanPham.Location = new System.Drawing.Point(490, 155);
            this.lblSoSanPham.Name = "lblSoSanPham";
            this.btnThemNhom.Location = new System.Drawing.Point(490, 195);
            this.btnThemNhom.Name = "btnThemNhom";
            this.btnThemNhom.Size = new System.Drawing.Size(130, 40);
            this.btnThemNhom.Text = "Thêm nhóm";
            this.btnLuuNhom.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuNhom.Location = new System.Drawing.Point(635, 195);
            this.btnLuuNhom.Name = "btnLuuNhom";
            this.btnLuuNhom.Size = new System.Drawing.Size(100, 40);
            this.btnLuuNhom.Text = "Lưu";
            this.btnXoaNhom.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnXoaNhom.Location = new System.Drawing.Point(750, 195);
            this.btnXoaNhom.Name = "btnXoaNhom";
            this.btnXoaNhom.Size = new System.Drawing.Size(100, 40);
            this.btnXoaNhom.Text = "Xóa";

            // ----- Tab Nhà sản xuất -----
            this.dgvNSX.AllowUserToDeleteRows = false;
            this.dgvNSX.AutoGenerateColumns = false;
            this.dgvNSX.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colTenNSX, this.colQuocGia});
            this.dgvNSX.Location = new System.Drawing.Point(15, 15);
            this.dgvNSX.Name = "dgvNSX";
            this.dgvNSX.ReadOnly = true;
            this.dgvNSX.Size = new System.Drawing.Size(450, 450);
            this.colTenNSX.DataPropertyName = "TenNSX";
            this.colTenNSX.HeaderText = "Tên nhà sản xuất";
            this.colTenNSX.Name = "colTenNSX";
            this.colQuocGia.DataPropertyName = "QuocGia";
            this.colQuocGia.HeaderText = "Quốc gia";
            this.colQuocGia.Name = "colQuocGia";
            this.lblTenNSX.AutoSize = true;
            this.lblTenNSX.Location = new System.Drawing.Point(490, 15);
            this.lblTenNSX.Name = "lblTenNSX";
            this.lblTenNSX.Text = "Tên nhà sản xuất";
            this.txtTenNSX.Location = new System.Drawing.Point(490, 40);
            this.txtTenNSX.MaxLength = 150;
            this.txtTenNSX.Name = "txtTenNSX";
            this.txtTenNSX.Size = new System.Drawing.Size(440, 25);
            this.lblQuocGia.AutoSize = true;
            this.lblQuocGia.Location = new System.Drawing.Point(490, 85);
            this.lblQuocGia.Name = "lblQuocGia";
            this.lblQuocGia.Text = "Quốc gia";
            this.txtQuocGia.Location = new System.Drawing.Point(490, 110);
            this.txtQuocGia.MaxLength = 50;
            this.txtQuocGia.Name = "txtQuocGia";
            this.txtQuocGia.Size = new System.Drawing.Size(440, 25);
            this.lblSoSanPhamNSX.AutoSize = true;
            this.lblSoSanPhamNSX.Location = new System.Drawing.Point(490, 155);
            this.lblSoSanPhamNSX.Name = "lblSoSanPhamNSX";
            this.btnThemNSX.Location = new System.Drawing.Point(490, 195);
            this.btnThemNSX.Name = "btnThemNSX";
            this.btnThemNSX.Size = new System.Drawing.Size(130, 40);
            this.btnThemNSX.Text = "Thêm mới";
            this.btnLuuNSX.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuNSX.Location = new System.Drawing.Point(635, 195);
            this.btnLuuNSX.Name = "btnLuuNSX";
            this.btnLuuNSX.Size = new System.Drawing.Size(100, 40);
            this.btnLuuNSX.Text = "Lưu";
            this.btnXoaNSX.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnXoaNSX.Location = new System.Drawing.Point(750, 195);
            this.btnXoaNSX.Name = "btnXoaNSX";
            this.btnXoaNSX.Size = new System.Drawing.Size(100, 40);
            this.btnXoaNSX.Text = "Xóa";

            // ----- Tab Đơn vị tính -----
            this.dgvDVT.AllowUserToDeleteRows = false;
            this.dgvDVT.AutoGenerateColumns = false;
            this.dgvDVT.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colTenDVT});
            this.dgvDVT.Location = new System.Drawing.Point(15, 15);
            this.dgvDVT.Name = "dgvDVT";
            this.dgvDVT.ReadOnly = true;
            this.dgvDVT.Size = new System.Drawing.Size(450, 450);
            this.colTenDVT.DataPropertyName = "TenDVT";
            this.colTenDVT.HeaderText = "Tên đơn vị tính";
            this.colTenDVT.Name = "colTenDVT";
            this.lblTenDVT.AutoSize = true;
            this.lblTenDVT.Location = new System.Drawing.Point(490, 15);
            this.lblTenDVT.Name = "lblTenDVT";
            this.lblTenDVT.Text = "Tên đơn vị tính";
            this.txtTenDVT.Location = new System.Drawing.Point(490, 40);
            this.txtTenDVT.MaxLength = 30;
            this.txtTenDVT.Name = "txtTenDVT";
            this.txtTenDVT.Size = new System.Drawing.Size(440, 25);
            this.lblSoSanPhamDVT.AutoSize = true;
            this.lblSoSanPhamDVT.Location = new System.Drawing.Point(490, 85);
            this.lblSoSanPhamDVT.Name = "lblSoSanPhamDVT";
            this.btnThemDVT.Location = new System.Drawing.Point(490, 125);
            this.btnThemDVT.Name = "btnThemDVT";
            this.btnThemDVT.Size = new System.Drawing.Size(130, 40);
            this.btnThemDVT.Text = "Thêm mới";
            this.btnLuuDVT.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuuDVT.Location = new System.Drawing.Point(635, 125);
            this.btnLuuDVT.Name = "btnLuuDVT";
            this.btnLuuDVT.Size = new System.Drawing.Size(100, 40);
            this.btnLuuDVT.Text = "Lưu";
            this.btnXoaDVT.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnXoaDVT.Location = new System.Drawing.Point(750, 125);
            this.btnXoaDVT.Name = "btnXoaDVT";
            this.btnXoaDVT.Size = new System.Drawing.Size(100, 40);
            this.btnXoaDVT.Text = "Xóa";

            // FrmDanhMuc
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.tabDanhMuc);
            this.Name = "FrmDanhMuc";
            this.Text = "Quản lý danh mục";
            ((System.ComponentModel.ISupportInitialize)(this.dgvNSX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDVT)).EndInit();
            this.tabDanhMuc.ResumeLayout(false);
            this.tabNhom.ResumeLayout(false);
            this.tabNhom.PerformLayout();
            this.tabNSX.ResumeLayout(false);
            this.tabNSX.PerformLayout();
            this.tabDVT.ResumeLayout(false);
            this.tabDVT.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.TabControl tabDanhMuc;
        private System.Windows.Forms.TabPage tabNhom;
        private System.Windows.Forms.TabPage tabNSX;
        private System.Windows.Forms.TabPage tabDVT;

        private System.Windows.Forms.TreeView tvNhom;
        private System.Windows.Forms.Label lblTenNhom;
        private System.Windows.Forms.TextBox txtTenNhom;
        private System.Windows.Forms.Label lblNhomCha;
        private System.Windows.Forms.ComboBox cboNhomCha;
        private System.Windows.Forms.Label lblSoSanPham;
        private VPharma.GUI.VButton btnThemNhom;
        private VPharma.GUI.VButton btnLuuNhom;
        private VPharma.GUI.VButton btnXoaNhom;

        private VPharma.GUI.VGrid dgvNSX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenNSX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuocGia;
        private System.Windows.Forms.Label lblTenNSX;
        private System.Windows.Forms.TextBox txtTenNSX;
        private System.Windows.Forms.Label lblQuocGia;
        private System.Windows.Forms.TextBox txtQuocGia;
        private System.Windows.Forms.Label lblSoSanPhamNSX;
        private VPharma.GUI.VButton btnThemNSX;
        private VPharma.GUI.VButton btnLuuNSX;
        private VPharma.GUI.VButton btnXoaNSX;

        private VPharma.GUI.VGrid dgvDVT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTenDVT;
        private System.Windows.Forms.Label lblTenDVT;
        private System.Windows.Forms.TextBox txtTenDVT;
        private System.Windows.Forms.Label lblSoSanPhamDVT;
        private VPharma.GUI.VButton btnThemDVT;
        private VPharma.GUI.VButton btnLuuDVT;
        private VPharma.GUI.VButton btnXoaDVT;
    }
}