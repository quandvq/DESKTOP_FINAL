namespace VPharma.GUI.BanHang
{
    partial class FrmBanHang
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
            this.lblRoleBadge = new System.Windows.Forms.Label();
            this.pnlTopSearch = new System.Windows.Forms.Panel();
            this.btnScan = new VPharma.GUI.VButton();
            this.txtTimSP = new System.Windows.Forms.TextBox();
            this.btnThemSP = new VPharma.GUI.VButton();
            this.dgvGioHang = new VPharma.GUI.VGrid();
            this.pnlKeDon = new System.Windows.Forms.Panel();
            this.chkXacNhanKeDon = new System.Windows.Forms.CheckBox();
            this.btnHuyDon = new VPharma.GUI.VButton();
            this.btnDonMoi = new VPharma.GUI.VButton();
            this.pnlKhachHang = new System.Windows.Forms.Panel();
            this.lblKHTitle = new VPharma.GUI.VTitle();
            this.lblSDTLabel = new System.Windows.Forms.Label();
            this.txtSDTKH = new System.Windows.Forms.TextBox();
            this.btnTimKH = new VPharma.GUI.VButton();
            this.btnKhachMoi = new VPharma.GUI.VButton();
            this.lblTenKH = new System.Windows.Forms.Label();
            this.pnlKhuyenMai = new System.Windows.Forms.Panel();
            this.lblKMTitle = new VPharma.GUI.VTitle();
            this.lblKMInfo = new System.Windows.Forms.Label();
            this.lblVoucherLabel = new System.Windows.Forms.Label();
            this.txtMaVoucher = new System.Windows.Forms.TextBox();
            this.btnApDungVoucher = new VPharma.GUI.VButton();
            this.pnlThanhToan = new System.Windows.Forms.Panel();
            this.lblTTTitle = new VPharma.GUI.VTitle();
            this.lblTongTienHangTitle = new System.Windows.Forms.Label();
            this.lblTongTienHang = new System.Windows.Forms.Label();
            this.lblTienGiamTitle = new System.Windows.Forms.Label();
            this.lblTienGiam = new System.Windows.Forms.Label();
            this.lblKhachPhaiTraTitle = new VPharma.GUI.VTitle();
            this.lblKhachPhaiTra = new System.Windows.Forms.Label();
            this.rdoTienMat = new System.Windows.Forms.RadioButton();
            this.rdoChuyenKhoan = new System.Windows.Forms.RadioButton();
            this.lblKhachDuaTitle = new System.Windows.Forms.Label();
            this.txtKhachDua = new System.Windows.Forms.TextBox();
            this.lblTienThoiTitle = new System.Windows.Forms.Label();
            this.lblTienThoi = new System.Windows.Forms.Label();
            this.btnInHoaDon = new VPharma.GUI.VButton();
            this.btnThanhToan = new VPharma.GUI.VButton();
            this.pnlTopSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.pnlKeDon.SuspendLayout();
            this.pnlKhachHang.SuspendLayout();
            this.pnlKhuyenMai.SuspendLayout();
            this.pnlThanhToan.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Bán hàng";
            //
            // lblRoleBadge
            //
            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(251)))));
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(86)))), ((int)(((byte)(163)))));
            this.lblRoleBadge.Location = new System.Drawing.Point(852, 18);
            this.lblRoleBadge.Name = "lblRoleBadge";
            this.lblRoleBadge.Size = new System.Drawing.Size(218, 24);
            this.lblRoleBadge.Text = "Chủ nhà thuốc, Nhân viên bán hàng";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // pnlTopSearch
            //
            this.pnlTopSearch.BackColor = System.Drawing.Color.White;
            this.pnlTopSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTopSearch.Controls.Add(this.btnScan);
            this.pnlTopSearch.Controls.Add(this.txtTimSP);
            this.pnlTopSearch.Controls.Add(this.btnThemSP);
            this.pnlTopSearch.Location = new System.Drawing.Point(20, 56);
            this.pnlTopSearch.Name = "pnlTopSearch";
            this.pnlTopSearch.Size = new System.Drawing.Size(684, 52);
            //
            // btnScan
            //
            this.btnScan.Location = new System.Drawing.Point(10, 10);
            this.btnScan.Name = "btnScan";
            this.btnScan.Size = new System.Drawing.Size(36, 30);
            this.btnScan.TabStop = false;
            this.btnScan.Click += new System.EventHandler(this.btnScan_Click);
            this.btnScan.Paint += new System.Windows.Forms.PaintEventHandler(this.btnScan_Paint);
            //
            // txtTimSP
            //
            this.txtTimSP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimSP.Location = new System.Drawing.Point(54, 12);
            this.txtTimSP.Name = "txtTimSP";
            this.txtTimSP.Size = new System.Drawing.Size(528, 25);
            this.txtTimSP.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimSP_KeyDown);
            //
            // btnThemSP
            //
            this.btnThemSP.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnThemSP.Location = new System.Drawing.Point(590, 10);
            this.btnThemSP.Name = "btnThemSP";
            this.btnThemSP.Size = new System.Drawing.Size(82, 30);
            this.btnThemSP.Text = "Thêm";
            this.btnThemSP.Click += new System.EventHandler(this.btnThemSP_Click);
            //
            // dgvGioHang
            //
            this.dgvGioHang.Location = new System.Drawing.Point(20, 118);
            this.dgvGioHang.Name = "dgvGioHang";
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.Size = new System.Drawing.Size(684, 370);
            //
            // pnlKeDon
            //
            this.pnlKeDon.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(240)))), ((int)(((byte)(214)))));
            this.pnlKeDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKeDon.Controls.Add(this.chkXacNhanKeDon);
            this.pnlKeDon.Location = new System.Drawing.Point(20, 500);
            this.pnlKeDon.Name = "pnlKeDon";
            this.pnlKeDon.Size = new System.Drawing.Size(684, 42);
            //
            // chkXacNhanKeDon
            //
            this.chkXacNhanKeDon.AutoSize = true;
            this.chkXacNhanKeDon.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.chkXacNhanKeDon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(175)))), ((int)(((byte)(70)))), ((int)(((byte)(0)))));
            this.chkXacNhanKeDon.Location = new System.Drawing.Point(12, 10);
            this.chkXacNhanKeDon.Name = "chkXacNhanKeDon";
            this.chkXacNhanKeDon.Text = "Đơn có thuốc kê đơn. Đã xác nhận kiểm tra đơn thuốc.";
            this.chkXacNhanKeDon.Visible = false;
            //
            // btnHuyDon
            //
            this.btnHuyDon.Kind = VPharma.GUI.ThemeManager.ButtonKind.Danger;
            this.btnHuyDon.Location = new System.Drawing.Point(20, 554);
            this.btnHuyDon.Name = "btnHuyDon";
            this.btnHuyDon.Size = new System.Drawing.Size(110, 34);
            this.btnHuyDon.Text = "Hủy đơn";
            this.btnHuyDon.Click += new System.EventHandler(this.btnDonMoi_Click);
            //
            // btnDonMoi
            //
            this.btnDonMoi.Location = new System.Drawing.Point(140, 554);
            this.btnDonMoi.Name = "btnDonMoi";
            this.btnDonMoi.Size = new System.Drawing.Size(110, 34);
            this.btnDonMoi.Text = "Đơn mới";
            this.btnDonMoi.Click += new System.EventHandler(this.btnDonMoi_Click);
            //
            // pnlKhachHang
            //
            this.pnlKhachHang.BackColor = System.Drawing.Color.White;
            this.pnlKhachHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKhachHang.Controls.Add(this.lblKHTitle);
            this.pnlKhachHang.Controls.Add(this.lblSDTLabel);
            this.pnlKhachHang.Controls.Add(this.txtSDTKH);
            this.pnlKhachHang.Controls.Add(this.btnTimKH);
            this.pnlKhachHang.Controls.Add(this.btnKhachMoi);
            this.pnlKhachHang.Controls.Add(this.lblTenKH);
            this.pnlKhachHang.Location = new System.Drawing.Point(720, 56);
            this.pnlKhachHang.Name = "pnlKhachHang";
            this.pnlKhachHang.Size = new System.Drawing.Size(350, 118);
            //
            // lblKHTitle
            //
            this.lblKHTitle.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblKHTitle.Location = new System.Drawing.Point(12, 10);
            this.lblKHTitle.Name = "lblKHTitle";
            this.lblKHTitle.Text = "Khách hàng";
            //
            // lblSDTLabel
            //
            this.lblSDTLabel.AutoSize = true;
            this.lblSDTLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSDTLabel.Location = new System.Drawing.Point(12, 34);
            this.lblSDTLabel.Name = "lblSDTLabel";
            this.lblSDTLabel.Text = "SĐT khách hàng";
            //
            // txtSDTKH
            //
            this.txtSDTKH.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtSDTKH.Location = new System.Drawing.Point(12, 54);
            this.txtSDTKH.Name = "txtSDTKH";
            this.txtSDTKH.Size = new System.Drawing.Size(172, 24);
            //
            // btnTimKH
            //
            this.btnTimKH.Location = new System.Drawing.Point(190, 53);
            this.btnTimKH.Name = "btnTimKH";
            this.btnTimKH.Size = new System.Drawing.Size(58, 26);
            this.btnTimKH.Text = "Tìm";
            this.btnTimKH.Click += new System.EventHandler(this.btnTimKH_Click);
            //
            // btnKhachMoi
            //
            this.btnKhachMoi.Location = new System.Drawing.Point(254, 53);
            this.btnKhachMoi.Name = "btnKhachMoi";
            this.btnKhachMoi.Size = new System.Drawing.Size(84, 26);
            this.btnKhachMoi.Text = "+ Khách mới";
            //
            // lblTenKH
            //
            this.lblTenKH.AutoSize = true;
            this.lblTenKH.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblTenKH.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(101)))));
            this.lblTenKH.Location = new System.Drawing.Point(12, 88);
            this.lblTenKH.Name = "lblTenKH";
            this.lblTenKH.Text = "Khách lẻ";
            //
            // pnlKhuyenMai
            //
            this.pnlKhuyenMai.BackColor = System.Drawing.Color.White;
            this.pnlKhuyenMai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKhuyenMai.Controls.Add(this.lblKMTitle);
            this.pnlKhuyenMai.Controls.Add(this.lblKMInfo);
            this.pnlKhuyenMai.Controls.Add(this.lblVoucherLabel);
            this.pnlKhuyenMai.Controls.Add(this.txtMaVoucher);
            this.pnlKhuyenMai.Controls.Add(this.btnApDungVoucher);
            this.pnlKhuyenMai.Location = new System.Drawing.Point(720, 186);
            this.pnlKhuyenMai.Name = "pnlKhuyenMai";
            this.pnlKhuyenMai.Size = new System.Drawing.Size(350, 134);
            //
            // lblKMTitle
            //
            this.lblKMTitle.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblKMTitle.Location = new System.Drawing.Point(12, 10);
            this.lblKMTitle.Name = "lblKMTitle";
            this.lblKMTitle.Text = "Khuyến mãi";
            //
            // lblKMInfo
            //
            this.lblKMInfo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(245)))), ((int)(((byte)(235)))));
            this.lblKMInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(116)))), ((int)(((byte)(73)))));
            this.lblKMInfo.Location = new System.Drawing.Point(12, 34);
            this.lblKMInfo.Name = "lblKMInfo";
            this.lblKMInfo.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.lblKMInfo.Size = new System.Drawing.Size(324, 38);
            this.lblKMInfo.Text = "Không có KM đơn hàng";
            //
            // lblVoucherLabel
            //
            this.lblVoucherLabel.AutoSize = true;
            this.lblVoucherLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblVoucherLabel.Location = new System.Drawing.Point(12, 78);
            this.lblVoucherLabel.Name = "lblVoucherLabel";
            this.lblVoucherLabel.Text = "Mã voucher";
            //
            // txtMaVoucher
            //
            this.txtMaVoucher.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtMaVoucher.Location = new System.Drawing.Point(12, 98);
            this.txtMaVoucher.Name = "txtMaVoucher";
            this.txtMaVoucher.Size = new System.Drawing.Size(230, 24);
            //
            // btnApDungVoucher
            //
            this.btnApDungVoucher.Location = new System.Drawing.Point(248, 97);
            this.btnApDungVoucher.Name = "btnApDungVoucher";
            this.btnApDungVoucher.Size = new System.Drawing.Size(88, 26);
            this.btnApDungVoucher.Text = "Áp dụng";
            this.btnApDungVoucher.Click += new System.EventHandler(this.btnApDungVoucher_Click);
            //
            // pnlThanhToan
            //
            this.pnlThanhToan.BackColor = System.Drawing.Color.White;
            this.pnlThanhToan.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlThanhToan.Controls.Add(this.lblTTTitle);
            this.pnlThanhToan.Controls.Add(this.lblTongTienHangTitle);
            this.pnlThanhToan.Controls.Add(this.lblTongTienHang);
            this.pnlThanhToan.Controls.Add(this.lblTienGiamTitle);
            this.pnlThanhToan.Controls.Add(this.lblTienGiam);
            this.pnlThanhToan.Controls.Add(this.lblKhachPhaiTraTitle);
            this.pnlThanhToan.Controls.Add(this.lblKhachPhaiTra);
            this.pnlThanhToan.Controls.Add(this.rdoTienMat);
            this.pnlThanhToan.Controls.Add(this.rdoChuyenKhoan);
            this.pnlThanhToan.Controls.Add(this.lblKhachDuaTitle);
            this.pnlThanhToan.Controls.Add(this.txtKhachDua);
            this.pnlThanhToan.Controls.Add(this.lblTienThoiTitle);
            this.pnlThanhToan.Controls.Add(this.lblTienThoi);
            this.pnlThanhToan.Controls.Add(this.btnInHoaDon);
            this.pnlThanhToan.Controls.Add(this.btnThanhToan);
            this.pnlThanhToan.Location = new System.Drawing.Point(720, 332);
            this.pnlThanhToan.Name = "pnlThanhToan";
            this.pnlThanhToan.Size = new System.Drawing.Size(350, 256);
            //
            // lblTTTitle
            //
            this.lblTTTitle.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblTTTitle.Location = new System.Drawing.Point(12, 10);
            this.lblTTTitle.Name = "lblTTTitle";
            this.lblTTTitle.Text = "Thanh toán";
            //
            // lblTongTienHangTitle
            //
            this.lblTongTienHangTitle.AutoSize = true;
            this.lblTongTienHangTitle.Location = new System.Drawing.Point(12, 36);
            this.lblTongTienHangTitle.Name = "lblTongTienHangTitle";
            this.lblTongTienHangTitle.Text = "Tổng tiền hàng";
            //
            // lblTongTienHang
            //
            this.lblTongTienHang.Location = new System.Drawing.Point(160, 36);
            this.lblTongTienHang.Name = "lblTongTienHang";
            this.lblTongTienHang.Size = new System.Drawing.Size(176, 19);
            this.lblTongTienHang.Text = "0";
            this.lblTongTienHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblTienGiamTitle
            //
            this.lblTienGiamTitle.AutoSize = true;
            this.lblTienGiamTitle.Location = new System.Drawing.Point(12, 60);
            this.lblTienGiamTitle.Name = "lblTienGiamTitle";
            this.lblTienGiamTitle.Text = "Khuyến mãi";
            //
            // lblTienGiam
            //
            this.lblTienGiam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(116)))), ((int)(((byte)(73)))));
            this.lblTienGiam.Location = new System.Drawing.Point(160, 60);
            this.lblTienGiam.Name = "lblTienGiam";
            this.lblTienGiam.Size = new System.Drawing.Size(176, 19);
            this.lblTienGiam.Text = "0";
            this.lblTienGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblKhachPhaiTraTitle
            //
            this.lblKhachPhaiTraTitle.Level = VPharma.GUI.VTitleLevel.SectionTitle;
            this.lblKhachPhaiTraTitle.Location = new System.Drawing.Point(12, 88);
            this.lblKhachPhaiTraTitle.Name = "lblKhachPhaiTraTitle";
            this.lblKhachPhaiTraTitle.Text = "Khách phải trả";
            //
            // lblKhachPhaiTra
            //
            this.lblKhachPhaiTra.Font = new System.Drawing.Font("Segoe UI Semibold", 14F);
            this.lblKhachPhaiTra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(81)))), ((int)(((byte)(163)))));
            this.lblKhachPhaiTra.Location = new System.Drawing.Point(150, 84);
            this.lblKhachPhaiTra.Name = "lblKhachPhaiTra";
            this.lblKhachPhaiTra.Size = new System.Drawing.Size(186, 28);
            this.lblKhachPhaiTra.Text = "0 ₫";
            this.lblKhachPhaiTra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // rdoTienMat
            //
            this.rdoTienMat.AutoSize = true;
            this.rdoTienMat.Checked = true;
            this.rdoTienMat.Location = new System.Drawing.Point(14, 122);
            this.rdoTienMat.Name = "rdoTienMat";
            this.rdoTienMat.TabStop = true;
            this.rdoTienMat.Text = "Tiền mặt";
            //
            // rdoChuyenKhoan
            //
            this.rdoChuyenKhoan.AutoSize = true;
            this.rdoChuyenKhoan.Location = new System.Drawing.Point(120, 122);
            this.rdoChuyenKhoan.Name = "rdoChuyenKhoan";
            this.rdoChuyenKhoan.Text = "Chuyển khoản";
            //
            // lblKhachDuaTitle
            //
            this.lblKhachDuaTitle.AutoSize = true;
            this.lblKhachDuaTitle.Location = new System.Drawing.Point(12, 154);
            this.lblKhachDuaTitle.Name = "lblKhachDuaTitle";
            this.lblKhachDuaTitle.Text = "Khách đưa";
            //
            // txtKhachDua
            //
            this.txtKhachDua.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtKhachDua.Location = new System.Drawing.Point(160, 150);
            this.txtKhachDua.Name = "txtKhachDua";
            this.txtKhachDua.Size = new System.Drawing.Size(176, 24);
            this.txtKhachDua.Text = "0";
            this.txtKhachDua.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtKhachDua.TextChanged += new System.EventHandler(this.txtKhachDua_TextChanged);
            //
            // lblTienThoiTitle
            //
            this.lblTienThoiTitle.AutoSize = true;
            this.lblTienThoiTitle.Location = new System.Drawing.Point(12, 182);
            this.lblTienThoiTitle.Name = "lblTienThoiTitle";
            this.lblTienThoiTitle.Text = "Tiền thối";
            //
            // lblTienThoi
            //
            this.lblTienThoi.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblTienThoi.Location = new System.Drawing.Point(160, 182);
            this.lblTienThoi.Name = "lblTienThoi";
            this.lblTienThoi.Size = new System.Drawing.Size(176, 19);
            this.lblTienThoi.Text = "0";
            this.lblTienThoi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnInHoaDon
            //
            this.btnInHoaDon.Location = new System.Drawing.Point(12, 210);
            this.btnInHoaDon.Name = "btnInHoaDon";
            this.btnInHoaDon.Size = new System.Drawing.Size(110, 34);
            this.btnInHoaDon.Text = "In hóa đơn";
            //
            // btnThanhToan
            //
            this.btnThanhToan.Kind = VPharma.GUI.ThemeManager.ButtonKind.Primary;
            this.btnThanhToan.Location = new System.Drawing.Point(130, 210);
            this.btnThanhToan.Name = "btnThanhToan";
            this.btnThanhToan.Size = new System.Drawing.Size(206, 34);
            this.btnThanhToan.Text = "Thanh toán (F9)";
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);
            //
            // FrmBanHang
            //
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1090, 608);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblRoleBadge);
            this.Controls.Add(this.pnlTopSearch);
            this.Controls.Add(this.dgvGioHang);
            this.Controls.Add(this.pnlKeDon);
            this.Controls.Add(this.btnHuyDon);
            this.Controls.Add(this.btnDonMoi);
            this.Controls.Add(this.pnlKhachHang);
            this.Controls.Add(this.pnlKhuyenMai);
            this.Controls.Add(this.pnlThanhToan);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "FrmBanHang";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bán hàng - V-Pharma";
            this.pnlTopSearch.ResumeLayout(false);
            this.pnlTopSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).EndInit();
            this.pnlKeDon.ResumeLayout(false);
            this.pnlKeDon.PerformLayout();
            this.pnlKhachHang.ResumeLayout(false);
            this.pnlKhachHang.PerformLayout();
            this.pnlKhuyenMai.ResumeLayout(false);
            this.pnlKhuyenMai.PerformLayout();
            this.pnlThanhToan.ResumeLayout(false);
            this.pnlThanhToan.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private VPharma.GUI.VTitle lblTitle;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.Panel pnlTopSearch;
        private VPharma.GUI.VButton btnScan;
        private System.Windows.Forms.TextBox txtTimSP;
        private VPharma.GUI.VButton btnThemSP;
        private VPharma.GUI.VGrid dgvGioHang;
        private System.Windows.Forms.Panel pnlKeDon;
        private System.Windows.Forms.CheckBox chkXacNhanKeDon;
        private VPharma.GUI.VButton btnHuyDon;
        private VPharma.GUI.VButton btnDonMoi;
        private System.Windows.Forms.Panel pnlKhachHang;
        private VPharma.GUI.VTitle lblKHTitle;
        private System.Windows.Forms.Label lblSDTLabel;
        private System.Windows.Forms.TextBox txtSDTKH;
        private VPharma.GUI.VButton btnTimKH;
        private VPharma.GUI.VButton btnKhachMoi;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.Panel pnlKhuyenMai;
        private VPharma.GUI.VTitle lblKMTitle;
        private System.Windows.Forms.Label lblKMInfo;
        private System.Windows.Forms.Label lblVoucherLabel;
        private System.Windows.Forms.TextBox txtMaVoucher;
        private VPharma.GUI.VButton btnApDungVoucher;
        private System.Windows.Forms.Panel pnlThanhToan;
        private VPharma.GUI.VTitle lblTTTitle;
        private System.Windows.Forms.Label lblTongTienHangTitle;
        private System.Windows.Forms.Label lblTongTienHang;
        private System.Windows.Forms.Label lblTienGiamTitle;
        private System.Windows.Forms.Label lblTienGiam;
        private VPharma.GUI.VTitle lblKhachPhaiTraTitle;
        private System.Windows.Forms.Label lblKhachPhaiTra;
        private System.Windows.Forms.RadioButton rdoTienMat;
        private System.Windows.Forms.RadioButton rdoChuyenKhoan;
        private System.Windows.Forms.Label lblKhachDuaTitle;
        private System.Windows.Forms.TextBox txtKhachDua;
        private System.Windows.Forms.Label lblTienThoiTitle;
        private System.Windows.Forms.Label lblTienThoi;
        private VPharma.GUI.VButton btnInHoaDon;
        private VPharma.GUI.VButton btnThanhToan;
    }
}
