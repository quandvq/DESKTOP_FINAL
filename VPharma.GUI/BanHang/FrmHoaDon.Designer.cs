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
            this.lblTitle = new VPharma.GUI.VTitle();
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
            this.btnTim = new VPharma.GUI.VButton();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tpHoaDon = new System.Windows.Forms.TabPage();
            this.dgvHoaDon = new VPharma.GUI.VGrid();
            this.lblChiTietTitle = new VPharma.GUI.VTitle();
            this.dgvChiTiet = new VPharma.GUI.VGrid();
            this.btnInLai = new VPharma.GUI.VButton();
            this.btnGuiYeuCauHuy = new VPharma.GUI.VButton();
            this.tpYeuCauHuy = new System.Windows.Forms.TabPage();
            this.dgvYeuCauHuy = new VPharma.GUI.VGrid();
            this.btnDuyetHuy = new VPharma.GUI.VButton();
            this.pnlFilter.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tpHoaDon.SuspendLayout();
            this.tpYeuCauHuy.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHoaDon)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvChiTiet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvYeuCauHuy)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Location = new System.Drawing.Point(20, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Tra cứu hóa đơn";
            //
            // lblSubTitle
            //
            this.lblSubTitle.AutoSize = true;
            this.lblSubTitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubTitle.Location = new System.Drawing.Point(22, 42);
            this.lblSubTitle.Name = "lblSubTitle";
            this.lblSubTitle.Text = "FrmHoaDon trong pnlDesktop của FrmChinh";
            //
            // lblRoleBadge
            //
            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(86)))), ((int)(((byte)(163)))));
            this.lblRoleBadge.Location = new System.Drawing.Point(770, 18);
            this.lblRoleBadge.Name = "lblRoleBadge";
            this.lblRoleBadge.Size = new System.Drawing.Size(270, 26);
            this.lblRoleBadge.Text = "Tất cả  •  tab Yêu cầu hủy: Chủ nhà thuốc";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlFilter
            //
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
            this.pnlFilter.Name = "pnlFilter";
            this.pnlFilter.Size = new System.Drawing.Size(1020, 66);
            //
            // lblTuNgay
            //
            this.lblTuNgay.AutoSize = true;
            this.lblTuNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTuNgay.Location = new System.Drawing.Point(14, 10);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Text = "Từ ngày";
            //
            // dtpTuNgay
            //
            this.dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTuNgay.Location = new System.Drawing.Point(14, 30);
            this.dtpTuNgay.Name = "dtpTuNgay";
            this.dtpTuNgay.Size = new System.Drawing.Size(124, 23);
            //
            // lblDenNgay
            //
            this.lblDenNgay.AutoSize = true;
            this.lblDenNgay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblDenNgay.Location = new System.Drawing.Point(150, 10);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Text = "Đến ngày";
            //
            // dtpDenNgay
            //
            this.dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDenNgay.Location = new System.Drawing.Point(150, 30);
            this.dtpDenNgay.Name = "dtpDenNgay";
            this.dtpDenNgay.Size = new System.Drawing.Size(124, 23);
            //
            // lblNhanVien
            //
            this.lblNhanVien.AutoSize = true;
            this.lblNhanVien.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhanVien.Location = new System.Drawing.Point(286, 10);
            this.lblNhanVien.Name = "lblNhanVien";
            this.lblNhanVien.Text = "Nhân viên";
            //
            // cboNhanVien
            //
            this.cboNhanVien.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboNhanVien.Location = new System.Drawing.Point(286, 30);
            this.cboNhanVien.Name = "cboNhanVien";
            this.cboNhanVien.Size = new System.Drawing.Size(180, 23);
            //
            // lblSDT
            //
            this.lblSDT.AutoSize = true;
            this.lblSDT.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSDT.Location = new System.Drawing.Point(478, 10);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Text = "Khách hàng (SĐT)";
            //
            // txtSDT
            //
            this.txtSDT.Location = new System.Drawing.Point(478, 30);
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(210, 23);
            //
            // lblTrangThai
            //
            this.lblTrangThai.AutoSize = true;
            this.lblTrangThai.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblTrangThai.Location = new System.Drawing.Point(700, 10);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Text = "Trạng thái";
            //
            // cboTrangThai
            //
            this.cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTrangThai.Location = new System.Drawing.Point(700, 30);
            this.cboTrangThai.Name = "cboTrangThai";
            this.cboTrangThai.Size = new System.Drawing.Size(180, 23);
            //
            // btnTim
            //
            this.btnTim.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnTim.Location = new System.Drawing.Point(896, 26);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(106, 29);
            this.btnTim.Text = "Tìm";
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            //
            // tabMain
            //
            this.tabMain.Controls.Add(this.tpHoaDon);
            this.tabMain.Controls.Add(this.tpYeuCauHuy);
            this.tabMain.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tabMain.Location = new System.Drawing.Point(20, 146);
            this.tabMain.Name = "tabMain";
            this.tabMain.Size = new System.Drawing.Size(1020, 466);
            //
            // tpHoaDon
            //
            this.tpHoaDon.BackColor = System.Drawing.Color.White;
            this.tpHoaDon.Controls.Add(this.dgvHoaDon);
            this.tpHoaDon.Controls.Add(this.lblChiTietTitle);
            this.tpHoaDon.Controls.Add(this.dgvChiTiet);
            this.tpHoaDon.Controls.Add(this.btnInLai);
            this.tpHoaDon.Controls.Add(this.btnGuiYeuCauHuy);
            this.tpHoaDon.Name = "tpHoaDon";
            this.tpHoaDon.Padding = new System.Windows.Forms.Padding(10);
            this.tpHoaDon.Text = "Hóa đơn";
            //
            // dgvHoaDon
            //
            this.dgvHoaDon.Location = new System.Drawing.Point(12, 12);
            this.dgvHoaDon.Name = "dgvHoaDon";
            this.dgvHoaDon.ReadOnly = true;
            this.dgvHoaDon.Size = new System.Drawing.Size(988, 190);
            this.dgvHoaDon.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvHoaDon_CellClick);
            //
            // lblChiTietTitle
            //
            this.lblChiTietTitle.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblChiTietTitle.Location = new System.Drawing.Point(12, 214);
            this.lblChiTietTitle.Name = "lblChiTietTitle";
            this.lblChiTietTitle.Text = "Chi tiết hóa đơn (chưa chọn)";
            //
            // dgvChiTiet
            //
            this.dgvChiTiet.Location = new System.Drawing.Point(12, 240);
            this.dgvChiTiet.Name = "dgvChiTiet";
            this.dgvChiTiet.ReadOnly = true;
            this.dgvChiTiet.Size = new System.Drawing.Size(988, 140);
            //
            // btnInLai
            //
            this.btnInLai.Location = new System.Drawing.Point(12, 392);
            this.btnInLai.Name = "btnInLai";
            this.btnInLai.Size = new System.Drawing.Size(134, 34);
            this.btnInLai.Text = "In lại hóa đơn";
            //
            // btnGuiYeuCauHuy
            //
            this.btnGuiYeuCauHuy.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnGuiYeuCauHuy.Location = new System.Drawing.Point(158, 392);
            this.btnGuiYeuCauHuy.Name = "btnGuiYeuCauHuy";
            this.btnGuiYeuCauHuy.Size = new System.Drawing.Size(150, 34);
            this.btnGuiYeuCauHuy.Text = "Gửi yêu cầu hủy";
            this.btnGuiYeuCauHuy.Click += new System.EventHandler(this.btnGuiYeuCauHuy_Click);
            //
            // tpYeuCauHuy
            //
            this.tpYeuCauHuy.BackColor = System.Drawing.Color.White;
            this.tpYeuCauHuy.Controls.Add(this.dgvYeuCauHuy);
            this.tpYeuCauHuy.Controls.Add(this.btnDuyetHuy);
            this.tpYeuCauHuy.Name = "tpYeuCauHuy";
            this.tpYeuCauHuy.Padding = new System.Windows.Forms.Padding(10);
            this.tpYeuCauHuy.Text = "Yêu cầu hủy (0 chờ duyệt)";
            //
            // dgvYeuCauHuy
            //
            this.dgvYeuCauHuy.Location = new System.Drawing.Point(12, 12);
            this.dgvYeuCauHuy.Name = "dgvYeuCauHuy";
            this.dgvYeuCauHuy.ReadOnly = true;
            this.dgvYeuCauHuy.Size = new System.Drawing.Size(988, 368);
            this.dgvYeuCauHuy.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvYeuCauHuy_CellClick);
            //
            // btnDuyetHuy
            //
            this.btnDuyetHuy.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnDuyetHuy.Location = new System.Drawing.Point(12, 392);
            this.btnDuyetHuy.Name = "btnDuyetHuy";
            this.btnDuyetHuy.Size = new System.Drawing.Size(170, 34);
            this.btnDuyetHuy.Text = "Duyệt hủy hóa đơn";
            this.btnDuyetHuy.Click += new System.EventHandler(this.btnDuyetHuy_Click);
            //
            // FrmHoaDon
            //
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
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

        private VPharma.GUI.VTitle lblTitle;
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
        private VPharma.GUI.VButton btnTim;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tpHoaDon;
        private VPharma.GUI.VGrid dgvHoaDon;
        private VPharma.GUI.VTitle lblChiTietTitle;
        private VPharma.GUI.VGrid dgvChiTiet;
        private VPharma.GUI.VButton btnInLai;
        private VPharma.GUI.VButton btnGuiYeuCauHuy;
        private System.Windows.Forms.TabPage tpYeuCauHuy;
        private VPharma.GUI.VGrid dgvYeuCauHuy;
        private VPharma.GUI.VButton btnDuyetHuy;
    }
}
