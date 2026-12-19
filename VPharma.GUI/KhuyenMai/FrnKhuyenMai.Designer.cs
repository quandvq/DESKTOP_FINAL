namespace VPharma.GUI.KhuyenMai
{
    partial class FrmKhuyenMai
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new VPharma.GUI.VTitle();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblRoleBadge = new System.Windows.Forms.Label();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tpKhuyenMai = new System.Windows.Forms.TabPage();
            this.dgvKhuyenMai = new VPharma.GUI.VGrid();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.lblCTTitle = new VPharma.GUI.VTitle();
            this.lbl1 = new System.Windows.Forms.Label();
            this.txtTenKM = new System.Windows.Forms.TextBox();
            this.lbl2 = new System.Windows.Forms.Label();
            this.cboLoai = new System.Windows.Forms.ComboBox();
            this.lbl3 = new System.Windows.Forms.Label();
            this.cboHinhThuc = new System.Windows.Forms.ComboBox();
            this.lbl4 = new System.Windows.Forms.Label();
            this.txtGiaTri = new System.Windows.Forms.TextBox();
            this.lbl5 = new System.Windows.Forms.Label();
            this.txtGiamToiDa = new System.Windows.Forms.TextBox();
            this.lbl6 = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lbl7 = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.chkDangBat = new System.Windows.Forms.CheckBox();
            this.lblSanPhamApDung = new System.Windows.Forms.Label();
            this.lstSanPhamApDung = new System.Windows.Forms.ListBox();
            this.btnThem = new VPharma.GUI.VButton();
            this.btnLuu = new VPharma.GUI.VButton();
            this.btnBatTat = new VPharma.GUI.VButton();
            this.tpVoucher = new System.Windows.Forms.TabPage();
            this.dgvVoucher = new VPharma.GUI.VGrid();
            this.tabMain.SuspendLayout();
            this.tpKhuyenMai.SuspendLayout();
            this.tpVoucher.SuspendLayout();
            this.pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhuyenMai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVoucher)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Khuyến mãi và voucher";
            //
            // lblSubTitle
            //
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubTitle.Location = new System.Drawing.Point(22, 42);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Text = "FrmKhuyenMai trong pnlDesktop của FrmChinh";
            //
            // lblRoleBadge
            //
            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(86)))), ((int)(((byte)(163)))));
            this.lblRoleBadge.Location = new System.Drawing.Point(790, 18);
            this.lblRoleBadge.Name = "lblRoleBadge";
            this.lblRoleBadge.Size = new System.Drawing.Size(250, 26);
            this.lblRoleBadge.Text = "Chủ nhà thuốc: sửa  •  Nhân viên: chỉ xem";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tpKhuyenMai);
            this.tabMain.Controls.Add(this.tpVoucher);
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabMain.Location = new System.Drawing.Point(20, 68);
            this.tabMain.Name = "tabMain";
            this.tabMain.Size = new System.Drawing.Size(1020, 540);
            //
            // tpKhuyenMai
            //
            this.tpKhuyenMai.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.tpKhuyenMai.Controls.Add(this.dgvKhuyenMai);
            this.tpKhuyenMai.Controls.Add(this.pnlChiTiet);
            this.tpKhuyenMai.Name = "tpKhuyenMai";
            this.tpKhuyenMai.Padding = new System.Windows.Forms.Padding(8);
            this.tpKhuyenMai.Text = "Chương trình khuyến mãi";
            //
            // dgvKhuyenMai
            //
            this.dgvKhuyenMai.Location = new System.Drawing.Point(10, 10);
            this.dgvKhuyenMai.Name = "dgvKhuyenMai";
            this.dgvKhuyenMai.ReadOnly = true;
            this.dgvKhuyenMai.Size = new System.Drawing.Size(634, 488);
            this.dgvKhuyenMai.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKhuyenMai_CellClick);
            //
            // pnlChiTiet
            //
            this.pnlChiTiet.BackColor = System.Drawing.Color.White;
            this.pnlChiTiet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChiTiet.Controls.Add(this.lblCTTitle);
            this.pnlChiTiet.Controls.Add(this.lbl1);
            this.pnlChiTiet.Controls.Add(this.txtTenKM);
            this.pnlChiTiet.Controls.Add(this.lbl2);
            this.pnlChiTiet.Controls.Add(this.cboLoai);
            this.pnlChiTiet.Controls.Add(this.lbl3);
            this.pnlChiTiet.Controls.Add(this.cboHinhThuc);
            this.pnlChiTiet.Controls.Add(this.lbl4);
            this.pnlChiTiet.Controls.Add(this.txtGiaTri);
            this.pnlChiTiet.Controls.Add(this.lbl5);
            this.pnlChiTiet.Controls.Add(this.txtGiamToiDa);
            this.pnlChiTiet.Controls.Add(this.lbl6);
            this.pnlChiTiet.Controls.Add(this.dtpTuNgay);
            this.pnlChiTiet.Controls.Add(this.lbl7);
            this.pnlChiTiet.Controls.Add(this.dtpDenNgay);
            this.pnlChiTiet.Controls.Add(this.chkDangBat);
            this.pnlChiTiet.Controls.Add(this.lblSanPhamApDung);
            this.pnlChiTiet.Controls.Add(this.lstSanPhamApDung);
            this.pnlChiTiet.Controls.Add(this.btnThem);
            this.pnlChiTiet.Controls.Add(this.btnLuu);
            this.pnlChiTiet.Controls.Add(this.btnBatTat);
            this.pnlChiTiet.Location = new System.Drawing.Point(656, 10);
            this.pnlChiTiet.Name = "pnlChiTiet";
            this.pnlChiTiet.Size = new System.Drawing.Size(344, 488);
            //
            // lblCTTitle
            //
            this.lblCTTitle.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblCTTitle.Location = new System.Drawing.Point(16, 12);
            this.lblCTTitle.Name = "lblCTTitle";
            this.lblCTTitle.Text = "Chi tiết chương trình";
            //
            // lbl1
            //
            this.lbl1.AutoSize = true;
            this.lbl1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lbl1.Location = new System.Drawing.Point(16, 44);
            this.lbl1.Name = "lbl1";
            this.lbl1.Text = "Tên chương trình";
            //
            // txtTenKM
            //
            this.txtTenKM.Location = new System.Drawing.Point(16, 63);
            this.txtTenKM.Name = "txtTenKM";
            this.txtTenKM.Size = new System.Drawing.Size(308, 24);
            //
            // lbl2
            //
            this.lbl2.AutoSize = true;
            this.lbl2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lbl2.Location = new System.Drawing.Point(16, 96);
            this.lbl2.Name = "lbl2";
            this.lbl2.Text = "Loại áp dụng";
            //
            // cboLoai
            //
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.Location = new System.Drawing.Point(16, 115);
            this.cboLoai.Name = "cboLoai";
            this.cboLoai.Size = new System.Drawing.Size(148, 24);
            //
            // lbl3
            //
            this.lbl3.AutoSize = true;
            this.lbl3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lbl3.Location = new System.Drawing.Point(176, 96);
            this.lbl3.Name = "lbl3";
            this.lbl3.Text = "Hình thức giảm";
            //
            // cboHinhThuc
            //
            this.cboHinhThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHinhThuc.Location = new System.Drawing.Point(176, 115);
            this.cboHinhThuc.Name = "cboHinhThuc";
            this.cboHinhThuc.Size = new System.Drawing.Size(148, 24);
            //
            // lbl4
            //
            this.lbl4.AutoSize = true;
            this.lbl4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lbl4.Location = new System.Drawing.Point(16, 148);
            this.lbl4.Name = "lbl4";
            this.lbl4.Text = "Giá trị giảm";
            //
            // txtGiaTri
            //
            this.txtGiaTri.Location = new System.Drawing.Point(16, 167);
            this.txtGiaTri.Name = "txtGiaTri";
            this.txtGiaTri.Size = new System.Drawing.Size(148, 24);
            //
            // lbl5
            //
            this.lbl5.AutoSize = true;
            this.lbl5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lbl5.Location = new System.Drawing.Point(176, 148);
            this.lbl5.Name = "lbl5";
            this.lbl5.Text = "Giảm tối đa (đ)";
            //
            // txtGiamToiDa
            //
            this.txtGiamToiDa.Location = new System.Drawing.Point(176, 167);
            this.txtGiamToiDa.Name = "txtGiamToiDa";
            this.txtGiamToiDa.Size = new System.Drawing.Size(148, 24);
            //
            // lbl6
            //
            this.lbl6.AutoSize = true;
            this.lbl6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lbl6.Location = new System.Drawing.Point(16, 200);
            this.lbl6.Name = "lbl6";
            this.lbl6.Text = "Từ ngày";
            //
            // dtpTuNgay
            //
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(16, 219);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(148, 24);
            //
            // lbl7
            //
            this.lbl7.AutoSize = true;
            this.lbl7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lbl7.Location = new System.Drawing.Point(176, 200);
            this.lbl7.Name = "lbl7";
            this.lbl7.Text = "Đến ngày";
            //
            // dtpDenNgay
            //
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(176, 219);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(148, 24);
            //
            // chkDangBat
            //
            this.chkDangBat.AutoSize = true;
            this.chkDangBat.Checked = true;
            this.chkDangBat.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkDangBat.Location = new System.Drawing.Point(16, 254);
            this.chkDangBat.Name = "chkDangBat";
            this.chkDangBat.Text = "Đang bật";
            //
            // lblSanPhamApDung
            //
            this.lblSanPhamApDung.AutoSize = true;
            this.lblSanPhamApDung.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.lblSanPhamApDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(101)))));
            this.lblSanPhamApDung.Location = new System.Drawing.Point(16, 286);
            this.lblSanPhamApDung.Name = "lblSanPhamApDung";
            this.lblSanPhamApDung.Text = "Sản phẩm áp dụng (0 sản phẩm)";
            //
            // lstSanPhamApDung
            //
            this.lstSanPhamApDung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstSanPhamApDung.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstSanPhamApDung.FormattingEnabled = true;
            this.lstSanPhamApDung.ItemHeight = 16;
            this.lstSanPhamApDung.Location = new System.Drawing.Point(16, 308);
            this.lstSanPhamApDung.Name = "lstSanPhamApDung";
            this.lstSanPhamApDung.Size = new System.Drawing.Size(308, 114);
            //
            // btnThem
            //
            this.btnThem.Location = new System.Drawing.Point(16, 438);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(96, 34);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            //
            // btnLuu
            //
            this.btnLuu.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnLuu.Location = new System.Drawing.Point(122, 438);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(96, 34);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            //
            // btnBatTat
            //
            this.btnBatTat.Location = new System.Drawing.Point(228, 438);
            this.btnBatTat.Name = "btnBatTat";
            this.btnBatTat.Size = new System.Drawing.Size(96, 34);
            this.btnBatTat.Text = "Bật / Tắt";
            this.btnBatTat.Click += new System.EventHandler(this.btnBatTat_Click);
            //
            // tpVoucher
            //
            this.tpVoucher.BackColor = System.Drawing.Color.White;
            this.tpVoucher.Controls.Add(this.dgvVoucher);
            this.tpVoucher.Name = "tpVoucher";
            this.tpVoucher.Padding = new System.Windows.Forms.Padding(10);
            this.tpVoucher.Text = "Voucher";
            //
            // dgvVoucher
            //
            this.dgvVoucher.Location = new System.Drawing.Point(10, 10);
            this.dgvVoucher.Name = "dgvVoucher";
            this.dgvVoucher.ReadOnly = true;
            this.dgvVoucher.Size = new System.Drawing.Size(990, 488);
            //
            // FrmKhuyenMai
            //
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1060, 628);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.lblRoleBadge);
            this.Controls.Add(this.tabMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmKhuyenMai";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Khuyến mãi và voucher - V-Pharma";
            this.Load += new System.EventHandler(this.FrmKhuyenMai_Load);
            this.tabMain.ResumeLayout(false);
            this.tpKhuyenMai.ResumeLayout(false);
            this.tpVoucher.ResumeLayout(false);
            this.pnlChiTiet.ResumeLayout(false);
            this.pnlChiTiet.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhuyenMai)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVoucher)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private VPharma.GUI.VTitle lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tpKhuyenMai;
        private VPharma.GUI.VGrid dgvKhuyenMai;
        private System.Windows.Forms.Panel pnlChiTiet;
        private VPharma.GUI.VTitle lblCTTitle;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.Label lbl4;
        private System.Windows.Forms.Label lbl5;
        private System.Windows.Forms.Label lbl6;
        private System.Windows.Forms.Label lbl7;
        private System.Windows.Forms.TextBox txtTenKM;
        private System.Windows.Forms.ComboBox cboLoai;
        private System.Windows.Forms.ComboBox cboHinhThuc;
        private System.Windows.Forms.TextBox txtGiaTri;
        private System.Windows.Forms.TextBox txtGiamToiDa;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.CheckBox chkDangBat;
        private System.Windows.Forms.Label lblSanPhamApDung;
        private System.Windows.Forms.ListBox lstSanPhamApDung;
        private VPharma.GUI.VButton btnThem;
        private VPharma.GUI.VButton btnLuu;
        private VPharma.GUI.VButton btnBatTat;
        private System.Windows.Forms.TabPage tpVoucher;
        private VPharma.GUI.VGrid dgvVoucher;
    }
}
