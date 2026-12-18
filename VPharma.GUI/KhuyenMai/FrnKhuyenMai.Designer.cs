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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.lblRoleBadge = new System.Windows.Forms.Label();

            this.tabMain = new System.Windows.Forms.TabControl();
            this.tpKhuyenMai = new System.Windows.Forms.TabPage();
            this.dgvKhuyenMai = new System.Windows.Forms.DataGridView();
            this.pnlChiTiet = new System.Windows.Forms.Panel();
            this.lblCTTitle = new System.Windows.Forms.Label();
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
            this.btnThem = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnBatTat = new System.Windows.Forms.Button();

            this.tpVoucher = new System.Windows.Forms.TabPage();
            this.dgvVoucher = new System.Windows.Forms.DataGridView();

            this.tabMain.SuspendLayout();
            this.tpKhuyenMai.SuspendLayout();
            this.tpVoucher.SuspendLayout();
            this.pnlChiTiet.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKhuyenMai)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVoucher)).BeginInit();
            this.SuspendLayout();

            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Text = "Khuyến mãi và voucher";

            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.SlateGray;
            this.lblSubTitle.Location = new System.Drawing.Point(22, 42);
            this.lblSubTitle.Text = "FrmKhuyenMai trong pnlDesktop của FrmChinh";

            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(232, 240, 254);
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(30, 78, 140);
            this.lblRoleBadge.Location = new System.Drawing.Point(790, 18);
            this.lblRoleBadge.Size = new System.Drawing.Size(250, 26);
            this.lblRoleBadge.Text = "Chủ nhà thuốc: sửa  •  Nhân viên: chỉ xem";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.tabMain.Controls.Add(this.tpKhuyenMai);
            this.tabMain.Controls.Add(this.tpVoucher);
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabMain.Location = new System.Drawing.Point(20, 68);
            this.tabMain.Size = new System.Drawing.Size(1020, 540);

            this.tpKhuyenMai.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.tpKhuyenMai.Controls.Add(this.dgvKhuyenMai);
            this.tpKhuyenMai.Controls.Add(this.pnlChiTiet);
            this.tpKhuyenMai.Padding = new System.Windows.Forms.Padding(8);
            this.tpKhuyenMai.Text = "Chương trình khuyến mãi";

            this.dgvKhuyenMai.AllowUserToAddRows = false;
            this.dgvKhuyenMai.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKhuyenMai.BackgroundColor = System.Drawing.Color.White;
            this.dgvKhuyenMai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvKhuyenMai.ColumnHeadersHeight = 34;
            this.dgvKhuyenMai.EnableHeadersVisualStyles = false;
            this.dgvKhuyenMai.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvKhuyenMai.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvKhuyenMai.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvKhuyenMai.Location = new System.Drawing.Point(10, 10);
            this.dgvKhuyenMai.ReadOnly = true;
            this.dgvKhuyenMai.RowHeadersVisible = false;
            this.dgvKhuyenMai.RowTemplate.Height = 32;
            this.dgvKhuyenMai.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKhuyenMai.Size = new System.Drawing.Size(634, 488);
            this.dgvKhuyenMai.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvKhuyenMai_CellClick);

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
            this.pnlChiTiet.Size = new System.Drawing.Size(344, 488);

            this.lblCTTitle.AutoSize = true;
            this.lblCTTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCTTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblCTTitle.Location = new System.Drawing.Point(16, 12);
            this.lblCTTitle.Text = "Chi tiết chương trình";

            this.lbl1.AutoSize = true; this.lbl1.ForeColor = System.Drawing.Color.DimGray;
            this.lbl1.Location = new System.Drawing.Point(16, 44); this.lbl1.Text = "Tên chương trình";
            this.txtTenKM.Location = new System.Drawing.Point(16, 63); this.txtTenKM.Size = new System.Drawing.Size(308, 24);

            this.lbl2.AutoSize = true; this.lbl2.ForeColor = System.Drawing.Color.DimGray;
            this.lbl2.Location = new System.Drawing.Point(16, 96); this.lbl2.Text = "Loại áp dụng";
            this.cboLoai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboLoai.Location = new System.Drawing.Point(16, 115); this.cboLoai.Size = new System.Drawing.Size(148, 24);

            this.lbl3.AutoSize = true; this.lbl3.ForeColor = System.Drawing.Color.DimGray;
            this.lbl3.Location = new System.Drawing.Point(176, 96); this.lbl3.Text = "Hình thức giảm";
            this.cboHinhThuc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHinhThuc.Location = new System.Drawing.Point(176, 115); this.cboHinhThuc.Size = new System.Drawing.Size(148, 24);

            this.lbl4.AutoSize = true; this.lbl4.ForeColor = System.Drawing.Color.DimGray;
            this.lbl4.Location = new System.Drawing.Point(16, 148); this.lbl4.Text = "Giá trị giảm";
            this.txtGiaTri.Location = new System.Drawing.Point(16, 167); this.txtGiaTri.Size = new System.Drawing.Size(148, 24);

            this.lbl5.AutoSize = true; this.lbl5.ForeColor = System.Drawing.Color.DimGray;
            this.lbl5.Location = new System.Drawing.Point(176, 148); this.lbl5.Text = "Giảm tối đa (đ)";
            this.txtGiamToiDa.Location = new System.Drawing.Point(176, 167); this.txtGiamToiDa.Size = new System.Drawing.Size(148, 24);

            this.lbl6.AutoSize = true; this.lbl6.ForeColor = System.Drawing.Color.DimGray;
            this.lbl6.Location = new System.Drawing.Point(16, 200); this.lbl6.Text = "Từ ngày";
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(16, 219); this.dtpTuNgay.Size = new System.Drawing.Size(148, 24);

            this.lbl7.AutoSize = true; this.lbl7.ForeColor = System.Drawing.Color.DimGray;
            this.lbl7.Location = new System.Drawing.Point(176, 200); this.lbl7.Text = "Đến ngày";
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(176, 219); this.dtpDenNgay.Size = new System.Drawing.Size(148, 24);

            this.chkDangBat.AutoSize = true;
            this.chkDangBat.Checked = true;
            this.chkDangBat.Location = new System.Drawing.Point(16, 254);
            this.chkDangBat.Text = "Đang bật";

            this.lblSanPhamApDung.AutoSize = true;
            this.lblSanPhamApDung.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSanPhamApDung.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblSanPhamApDung.Location = new System.Drawing.Point(16, 286);
            this.lblSanPhamApDung.Text = "Sản phẩm áp dụng (0 sản phẩm)";

            this.lstSanPhamApDung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstSanPhamApDung.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lstSanPhamApDung.FormattingEnabled = true;
            this.lstSanPhamApDung.ItemHeight = 16;
            this.lstSanPhamApDung.Location = new System.Drawing.Point(16, 308);
            this.lstSanPhamApDung.Size = new System.Drawing.Size(308, 114);

            this.btnThem.BackColor = System.Drawing.Color.White;
            this.btnThem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThem.Location = new System.Drawing.Point(16, 438);
            this.btnThem.Size = new System.Drawing.Size(96, 34);
            this.btnThem.Text = "Thêm mới";
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            this.btnLuu.BackColor = System.Drawing.Color.FromArgb(26, 79, 139);
            this.btnLuu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLuu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLuu.ForeColor = System.Drawing.Color.White;
            this.btnLuu.Location = new System.Drawing.Point(122, 438);
            this.btnLuu.Size = new System.Drawing.Size(96, 34);
            this.btnLuu.Text = "Lưu";
            this.btnLuu.UseVisualStyleBackColor = false;
            this.btnLuu.Click += new System.EventHandler(this.btnLuu_Click);

            this.btnBatTat.BackColor = System.Drawing.Color.White;
            this.btnBatTat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBatTat.Location = new System.Drawing.Point(228, 438);
            this.btnBatTat.Size = new System.Drawing.Size(96, 34);
            this.btnBatTat.Text = "Bật / Tắt";
            this.btnBatTat.Click += new System.EventHandler(this.btnBatTat_Click);

            this.tpVoucher.BackColor = System.Drawing.Color.White;
            this.tpVoucher.Controls.Add(this.dgvVoucher);
            this.tpVoucher.Padding = new System.Windows.Forms.Padding(10);
            this.tpVoucher.Text = "Voucher";

            this.dgvVoucher.AllowUserToAddRows = false;
            this.dgvVoucher.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVoucher.BackgroundColor = System.Drawing.Color.White;
            this.dgvVoucher.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvVoucher.ColumnHeadersHeight = 34;
            this.dgvVoucher.EnableHeadersVisualStyles = false;
            this.dgvVoucher.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvVoucher.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvVoucher.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvVoucher.Location = new System.Drawing.Point(10, 10);
            this.dgvVoucher.ReadOnly = true;
            this.dgvVoucher.RowHeadersVisible = false;
            this.dgvVoucher.RowTemplate.Height = 32;
            this.dgvVoucher.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVoucher.Size = new System.Drawing.Size(990, 488);

            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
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

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tpKhuyenMai;
        private System.Windows.Forms.DataGridView dgvKhuyenMai;
        private System.Windows.Forms.Panel pnlChiTiet;
        private System.Windows.Forms.Label lblCTTitle;
        private System.Windows.Forms.Label lbl1, lbl2, lbl3, lbl4, lbl5, lbl6, lbl7;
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
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnBatTat;
        private System.Windows.Forms.TabPage tpVoucher;
        private System.Windows.Forms.DataGridView dgvVoucher;
    }
}