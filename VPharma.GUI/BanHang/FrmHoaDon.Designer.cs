namespace VPharma.GUI.BanHang
{
    partial class FrmHoaDon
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

            this.pnlFilter = new System.Windows.Forms.Panel();
            this.lblTuNgay = new System.Windows.Forms.Label();
            this.dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new System.Windows.Forms.Label();
            this.dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this.lblNhanVien = new System.Windows.Forms.Label();
            this.cboNhanVien = new System.Windows.Forms.ComboBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblTrangThai = new System.Windows.Forms.Label();
            this.cboTrangThai = new System.Windows.Forms.ComboBox();
            this.btnTim = new System.Windows.Forms.Button();

            this.tabMain = new System.Windows.Forms.TabControl();
            this.tpHoaDon = new System.Windows.Forms.TabPage();
            this.dgvHoaDon = new System.Windows.Forms.DataGridView();
            this.lblChiTietTitle = new System.Windows.Forms.Label();
            this.dgvChiTiet = new System.Windows.Forms.DataGridView();
            this.btnInLai = new System.Windows.Forms.Button();
            this.btnGuiYeuCauHuy = new System.Windows.Forms.Button();

            this.tpYeuCauHuy = new System.Windows.Forms.TabPage();
            this.dgvYeuCauHuy = new System.Windows.Forms.DataGridView();
            this.btnDuyetHuy = new System.Windows.Forms.Button();

            this.pnlFilter.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tpHoaDon.SuspendLayout();
            this.tpYeuCauHuy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYeuCauHuy)).BeginInit();
            this.SuspendLayout();

            // Header
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Text = "Tra cứu hóa đơn";

            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.SlateGray;
            this.lblSubTitle.Location = new System.Drawing.Point(22, 42);
            this.lblSubTitle.Text = "FrmHoaDon trong pnlDesktop của FrmChinh";

            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(232, 240, 254);
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(30, 78, 140);
            this.lblRoleBadge.Location = new System.Drawing.Point(770, 18);
            this.lblRoleBadge.Size = new System.Drawing.Size(270, 26);
            this.lblRoleBadge.Text = "Tất cả  •  tab Yêu cầu hủy: Chủ nhà thuốc";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Filter Card
            this.pnlFilter.BackColor = System.Drawing.Color.White;
            this.pnlFilter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilter.Controls.Add(this.lblTuNgay);
            this.pnlFilter.Controls.Add(this.dtpTuNgay);
            this.pnlFilter.Controls.Add(this.lblDenNgay);
            this.pnlFilter.Controls.Add(this.dtpDenNgay);
            this.pnlFilter.Controls.Add(this.lblNhanVien);
            this.pnlFilter.Controls.Add(this.cboNhanVien);
            this.pnlFilter.Controls.Add(this.lblSDT);
            this.pnlFilter.Controls.Add(this.txtSDT);
            this.pnlFilter.Controls.Add(this.lblTrangThai);
            this.pnlFilter.Controls.Add(this.cboTrangThai);
            this.pnlFilter.Controls.Add(this.btnTim);
            this.pnlFilter.Location = new System.Drawing.Point(20, 68);
            this.pnlFilter.Size = new System.Drawing.Size(1020, 66);

            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.ForeColor = System.Drawing.Color.DimGray;
            this.lblTuNgay.Location = new System.Drawing.Point(14, 10);
            this.lblTuNgay.Text = "Từ ngày";

            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(14, 30);
            this.dtpTuNgay.Size = new System.Drawing.Size(124, 23);

            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.ForeColor = System.Drawing.Color.DimGray;
            this.lblDenNgay.Location = new System.Drawing.Point(150, 10);
            this.lblDenNgay.Text = "Đến ngày";

            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(150, 30);
            this.dtpDenNgay.Size = new System.Drawing.Size(124, 23);

            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.ForeColor = System.Drawing.Color.DimGray;
            this.lblNhanVien.Location = new System.Drawing.Point(286, 10);
            this.lblNhanVien.Text = "Nhân viên";

            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.Location = new System.Drawing.Point(286, 30);
            this.cboNhanVien.Size = new System.Drawing.Size(180, 23);

            this.lblSDT.AutoSize = true;
            this.lblSDT.ForeColor = System.Drawing.Color.DimGray;
            this.lblSDT.Location = new System.Drawing.Point(478, 10);
            this.lblSDT.Text = "Khách hàng (SĐT)";

            this.txtSDT.Location = new System.Drawing.Point(478, 30);
            this.txtSDT.Size = new System.Drawing.Size(210, 23);

            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.ForeColor = System.Drawing.Color.DimGray;
            this.lblTrangThai.Location = new System.Drawing.Point(700, 10);
            this.lblTrangThai.Text = "Trạng thái";

            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Location = new System.Drawing.Point(700, 30);
            this.cboTrangThai.Size = new System.Drawing.Size(180, 23);

            this.btnTim.BackColor = System.Drawing.Color.FromArgb(26, 79, 139);
            this.btnTim.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTim.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnTim.ForeColor = System.Drawing.Color.White;
            this.btnTim.Location = new System.Drawing.Point(896, 26);
            this.btnTim.Size = new System.Drawing.Size(106, 29);
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);

            // TabControl
            this.tabMain.Controls.Add(this.tpHoaDon);
            this.tabMain.Controls.Add(this.tpYeuCauHuy);
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.tabMain.Location = new System.Drawing.Point(20, 146);
            this.tabMain.Size = new System.Drawing.Size(1020, 466);

            // Tab 1: Hóa đơn
            this.tpHoaDon.BackColor = System.Drawing.Color.White;
            this.tpHoaDon.Controls.Add(this.dgvHoaDon);
            this.tpHoaDon.Controls.Add(this.lblChiTietTitle);
            this.tpHoaDon.Controls.Add(this.dgvChiTiet);
            this.tpHoaDon.Controls.Add(this.btnInLai);
            this.tpHoaDon.Controls.Add(this.btnGuiYeuCauHuy);
            this.tpHoaDon.Padding = new System.Windows.Forms.Padding(10);
            this.tpHoaDon.Text = "Hóa đơn";

            this.dgvHoaDon.AllowUserToAddRows = false;
            this.dgvHoaDon.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHoaDon.BackgroundColor = System.Drawing.Color.White;
            this.dgvHoaDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvHoaDon.ColumnHeadersHeight = 34;
            this.dgvHoaDon.EnableHeadersVisualStyles = false;
            this.dgvHoaDon.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvHoaDon.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvHoaDon.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvHoaDon.Location = new System.Drawing.Point(12, 12);
            this.dgvHoaDon.ReadOnly = true;
            this.dgvHoaDon.RowHeadersVisible = false;
            this.dgvHoaDon.RowTemplate.Height = 30;
            this.dgvHoaDon.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHoaDon.Size = new System.Drawing.Size(988, 190);
            this.dgvHoaDon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoaDon_CellClick);

            this.lblChiTietTitle.AutoSize = true;
            this.lblChiTietTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblChiTietTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblChiTietTitle.Location = new System.Drawing.Point(12, 214);
            this.lblChiTietTitle.Text = "Chi tiết hóa đơn (chưa chọn)";

            this.dgvChiTiet.AllowUserToAddRows = false;
            this.dgvChiTiet.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvChiTiet.BackgroundColor = System.Drawing.Color.White;
            this.dgvChiTiet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvChiTiet.ColumnHeadersHeight = 32;
            this.dgvChiTiet.EnableHeadersVisualStyles = false;
            this.dgvChiTiet.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvChiTiet.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvChiTiet.Location = new System.Drawing.Point(12, 240);
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.RowHeadersVisible = false;
            this.dgvChiTiet.RowTemplate.Height = 28;
            this.dgvChiTiet.Size = new System.Drawing.Size(988, 140);

            this.btnInLai.BackColor = System.Drawing.Color.White;
            this.btnInLai.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInLai.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnInLai.Location = new System.Drawing.Point(12, 392);
            this.btnInLai.Size = new System.Drawing.Size(134, 34);
            this.btnInLai.Text = "In lại hóa đơn";

            this.btnGuiYeuCauHuy.BackColor = System.Drawing.Color.White;
            this.btnGuiYeuCauHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuiYeuCauHuy.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnGuiYeuCauHuy.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnGuiYeuCauHuy.Location = new System.Drawing.Point(158, 392);
            this.btnGuiYeuCauHuy.Size = new System.Drawing.Size(150, 34);
            this.btnGuiYeuCauHuy.Text = "Gửi yêu cầu hủy";
            this.btnGuiYeuCauHuy.Click += new System.EventHandler(this.btnGuiYeuCauHuy_Click);

            // Tab 2: Yêu cầu hủy (Chủ nhà thuốc)
            this.tpYeuCauHuy.BackColor = System.Drawing.Color.White;
            this.tpYeuCauHuy.Controls.Add(this.dgvYeuCauHuy);
            this.tpYeuCauHuy.Controls.Add(this.btnDuyetHuy);
            this.tpYeuCauHuy.Padding = new System.Windows.Forms.Padding(10);
            this.tpYeuCauHuy.Text = "Yêu cầu hủy (0 chờ duyệt)";

            this.dgvYeuCauHuy.AllowUserToAddRows = false;
            this.dgvYeuCauHuy.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvYeuCauHuy.BackgroundColor = System.Drawing.Color.White;
            this.dgvYeuCauHuy.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvYeuCauHuy.ColumnHeadersHeight = 34;
            this.dgvYeuCauHuy.EnableHeadersVisualStyles = false;
            this.dgvYeuCauHuy.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvYeuCauHuy.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvYeuCauHuy.Location = new System.Drawing.Point(12, 12);
            this.dgvYeuCauHuy.ReadOnly = true;
            this.dgvYeuCauHuy.RowHeadersVisible = false;
            this.dgvYeuCauHuy.RowTemplate.Height = 32;
            this.dgvYeuCauHuy.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvYeuCauHuy.Size = new System.Drawing.Size(988, 368);
            this.dgvYeuCauHuy.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvYeuCauHuy_CellClick);

            this.btnDuyetHuy.BackColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnDuyetHuy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDuyetHuy.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnDuyetHuy.ForeColor = System.Drawing.Color.White;
            this.btnDuyetHuy.Location = new System.Drawing.Point(12, 392);
            this.btnDuyetHuy.Size = new System.Drawing.Size(170, 34);
            this.btnDuyetHuy.Text = "Duyệt hủy hóa đơn";
            this.btnDuyetHuy.UseVisualStyleBackColor = false;
            this.btnDuyetHuy.Click += new System.EventHandler(this.btnDuyetHuy_Click);

            // FrmHoaDon
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            this.ClientSize = new System.Drawing.Size(1060, 628);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblSubTitle);
            this.Controls.Add(this.lblRoleBadge);
            this.Controls.Add(this.pnlFilter);
            this.Controls.Add(this.tabMain);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmHoaDon";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Tra cứu hóa đơn - V-Pharma";
            this.Load += new System.EventHandler(this.FrmHoaDon_Load);

            this.pnlFilter.ResumeLayout(false);
            this.pnlFilter.PerformLayout();
            this.tabMain.ResumeLayout(false);
            this.tpHoaDon.ResumeLayout(false);
            this.tpHoaDon.PerformLayout();
            this.tpYeuCauHuy.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYeuCauHuy)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.Panel pnlFilter;
        private System.Windows.Forms.Label lblTuNgay;
        private System.Windows.Forms.DateTimePicker dtpTuNgay;
        private System.Windows.Forms.Label lblDenNgay;
        private System.Windows.Forms.DateTimePicker dtpDenNgay;
        private System.Windows.Forms.Label lblNhanVien;
        private System.Windows.Forms.ComboBox cboNhanVien;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblTrangThai;
        private System.Windows.Forms.ComboBox cboTrangThai;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tpHoaDon;
        private System.Windows.Forms.DataGridView dgvHoaDon;
        private System.Windows.Forms.Label lblChiTietTitle;
        private System.Windows.Forms.DataGridView dgvChiTiet;
        private System.Windows.Forms.Button btnInLai;
        private System.Windows.Forms.Button btnGuiYeuCauHuy;
        private System.Windows.Forms.TabPage tpYeuCauHuy;
        private System.Windows.Forms.DataGridView dgvYeuCauHuy;
        private System.Windows.Forms.Button btnDuyetHuy;
    }
}