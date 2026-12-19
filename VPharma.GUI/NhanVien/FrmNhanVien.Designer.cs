namespace VPharma.GUI.NhanVien
{
    partial class FrmNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this._tabControl = new System.Windows.Forms.TabControl();
            this.tabDanhSach = new System.Windows.Forms.TabPage();
            this._dgvNhanVien = new VPharma.GUI.VGrid();
            this.pnlInput = new System.Windows.Forms.Panel();
            this.lblHoTen = new VPharma.GUI.VTitle();
            this._txtHoTen = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new VPharma.GUI.VTitle();
            this._dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new VPharma.GUI.VTitle();
            this._cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblSDT = new VPharma.GUI.VTitle();
            this._txtSDT = new System.Windows.Forms.TextBox();
            this.lblEmail = new VPharma.GUI.VTitle();
            this._txtEmail = new System.Windows.Forms.TextBox();
            this.lblNgayVaoLam = new VPharma.GUI.VTitle();
            this._dtpNgayVaoLam = new System.Windows.Forms.DateTimePicker();
            this.lblDiaChi = new VPharma.GUI.VTitle();
            this._txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblTenDN = new VPharma.GUI.VTitle();
            this._txtTenDN = new System.Windows.Forms.TextBox();
            this.lblMatKhau = new VPharma.GUI.VTitle();
            this._txtMatKhau = new System.Windows.Forms.TextBox();
            this.lblVaiTro = new VPharma.GUI.VTitle();
            this._cboVaiTro = new System.Windows.Forms.ComboBox();
            this.lblTrangThai = new VPharma.GUI.VTitle();
            this._cboTrangThai = new System.Windows.Forms.ComboBox();
            this._btnLamMoi = new VPharma.GUI.VButton();
            this._btnThem = new VPharma.GUI.VButton();
            this._btnSua = new VPharma.GUI.VButton();
            this._btnKhoaMo = new VPharma.GUI.VButton();
            this.pnlTop = new System.Windows.Forms.Panel();
            this._txtTuKhoa = new System.Windows.Forms.TextBox();
            this._cboLocVaiTro = new System.Windows.Forms.ComboBox();
            this._cboLocTrangThai = new System.Windows.Forms.ComboBox();
            this._btnTim = new VPharma.GUI.VButton();
            this.tabDoanhSo = new System.Windows.Forms.TabPage();
            this._dgvDoanhSo = new VPharma.GUI.VGrid();
            this.pnlTopDS = new System.Windows.Forms.Panel();
            this.lblTuNgay = new VPharma.GUI.VTitle();
            this._dtpTuNgay = new System.Windows.Forms.DateTimePicker();
            this.lblDenNgay = new VPharma.GUI.VTitle();
            this._dtpDenNgay = new System.Windows.Forms.DateTimePicker();
            this._btnXemDoanhSo = new VPharma.GUI.VButton();
            this._tabControl.SuspendLayout();
            this.tabDanhSach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._dgvNhanVien)).BeginInit();
            this.pnlInput.SuspendLayout();
            this.pnlTop.SuspendLayout();
            this.tabDoanhSo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._dgvDoanhSo)).BeginInit();
            this.pnlTopDS.SuspendLayout();
            this.SuspendLayout();
            //
            // _tabControl
            //
            this._tabControl.Controls.Add(this.tabDanhSach);
            this._tabControl.Controls.Add(this.tabDoanhSo);
            this._tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this._tabControl.Location = new System.Drawing.Point(0, 0);
            this._tabControl.Name = "_tabControl";
            this._tabControl.SelectedIndex = 0;
            this._tabControl.Size = new System.Drawing.Size(1100, 680);
            this._tabControl.TabIndex = 0;
            //
            // tabDanhSach
            //
            this.tabDanhSach.Controls.Add(this._dgvNhanVien);
            this.tabDanhSach.Controls.Add(this.pnlInput);
            this.tabDanhSach.Controls.Add(this.pnlTop);
            this.tabDanhSach.Location = new System.Drawing.Point(4, 29);
            this.tabDanhSach.Name = "tabDanhSach";
            this.tabDanhSach.Size = new System.Drawing.Size(1092, 647);
            this.tabDanhSach.TabIndex = 0;
            this.tabDanhSach.Text = "Danh sách nhân viên";
            //
            // _dgvNhanVien
            //
            this._dgvNhanVien.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dgvNhanVien.Location = new System.Drawing.Point(0, 205);
            this._dgvNhanVien.Name = "_dgvNhanVien";
            this._dgvNhanVien.ReadOnly = true;
            this._dgvNhanVien.Size = new System.Drawing.Size(1092, 442);
            this._dgvNhanVien.TabIndex = 2;
            this._dgvNhanVien.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvNhanVien_CellClick);
            //
            // pnlInput
            //
            this.pnlInput.Controls.Add(this.lblHoTen);
            this.pnlInput.Controls.Add(this._txtHoTen);
            this.pnlInput.Controls.Add(this.lblNgaySinh);
            this.pnlInput.Controls.Add(this._dtpNgaySinh);
            this.pnlInput.Controls.Add(this.lblGioiTinh);
            this.pnlInput.Controls.Add(this._cboGioiTinh);
            this.pnlInput.Controls.Add(this.lblSDT);
            this.pnlInput.Controls.Add(this._txtSDT);
            this.pnlInput.Controls.Add(this.lblEmail);
            this.pnlInput.Controls.Add(this._txtEmail);
            this.pnlInput.Controls.Add(this.lblNgayVaoLam);
            this.pnlInput.Controls.Add(this._dtpNgayVaoLam);
            this.pnlInput.Controls.Add(this.lblDiaChi);
            this.pnlInput.Controls.Add(this._txtDiaChi);
            this.pnlInput.Controls.Add(this.lblTenDN);
            this.pnlInput.Controls.Add(this._txtTenDN);
            this.pnlInput.Controls.Add(this.lblMatKhau);
            this.pnlInput.Controls.Add(this._txtMatKhau);
            this.pnlInput.Controls.Add(this.lblVaiTro);
            this.pnlInput.Controls.Add(this._cboVaiTro);
            this.pnlInput.Controls.Add(this.lblTrangThai);
            this.pnlInput.Controls.Add(this._cboTrangThai);
            this.pnlInput.Controls.Add(this._btnLamMoi);
            this.pnlInput.Controls.Add(this._btnThem);
            this.pnlInput.Controls.Add(this._btnSua);
            this.pnlInput.Controls.Add(this._btnKhoaMo);
            this.pnlInput.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlInput.Location = new System.Drawing.Point(0, 50);
            this.pnlInput.Name = "pnlInput";
            this.pnlInput.Padding = new System.Windows.Forms.Padding(8);
            this.pnlInput.Size = new System.Drawing.Size(1092, 155);
            this.pnlInput.TabIndex = 1;
            //
            // lblHoTen
            //
            this.lblHoTen.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblHoTen.Location = new System.Drawing.Point(10, 14);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Text = "Họ tên:";
            //
            // _txtHoTen
            //
            this._txtHoTen.Location = new System.Drawing.Point(90, 10);
            this._txtHoTen.Name = "_txtHoTen";
            this._txtHoTen.Size = new System.Drawing.Size(180, 27);
            this._txtHoTen.TabIndex = 0;
            //
            // lblNgaySinh
            //
            this.lblNgaySinh.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNgaySinh.Location = new System.Drawing.Point(285, 14);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Text = "Ngày sinh:";
            //
            // _dtpNgaySinh
            //
            this._dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpNgaySinh.Location = new System.Drawing.Point(365, 10);
            this._dtpNgaySinh.Name = "_dtpNgaySinh";
            this._dtpNgaySinh.Size = new System.Drawing.Size(130, 27);
            this._dtpNgaySinh.TabIndex = 1;
            //
            // lblGioiTinh
            //
            this.lblGioiTinh.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblGioiTinh.Location = new System.Drawing.Point(510, 14);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Text = "Giới tính:";
            //
            // _cboGioiTinh
            //
            this._cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboGioiTinh.Items.AddRange(new object[] {
            "Nam",
            "Nữ"});
            this._cboGioiTinh.Location = new System.Drawing.Point(580, 10);
            this._cboGioiTinh.Name = "_cboGioiTinh";
            this._cboGioiTinh.Size = new System.Drawing.Size(90, 28);
            this._cboGioiTinh.TabIndex = 2;
            //
            // lblSDT
            //
            this.lblSDT.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblSDT.Location = new System.Drawing.Point(10, 49);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Text = "SĐT:";
            //
            // _txtSDT
            //
            this._txtSDT.Location = new System.Drawing.Point(90, 45);
            this._txtSDT.Name = "_txtSDT";
            this._txtSDT.Size = new System.Drawing.Size(180, 27);
            this._txtSDT.TabIndex = 3;
            //
            // lblEmail
            //
            this.lblEmail.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblEmail.Location = new System.Drawing.Point(285, 49);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Text = "Email:";
            //
            // _txtEmail
            //
            this._txtEmail.Location = new System.Drawing.Point(365, 45);
            this._txtEmail.Name = "_txtEmail";
            this._txtEmail.Size = new System.Drawing.Size(180, 27);
            this._txtEmail.TabIndex = 4;
            //
            // lblNgayVaoLam
            //
            this.lblNgayVaoLam.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblNgayVaoLam.Location = new System.Drawing.Point(560, 49);
            this.lblNgayVaoLam.Name = "lblNgayVaoLam";
            this.lblNgayVaoLam.Text = "Vào làm:";
            //
            // _dtpNgayVaoLam
            //
            this._dtpNgayVaoLam.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpNgayVaoLam.Location = new System.Drawing.Point(625, 45);
            this._dtpNgayVaoLam.Name = "_dtpNgayVaoLam";
            this._dtpNgayVaoLam.Size = new System.Drawing.Size(130, 27);
            this._dtpNgayVaoLam.TabIndex = 5;
            //
            // lblDiaChi
            //
            this.lblDiaChi.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblDiaChi.Location = new System.Drawing.Point(10, 84);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Text = "Địa chỉ:";
            //
            // _txtDiaChi
            //
            this._txtDiaChi.Location = new System.Drawing.Point(90, 80);
            this._txtDiaChi.Name = "_txtDiaChi";
            this._txtDiaChi.Size = new System.Drawing.Size(180, 27);
            this._txtDiaChi.TabIndex = 6;
            //
            // lblTenDN
            //
            this.lblTenDN.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTenDN.Location = new System.Drawing.Point(285, 84);
            this.lblTenDN.Name = "lblTenDN";
            this.lblTenDN.Text = "Tên ĐN:";
            //
            // _txtTenDN
            //
            this._txtTenDN.Location = new System.Drawing.Point(365, 80);
            this._txtTenDN.Name = "_txtTenDN";
            this._txtTenDN.Size = new System.Drawing.Size(130, 27);
            this._txtTenDN.TabIndex = 7;
            //
            // lblMatKhau
            //
            this.lblMatKhau.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblMatKhau.Location = new System.Drawing.Point(510, 84);
            this.lblMatKhau.Name = "lblMatKhau";
            this.lblMatKhau.Text = "Mật khẩu:";
            //
            // _txtMatKhau
            //
            this._txtMatKhau.Location = new System.Drawing.Point(580, 80);
            this._txtMatKhau.Name = "_txtMatKhau";
            this._txtMatKhau.Size = new System.Drawing.Size(130, 27);
            this._txtMatKhau.TabIndex = 8;
            this._txtMatKhau.UseSystemPasswordChar = true;
            //
            // lblVaiTro
            //
            this.lblVaiTro.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblVaiTro.Location = new System.Drawing.Point(10, 119);
            this.lblVaiTro.Name = "lblVaiTro";
            this.lblVaiTro.Text = "Vai trò:";
            //
            // _cboVaiTro
            //
            this._cboVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboVaiTro.Location = new System.Drawing.Point(90, 115);
            this._cboVaiTro.Name = "_cboVaiTro";
            this._cboVaiTro.Size = new System.Drawing.Size(180, 28);
            this._cboVaiTro.TabIndex = 9;
            //
            // lblTrangThai
            //
            this.lblTrangThai.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTrangThai.Location = new System.Drawing.Point(285, 119);
            this.lblTrangThai.Name = "lblTrangThai";
            this.lblTrangThai.Text = "Trạng thái:";
            //
            // _cboTrangThai
            //
            this._cboTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboTrangThai.Items.AddRange(new object[] {
            "Hoạt động",
            "Khóa",
            "Nghỉ việc"});
            this._cboTrangThai.Location = new System.Drawing.Point(365, 115);
            this._cboTrangThai.Name = "_cboTrangThai";
            this._cboTrangThai.Size = new System.Drawing.Size(130, 28);
            this._cboTrangThai.TabIndex = 10;
            //
            // _btnLamMoi
            //
            this._btnLamMoi.Location = new System.Drawing.Point(515, 113);
            this._btnLamMoi.Name = "_btnLamMoi";
            this._btnLamMoi.Size = new System.Drawing.Size(85, 28);
            this._btnLamMoi.TabIndex = 11;
            this._btnLamMoi.Text = "Làm mới";
            this._btnLamMoi.Click += new System.EventHandler(this.BtnLamMoi_Click);
            //
            // _btnThem
            //
            this._btnThem.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this._btnThem.Location = new System.Drawing.Point(610, 113);
            this._btnThem.Name = "_btnThem";
            this._btnThem.Size = new System.Drawing.Size(95, 28);
            this._btnThem.TabIndex = 12;
            this._btnThem.Text = "Thêm mới";
            this._btnThem.Click += new System.EventHandler(this.BtnThem_Click);
            //
            // _btnSua
            //
            this._btnSua.Location = new System.Drawing.Point(715, 113);
            this._btnSua.Name = "_btnSua";
            this._btnSua.Size = new System.Drawing.Size(95, 28);
            this._btnSua.TabIndex = 13;
            this._btnSua.Text = "Cập nhật";
            this._btnSua.Click += new System.EventHandler(this.BtnSua_Click);
            //
            // _btnKhoaMo
            //
            this._btnKhoaMo.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this._btnKhoaMo.Location = new System.Drawing.Point(820, 113);
            this._btnKhoaMo.Name = "_btnKhoaMo";
            this._btnKhoaMo.Size = new System.Drawing.Size(120, 28);
            this._btnKhoaMo.TabIndex = 14;
            this._btnKhoaMo.Text = "Khóa / Mở khóa";
            this._btnKhoaMo.Click += new System.EventHandler(this.BtnKhoaMo_Click);
            //
            // pnlTop
            //
            this.pnlTop.Controls.Add(this._txtTuKhoa);
            this.pnlTop.Controls.Add(this._cboLocVaiTro);
            this.pnlTop.Controls.Add(this._cboLocTrangThai);
            this.pnlTop.Controls.Add(this._btnTim);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Padding = new System.Windows.Forms.Padding(8);
            this.pnlTop.Size = new System.Drawing.Size(1092, 50);
            this.pnlTop.TabIndex = 0;
            //
            // _txtTuKhoa
            //
            this._txtTuKhoa.Location = new System.Drawing.Point(10, 12);
            this._txtTuKhoa.Name = "_txtTuKhoa";
            this._txtTuKhoa.Size = new System.Drawing.Size(200, 27);
            this._txtTuKhoa.TabIndex = 0;
            //
            // _cboLocVaiTro
            //
            this._cboLocVaiTro.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboLocVaiTro.Location = new System.Drawing.Point(220, 12);
            this._cboLocVaiTro.Name = "_cboLocVaiTro";
            this._cboLocVaiTro.Size = new System.Drawing.Size(160, 28);
            this._cboLocVaiTro.TabIndex = 1;
            //
            // _cboLocTrangThai
            //
            this._cboLocTrangThai.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cboLocTrangThai.Items.AddRange(new object[] {
            "Tất cả",
            "Hoạt động",
            "Khóa",
            "Nghỉ việc"});
            this._cboLocTrangThai.Location = new System.Drawing.Point(390, 12);
            this._cboLocTrangThai.Name = "_cboLocTrangThai";
            this._cboLocTrangThai.Size = new System.Drawing.Size(130, 28);
            this._cboLocTrangThai.TabIndex = 2;
            //
            // _btnTim
            //
            this._btnTim.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this._btnTim.Location = new System.Drawing.Point(535, 10);
            this._btnTim.Name = "_btnTim";
            this._btnTim.Size = new System.Drawing.Size(95, 28);
            this._btnTim.TabIndex = 3;
            this._btnTim.Text = "Tìm kiếm";
            this._btnTim.Click += new System.EventHandler(this.BtnTim_Click);
            //
            // tabDoanhSo
            //
            this.tabDoanhSo.Controls.Add(this._dgvDoanhSo);
            this.tabDoanhSo.Controls.Add(this.pnlTopDS);
            this.tabDoanhSo.Location = new System.Drawing.Point(4, 29);
            this.tabDoanhSo.Name = "tabDoanhSo";
            this.tabDoanhSo.Size = new System.Drawing.Size(1092, 647);
            this.tabDoanhSo.TabIndex = 1;
            this.tabDoanhSo.Text = "Doanh số nhân viên";
            //
            // _dgvDoanhSo
            //
            this._dgvDoanhSo.Dock = System.Windows.Forms.DockStyle.Fill;
            this._dgvDoanhSo.Location = new System.Drawing.Point(0, 50);
            this._dgvDoanhSo.Name = "_dgvDoanhSo";
            this._dgvDoanhSo.ReadOnly = true;
            this._dgvDoanhSo.Size = new System.Drawing.Size(1092, 597);
            this._dgvDoanhSo.TabIndex = 1;
            //
            // pnlTopDS
            //
            this.pnlTopDS.Controls.Add(this.lblTuNgay);
            this.pnlTopDS.Controls.Add(this._dtpTuNgay);
            this.pnlTopDS.Controls.Add(this.lblDenNgay);
            this.pnlTopDS.Controls.Add(this._dtpDenNgay);
            this.pnlTopDS.Controls.Add(this._btnXemDoanhSo);
            this.pnlTopDS.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTopDS.Location = new System.Drawing.Point(0, 0);
            this.pnlTopDS.Name = "pnlTopDS";
            this.pnlTopDS.Padding = new System.Windows.Forms.Padding(8);
            this.pnlTopDS.Size = new System.Drawing.Size(1092, 50);
            this.pnlTopDS.TabIndex = 0;
            //
            // lblTuNgay
            //
            this.lblTuNgay.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblTuNgay.Location = new System.Drawing.Point(10, 16);
            this.lblTuNgay.Name = "lblTuNgay";
            this.lblTuNgay.Text = "Từ ngày:";
            //
            // _dtpTuNgay
            //
            this._dtpTuNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpTuNgay.Location = new System.Drawing.Point(75, 12);
            this._dtpTuNgay.Name = "_dtpTuNgay";
            this._dtpTuNgay.Size = new System.Drawing.Size(130, 27);
            this._dtpTuNgay.TabIndex = 0;
            //
            // lblDenNgay
            //
            this.lblDenNgay.Level = VPharma.GUI.VTitleLevel.Caption;
            this.lblDenNgay.Location = new System.Drawing.Point(225, 16);
            this.lblDenNgay.Name = "lblDenNgay";
            this.lblDenNgay.Text = "Đến ngày:";
            //
            // _dtpDenNgay
            //
            this._dtpDenNgay.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this._dtpDenNgay.Location = new System.Drawing.Point(295, 12);
            this._dtpDenNgay.Name = "_dtpDenNgay";
            this._dtpDenNgay.Size = new System.Drawing.Size(130, 27);
            this._dtpDenNgay.TabIndex = 1;
            //
            // _btnXemDoanhSo
            //
            this._btnXemDoanhSo.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this._btnXemDoanhSo.Location = new System.Drawing.Point(445, 10);
            this._btnXemDoanhSo.Name = "_btnXemDoanhSo";
            this._btnXemDoanhSo.Size = new System.Drawing.Size(115, 28);
            this._btnXemDoanhSo.TabIndex = 2;
            this._btnXemDoanhSo.Text = "Xem doanh số";
            this._btnXemDoanhSo.Click += new System.EventHandler(this.BtnXemDoanhSo_Click);
            //
            // FrmNhanVien
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1100, 680);
            this.Controls.Add(this._tabControl);
            this.Name = "FrmNhanVien";
            this.Text = "Quản lý Nhân viên";
            this._tabControl.ResumeLayout(false);
            this.tabDanhSach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._dgvNhanVien)).EndInit();
            this.pnlInput.ResumeLayout(false);
            this.pnlInput.PerformLayout();
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.tabDoanhSo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._dgvDoanhSo)).EndInit();
            this.pnlTopDS.ResumeLayout(false);
            this.pnlTopDS.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl _tabControl;
        private System.Windows.Forms.TabPage tabDanhSach;
        private System.Windows.Forms.TabPage tabDoanhSo;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Panel pnlInput;
        private System.Windows.Forms.Panel pnlTopDS;
        private System.Windows.Forms.TextBox _txtTuKhoa;
        private System.Windows.Forms.TextBox _txtHoTen;
        private System.Windows.Forms.TextBox _txtSDT;
        private System.Windows.Forms.TextBox _txtEmail;
        private System.Windows.Forms.TextBox _txtDiaChi;
        private System.Windows.Forms.TextBox _txtTenDN;
        private System.Windows.Forms.TextBox _txtMatKhau;
        private System.Windows.Forms.ComboBox _cboLocVaiTro;
        private System.Windows.Forms.ComboBox _cboLocTrangThai;
        private System.Windows.Forms.ComboBox _cboGioiTinh;
        private System.Windows.Forms.ComboBox _cboVaiTro;
        private System.Windows.Forms.ComboBox _cboTrangThai;
        private System.Windows.Forms.DateTimePicker _dtpNgaySinh;
        private System.Windows.Forms.DateTimePicker _dtpNgayVaoLam;
        private System.Windows.Forms.DateTimePicker _dtpTuNgay;
        private System.Windows.Forms.DateTimePicker _dtpDenNgay;
        private VPharma.GUI.VGrid _dgvNhanVien;
        private VPharma.GUI.VGrid _dgvDoanhSo;
        private VPharma.GUI.VButton _btnTim;
        private VPharma.GUI.VButton _btnLamMoi;
        private VPharma.GUI.VButton _btnThem;
        private VPharma.GUI.VButton _btnSua;
        private VPharma.GUI.VButton _btnKhoaMo;
        private VPharma.GUI.VButton _btnXemDoanhSo;
        private VPharma.GUI.VTitle lblHoTen;
        private VPharma.GUI.VTitle lblNgaySinh;
        private VPharma.GUI.VTitle lblGioiTinh;
        private VPharma.GUI.VTitle lblSDT;
        private VPharma.GUI.VTitle lblEmail;
        private VPharma.GUI.VTitle lblNgayVaoLam;
        private VPharma.GUI.VTitle lblDiaChi;
        private VPharma.GUI.VTitle lblTenDN;
        private VPharma.GUI.VTitle lblMatKhau;
        private VPharma.GUI.VTitle lblVaiTro;
        private VPharma.GUI.VTitle lblTrangThai;
        private VPharma.GUI.VTitle lblTuNgay;
        private VPharma.GUI.VTitle lblDenNgay;
    }
}
