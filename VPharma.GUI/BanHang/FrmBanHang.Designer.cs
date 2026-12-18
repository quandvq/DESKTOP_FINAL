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
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblRoleBadge = new System.Windows.Forms.Label();
            this.pnlTopSearch = new System.Windows.Forms.Panel();
            this.btnScan = new System.Windows.Forms.Button();
            this.txtTimSP = new System.Windows.Forms.TextBox();
            this.btnThemSP = new System.Windows.Forms.Button();
            this.dgvGioHang = new System.Windows.Forms.DataGridView();
            this.pnlKeDon = new System.Windows.Forms.Panel();
            this.chkXacNhanKeDon = new System.Windows.Forms.CheckBox();
            this.btnHuyDon = new System.Windows.Forms.Button();
            this.btnDonMoi = new System.Windows.Forms.Button();

            this.pnlKhachHang = new System.Windows.Forms.Panel();
            this.lblKHTitle = new System.Windows.Forms.Label();
            this.lblSDTLabel = new System.Windows.Forms.Label();
            this.txtSDTKH = new System.Windows.Forms.TextBox();
            this.btnTimKH = new System.Windows.Forms.Button();
            this.btnKhachMoi = new System.Windows.Forms.Button();
            this.lblTenKH = new System.Windows.Forms.Label();

            this.pnlKhuyenMai = new System.Windows.Forms.Panel();
            this.lblKMTitle = new System.Windows.Forms.Label();
            this.lblKMInfo = new System.Windows.Forms.Label();
            this.lblVoucherLabel = new System.Windows.Forms.Label();
            this.txtMaVoucher = new System.Windows.Forms.TextBox();
            this.btnApDungVoucher = new System.Windows.Forms.Button();

            this.pnlThanhToan = new System.Windows.Forms.Panel();
            this.lblTTTitle = new System.Windows.Forms.Label();
            this.lblTongTienHangTitle = new System.Windows.Forms.Label();
            this.lblTongTienHang = new System.Windows.Forms.Label();
            this.lblTienGiamTitle = new System.Windows.Forms.Label();
            this.lblTienGiam = new System.Windows.Forms.Label();
            this.lblKhachPhaiTraTitle = new System.Windows.Forms.Label();
            this.lblKhachPhaiTra = new System.Windows.Forms.Label();
            this.rdoTienMat = new System.Windows.Forms.RadioButton();
            this.rdoChuyenKhoan = new System.Windows.Forms.RadioButton();
            this.lblKhachDuaTitle = new System.Windows.Forms.Label();
            this.txtKhachDua = new System.Windows.Forms.TextBox();
            this.lblTienThoiTitle = new System.Windows.Forms.Label();
            this.lblTienThoi = new System.Windows.Forms.Label();
            this.btnInHoaDon = new System.Windows.Forms.Button();
            this.btnThanhToan = new System.Windows.Forms.Button();

            this.pnlTopSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvGioHang)).BeginInit();
            this.pnlKeDon.SuspendLayout();
            this.pnlKhachHang.SuspendLayout();
            this.pnlKhuyenMai.SuspendLayout();
            this.pnlThanhToan.SuspendLayout();
            this.SuspendLayout();

            // Header
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblTitle.Location = new System.Drawing.Point(20, 14);
            this.lblTitle.Text = "Bán hàng";

            this.lblRoleBadge.BackColor = System.Drawing.Color.FromArgb(232, 240, 254);
            this.lblRoleBadge.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblRoleBadge.ForeColor = System.Drawing.Color.FromArgb(30, 78, 140);
            this.lblRoleBadge.Location = new System.Drawing.Point(852, 18);
            this.lblRoleBadge.Size = new System.Drawing.Size(218, 24);
            this.lblRoleBadge.Text = "Chủ nhà thuốc, Nhân viên bán hàng";
            this.lblRoleBadge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            // Search bar + Icon Scan
            this.pnlTopSearch.BackColor = System.Drawing.Color.White;
            this.pnlTopSearch.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTopSearch.Controls.Add(this.btnScan);
            this.pnlTopSearch.Controls.Add(this.txtTimSP);
            this.pnlTopSearch.Controls.Add(this.btnThemSP);
            this.pnlTopSearch.Location = new System.Drawing.Point(20, 56);
            this.pnlTopSearch.Size = new System.Drawing.Size(684, 52);

            // btnScan (tự vẽ icon mã vạch)
            this.btnScan.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.btnScan.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(203, 213, 225);
            this.btnScan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnScan.Location = new System.Drawing.Point(10, 10);
            this.btnScan.Size = new System.Drawing.Size(36, 30);
            this.btnScan.TabStop = false;
            this.btnScan.UseVisualStyleBackColor = false;
            this.btnScan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnScan.Paint += (s, e) =>
            {
                var g = e.Graphics;
                using (var pen = new System.Drawing.Pen(System.Drawing.Color.FromArgb(26, 79, 139), 2f))
                {
                    // 4 góc khung scan
                    g.DrawLine(pen, 5, 10, 5, 5); g.DrawLine(pen, 5, 5, 10, 5);
                    g.DrawLine(pen, 26, 5, 31, 5); g.DrawLine(pen, 31, 5, 31, 10);
                    g.DrawLine(pen, 5, 20, 5, 25); g.DrawLine(pen, 5, 25, 10, 25);
                    g.DrawLine(pen, 26, 25, 31, 25); g.DrawLine(pen, 31, 25, 31, 20);
                }
                using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(30, 41, 59)))
                {
                    // Các vạch mã vạch
                    g.FillRectangle(brush, 10, 9, 2, 12);
                    g.FillRectangle(brush, 14, 9, 1, 12);
                    g.FillRectangle(brush, 17, 9, 3, 12);
                    g.FillRectangle(brush, 22, 9, 1, 12);
                    g.FillRectangle(brush, 25, 9, 2, 12);
                }
                // Đường laser đỏ giữa
                using (var laser = new System.Drawing.Pen(System.Drawing.Color.FromArgb(220, 38, 38), 1.5f))
                {
                    g.DrawLine(laser, 8, 15, 28, 15);
                }
            };
            this.btnScan.Click += (s, e) => { this.txtTimSP.Focus(); };

            this.txtTimSP.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTimSP.Location = new System.Drawing.Point(54, 12);
            this.txtTimSP.Size = new System.Drawing.Size(528, 25);
            this.txtTimSP.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtTimSP_KeyDown);

            this.btnThemSP.BackColor = System.Drawing.Color.FromArgb(26, 79, 139);
            this.btnThemSP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThemSP.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnThemSP.ForeColor = System.Drawing.Color.White;
            this.btnThemSP.Location = new System.Drawing.Point(590, 10);
            this.btnThemSP.Size = new System.Drawing.Size(82, 30);
            this.btnThemSP.Text = "Thêm";
            this.btnThemSP.UseVisualStyleBackColor = false;
            this.btnThemSP.Click += new System.EventHandler(this.btnThemSP_Click);

            // Cart Grid
            this.dgvGioHang.AllowUserToAddRows = false;
            this.dgvGioHang.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvGioHang.BackgroundColor = System.Drawing.Color.White;
            this.dgvGioHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.dgvGioHang.ColumnHeadersHeight = 36;
            this.dgvGioHang.EnableHeadersVisualStyles = false;
            this.dgvGioHang.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
            this.dgvGioHang.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.dgvGioHang.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.dgvGioHang.Location = new System.Drawing.Point(20, 118);
            this.dgvGioHang.ReadOnly = true;
            this.dgvGioHang.RowHeadersVisible = false;
            this.dgvGioHang.RowTemplate.Height = 34;
            this.dgvGioHang.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvGioHang.Size = new System.Drawing.Size(684, 370);

            // Prescription warning bar
            this.pnlKeDon.BackColor = System.Drawing.Color.FromArgb(255, 244, 229);
            this.pnlKeDon.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKeDon.Controls.Add(this.chkXacNhanKeDon);
            this.pnlKeDon.Location = new System.Drawing.Point(20, 500);
            this.pnlKeDon.Size = new System.Drawing.Size(684, 42);

            this.chkXacNhanKeDon.AutoSize = true;
            this.chkXacNhanKeDon.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.chkXacNhanKeDon.ForeColor = System.Drawing.Color.FromArgb(180, 83, 9);
            this.chkXacNhanKeDon.Location = new System.Drawing.Point(12, 10);
            this.chkXacNhanKeDon.Text = "Đơn có thuốc kê đơn. Đã xác nhận kiểm tra đơn thuốc.";
            this.chkXacNhanKeDon.Visible = false;

            // Bottom left buttons
            this.btnHuyDon.BackColor = System.Drawing.Color.White;
            this.btnHuyDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHuyDon.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnHuyDon.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.btnHuyDon.Location = new System.Drawing.Point(20, 554);
            this.btnHuyDon.Size = new System.Drawing.Size(110, 34);
            this.btnHuyDon.Text = "Hủy đơn";
            this.btnHuyDon.UseVisualStyleBackColor = false;
            this.btnHuyDon.Click += new System.EventHandler(this.btnDonMoi_Click);

            this.btnDonMoi.BackColor = System.Drawing.Color.White;
            this.btnDonMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDonMoi.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.btnDonMoi.Location = new System.Drawing.Point(140, 554);
            this.btnDonMoi.Size = new System.Drawing.Size(110, 34);
            this.btnDonMoi.Text = "Đơn mới";
            this.btnDonMoi.UseVisualStyleBackColor = false;
            this.btnDonMoi.Click += new System.EventHandler(this.btnDonMoi_Click);

            // Card 1: Khách hàng
            this.pnlKhachHang.BackColor = System.Drawing.Color.White;
            this.pnlKhachHang.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKhachHang.Controls.Add(this.lblKHTitle);
            this.pnlKhachHang.Controls.Add(this.lblSDTLabel);
            this.pnlKhachHang.Controls.Add(this.txtSDTKH);
            this.pnlKhachHang.Controls.Add(this.btnTimKH);
            this.pnlKhachHang.Controls.Add(this.btnKhachMoi);
            this.pnlKhachHang.Controls.Add(this.lblTenKH);
            this.pnlKhachHang.Location = new System.Drawing.Point(720, 56);
            this.pnlKhachHang.Size = new System.Drawing.Size(350, 118);

            this.lblKHTitle.AutoSize = true;
            this.lblKHTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblKHTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblKHTitle.Location = new System.Drawing.Point(12, 10);
            this.lblKHTitle.Text = "Khách hàng";

            this.lblSDTLabel.AutoSize = true;
            this.lblSDTLabel.ForeColor = System.Drawing.Color.DimGray;
            this.lblSDTLabel.Location = new System.Drawing.Point(12, 34);
            this.lblSDTLabel.Text = "SĐT khách hàng";

            this.txtSDTKH.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtSDTKH.Location = new System.Drawing.Point(12, 54);
            this.txtSDTKH.Size = new System.Drawing.Size(172, 24);

            this.btnTimKH.BackColor = System.Drawing.Color.White;
            this.btnTimKH.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTimKH.Location = new System.Drawing.Point(190, 53);
            this.btnTimKH.Size = new System.Drawing.Size(58, 26);
            this.btnTimKH.Text = "Tìm";
            this.btnTimKH.Click += new System.EventHandler(this.btnTimKH_Click);

            this.btnKhachMoi.BackColor = System.Drawing.Color.White;
            this.btnKhachMoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKhachMoi.Location = new System.Drawing.Point(254, 53);
            this.btnKhachMoi.Size = new System.Drawing.Size(84, 26);
            this.btnKhachMoi.Text = "+ Khách mới";

            this.lblTenKH.AutoSize = true;
            this.lblTenKH.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTenKH.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblTenKH.Location = new System.Drawing.Point(12, 88);
            this.lblTenKH.Text = "Khách lẻ";

            // Card 2: Khuyến mãi
            this.pnlKhuyenMai.BackColor = System.Drawing.Color.White;
            this.pnlKhuyenMai.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKhuyenMai.Controls.Add(this.lblKMTitle);
            this.pnlKhuyenMai.Controls.Add(this.lblKMInfo);
            this.pnlKhuyenMai.Controls.Add(this.lblVoucherLabel);
            this.pnlKhuyenMai.Controls.Add(this.txtMaVoucher);
            this.pnlKhuyenMai.Controls.Add(this.btnApDungVoucher);
            this.pnlKhuyenMai.Location = new System.Drawing.Point(720, 186);
            this.pnlKhuyenMai.Size = new System.Drawing.Size(350, 134);

            this.lblKMTitle.AutoSize = true;
            this.lblKMTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblKMTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblKMTitle.Location = new System.Drawing.Point(12, 10);
            this.lblKMTitle.Text = "Khuyến mãi";

            this.lblKMInfo.BackColor = System.Drawing.Color.FromArgb(236, 253, 245);
            this.lblKMInfo.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblKMInfo.Location = new System.Drawing.Point(12, 34);
            this.lblKMInfo.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.lblKMInfo.Size = new System.Drawing.Size(324, 38);
            this.lblKMInfo.Text = "Không có KM đơn hàng";

            this.lblVoucherLabel.AutoSize = true;
            this.lblVoucherLabel.ForeColor = System.Drawing.Color.DimGray;
            this.lblVoucherLabel.Location = new System.Drawing.Point(12, 78);
            this.lblVoucherLabel.Text = "Mã voucher";

            this.txtMaVoucher.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtMaVoucher.Location = new System.Drawing.Point(12, 98);
            this.txtMaVoucher.Size = new System.Drawing.Size(230, 24);

            this.btnApDungVoucher.BackColor = System.Drawing.Color.White;
            this.btnApDungVoucher.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnApDungVoucher.Location = new System.Drawing.Point(248, 97);
            this.btnApDungVoucher.Size = new System.Drawing.Size(88, 26);
            this.btnApDungVoucher.Text = "Áp dụng";
            this.btnApDungVoucher.Click += new System.EventHandler(this.btnApDungVoucher_Click);

            // Card 3: Thanh toán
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
            this.pnlThanhToan.Size = new System.Drawing.Size(350, 256);

            this.lblTTTitle.AutoSize = true;
            this.lblTTTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblTTTitle.ForeColor = System.Drawing.Color.FromArgb(20, 45, 76);
            this.lblTTTitle.Location = new System.Drawing.Point(12, 10);
            this.lblTTTitle.Text = "Thanh toán";

            this.lblTongTienHangTitle.AutoSize = true;
            this.lblTongTienHangTitle.Location = new System.Drawing.Point(12, 36);
            this.lblTongTienHangTitle.Text = "Tổng tiền hàng";

            this.lblTongTienHang.Location = new System.Drawing.Point(160, 36);
            this.lblTongTienHang.Size = new System.Drawing.Size(176, 19);
            this.lblTongTienHang.Text = "0";
            this.lblTongTienHang.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblTienGiamTitle.AutoSize = true;
            this.lblTienGiamTitle.Location = new System.Drawing.Point(12, 60);
            this.lblTienGiamTitle.Text = "Khuyến mãi";

            this.lblTienGiam.ForeColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.lblTienGiam.Location = new System.Drawing.Point(160, 60);
            this.lblTienGiam.Size = new System.Drawing.Size(176, 19);
            this.lblTienGiam.Text = "0";
            this.lblTienGiam.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.lblKhachPhaiTraTitle.AutoSize = true;
            this.lblKhachPhaiTraTitle.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblKhachPhaiTraTitle.Location = new System.Drawing.Point(12, 88);
            this.lblKhachPhaiTraTitle.Text = "Khách phải trả";

            this.lblKhachPhaiTra.Font = new System.Drawing.Font("Segoe UI", 13.5F, System.Drawing.FontStyle.Bold);
            this.lblKhachPhaiTra.ForeColor = System.Drawing.Color.FromArgb(26, 79, 139);
            this.lblKhachPhaiTra.Location = new System.Drawing.Point(150, 84);
            this.lblKhachPhaiTra.Size = new System.Drawing.Size(186, 28);
            this.lblKhachPhaiTra.Text = "0 ₫";
            this.lblKhachPhaiTra.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.rdoTienMat.AutoSize = true;
            this.rdoTienMat.Checked = true;
            this.rdoTienMat.Location = new System.Drawing.Point(14, 122);
            this.rdoTienMat.Text = "Tiền mặt";

            this.rdoChuyenKhoan.AutoSize = true;
            this.rdoChuyenKhoan.Location = new System.Drawing.Point(120, 122);
            this.rdoChuyenKhoan.Text = "Chuyển khoản";

            this.lblKhachDuaTitle.AutoSize = true;
            this.lblKhachDuaTitle.Location = new System.Drawing.Point(12, 154);
            this.lblKhachDuaTitle.Text = "Khách đưa";

            this.txtKhachDua.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.txtKhachDua.Location = new System.Drawing.Point(160, 150);
            this.txtKhachDua.Size = new System.Drawing.Size(176, 24);
            this.txtKhachDua.Text = "0";
            this.txtKhachDua.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txtKhachDua.TextChanged += new System.EventHandler(this.txtKhachDua_TextChanged);

            this.lblTienThoiTitle.AutoSize = true;
            this.lblTienThoiTitle.Location = new System.Drawing.Point(12, 182);
            this.lblTienThoiTitle.Text = "Tiền thối";

            this.lblTienThoi.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblTienThoi.Location = new System.Drawing.Point(160, 182);
            this.lblTienThoi.Size = new System.Drawing.Size(176, 19);
            this.lblTienThoi.Text = "0";
            this.lblTienThoi.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            this.btnInHoaDon.BackColor = System.Drawing.Color.White;
            this.btnInHoaDon.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnInHoaDon.Location = new System.Drawing.Point(12, 210);
            this.btnInHoaDon.Size = new System.Drawing.Size(110, 34);
            this.btnInHoaDon.Text = "In hóa đơn";

            this.btnThanhToan.BackColor = System.Drawing.Color.FromArgb(26, 79, 139);
            this.btnThanhToan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnThanhToan.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnThanhToan.ForeColor = System.Drawing.Color.White;
            this.btnThanhToan.Location = new System.Drawing.Point(130, 210);
            this.btnThanhToan.Size = new System.Drawing.Size(206, 34);
            this.btnThanhToan.Text = "Thanh toán (F9)";
            this.btnThanhToan.UseVisualStyleBackColor = false;
            this.btnThanhToan.Click += new System.EventHandler(this.btnThanhToan_Click);

            // FrmBanHang
            this.BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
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

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblRoleBadge;
        private System.Windows.Forms.Panel pnlTopSearch;
        private System.Windows.Forms.Button btnScan;
        private System.Windows.Forms.TextBox txtTimSP;
        private System.Windows.Forms.Button btnThemSP;
        private System.Windows.Forms.DataGridView dgvGioHang;
        private System.Windows.Forms.Panel pnlKeDon;
        private System.Windows.Forms.CheckBox chkXacNhanKeDon;
        private System.Windows.Forms.Button btnHuyDon;
        private System.Windows.Forms.Button btnDonMoi;
        private System.Windows.Forms.Panel pnlKhachHang;
        private System.Windows.Forms.Label lblKHTitle;
        private System.Windows.Forms.Label lblSDTLabel;
        private System.Windows.Forms.TextBox txtSDTKH;
        private System.Windows.Forms.Button btnTimKH;
        private System.Windows.Forms.Button btnKhachMoi;
        private System.Windows.Forms.Label lblTenKH;
        private System.Windows.Forms.Panel pnlKhuyenMai;
        private System.Windows.Forms.Label lblKMTitle;
        private System.Windows.Forms.Label lblKMInfo;
        private System.Windows.Forms.Label lblVoucherLabel;
        private System.Windows.Forms.TextBox txtMaVoucher;
        private System.Windows.Forms.Button btnApDungVoucher;
        private System.Windows.Forms.Panel pnlThanhToan;
        private System.Windows.Forms.Label lblTTTitle;
        private System.Windows.Forms.Label lblTongTienHangTitle;
        private System.Windows.Forms.Label lblTongTienHang;
        private System.Windows.Forms.Label lblTienGiamTitle;
        private System.Windows.Forms.Label lblTienGiam;
        private System.Windows.Forms.Label lblKhachPhaiTraTitle;
        private System.Windows.Forms.Label lblKhachPhaiTra;
        private System.Windows.Forms.RadioButton rdoTienMat;
        private System.Windows.Forms.RadioButton rdoChuyenKhoan;
        private System.Windows.Forms.Label lblKhachDuaTitle;
        private System.Windows.Forms.TextBox txtKhachDua;
        private System.Windows.Forms.Label lblTienThoiTitle;
        private System.Windows.Forms.Label lblTienThoi;
        private System.Windows.Forms.Button btnInHoaDon;
        private System.Windows.Forms.Button btnThanhToan;
    }
}