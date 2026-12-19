namespace VPharma.GUI
{
    partial class FrmChinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlSidebar = new System.Windows.Forms.Panel();
            this.flpMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.lblNhomTongQuan = new System.Windows.Forms.Label();
            this.btnMenuDashboard = new VPharma.GUI.VMenuButton();
            this.btnMenuDoiMatKhau = new VPharma.GUI.VMenuButton();
            this.lblNhomBanHang = new System.Windows.Forms.Label();
            this.btnMenuBanHang = new VPharma.GUI.VMenuButton();
            this.btnMenuHoaDon = new VPharma.GUI.VMenuButton();
            this.btnMenuTraHang = new VPharma.GUI.VMenuButton();
            this.btnMenuKhachHang = new VPharma.GUI.VMenuButton();
            this.lblNhomKho = new System.Windows.Forms.Label();
            this.btnMenuNhapKho = new VPharma.GUI.VMenuButton();
            this.btnMenuTonKho = new VPharma.GUI.VMenuButton();
            this.btnMenuXuatHuy = new VPharma.GUI.VMenuButton();
            this.btnMenuNhaCungCap = new VPharma.GUI.VMenuButton();
            this.lblNhomDanhMuc = new System.Windows.Forms.Label();
            this.btnMenuSanPham = new VPharma.GUI.VMenuButton();
            this.btnMenuDanhMuc = new VPharma.GUI.VMenuButton();
            this.btnMenuKhuyenMai = new VPharma.GUI.VMenuButton();
            this.lblNhomQuanTri = new System.Windows.Forms.Label();
            this.btnMenuNhanVien = new VPharma.GUI.VMenuButton();
            this.btnMenuPhanQuyen = new VPharma.GUI.VMenuButton();
            this.btnMenuBaoCao = new VPharma.GUI.VMenuButton();
            this.pnlLogo = new System.Windows.Forms.Panel();
            this.lblLogoBox = new System.Windows.Forms.Label();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblSubBrand = new System.Windows.Forms.Label();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTieuDeTrang = new VPharma.GUI.VTitle();
            this.lblNguoiDung = new System.Windows.Forms.Label();
            this.btnDoiMatKhau = new VPharma.GUI.VButton();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.tsslMayChu = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslKhoangTrong = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslThoiGian = new System.Windows.Forms.ToolStripStatusLabel();
            this.tmrDongHo = new System.Windows.Forms.Timer(this.components);
            this.pnlDesktop = new System.Windows.Forms.Panel();
            this.pnlDashboard = new System.Windows.Forms.Panel();
            this.tlpBottom = new System.Windows.Forms.TableLayoutPanel();
            this.pnlChartCard = new System.Windows.Forms.Panel();
            this.pnlBieuDo = new System.Windows.Forms.Panel();
            this.lblChartTitle = new System.Windows.Forms.Label();
            this.lblChartNote = new System.Windows.Forms.Label();
            this.pnlCanhBaoCard = new System.Windows.Forms.Panel();
            this.dgvCanhBaoKho = new VPharma.GUI.VGrid();
            this.colSanPham = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHanDung = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTon = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCanhBao = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblCanhBaoTitle = new System.Windows.Forms.Label();
            this.tlpKpi = new System.Windows.Forms.TableLayoutPanel();
            this.cardDoanhThu = new VPharma.GUI.VStatCard();
            this.cardHoaDon = new VPharma.GUI.VStatCard();
            this.cardSapHetHang = new VPharma.GUI.VStatCard();
            this.cardSapHetHan = new VPharma.GUI.VStatCard();
            this.pnlSidebar.SuspendLayout();
            this.flpMenu.SuspendLayout();
            this.pnlLogo.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.pnlDesktop.SuspendLayout();
            this.pnlDashboard.SuspendLayout();
            this.tlpBottom.SuspendLayout();
            this.pnlChartCard.SuspendLayout();
            this.pnlCanhBaoCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoKho)).BeginInit();
            this.tlpKpi.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlSidebar
            //
            this.pnlSidebar.BackColor = System.Drawing.Color.White;
            this.pnlSidebar.Controls.Add(this.flpMenu);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.btnDangXuat);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Padding = new System.Windows.Forms.Padding(0, 0, 1, 0);
            this.pnlSidebar.Size = new System.Drawing.Size(228, 681);
            //
            // flpMenu
            //
            this.flpMenu.AutoScroll = true;
            this.flpMenu.Controls.Add(this.lblNhomTongQuan);
            this.flpMenu.Controls.Add(this.btnMenuDashboard);
            this.flpMenu.Controls.Add(this.btnMenuDoiMatKhau);
            this.flpMenu.Controls.Add(this.lblNhomBanHang);
            this.flpMenu.Controls.Add(this.btnMenuBanHang);
            this.flpMenu.Controls.Add(this.btnMenuHoaDon);
            this.flpMenu.Controls.Add(this.btnMenuTraHang);
            this.flpMenu.Controls.Add(this.btnMenuKhachHang);
            this.flpMenu.Controls.Add(this.lblNhomKho);
            this.flpMenu.Controls.Add(this.btnMenuNhapKho);
            this.flpMenu.Controls.Add(this.btnMenuTonKho);
            this.flpMenu.Controls.Add(this.btnMenuXuatHuy);
            this.flpMenu.Controls.Add(this.btnMenuNhaCungCap);
            this.flpMenu.Controls.Add(this.lblNhomDanhMuc);
            this.flpMenu.Controls.Add(this.btnMenuSanPham);
            this.flpMenu.Controls.Add(this.btnMenuDanhMuc);
            this.flpMenu.Controls.Add(this.btnMenuKhuyenMai);
            this.flpMenu.Controls.Add(this.lblNhomQuanTri);
            this.flpMenu.Controls.Add(this.btnMenuNhanVien);
            this.flpMenu.Controls.Add(this.btnMenuPhanQuyen);
            this.flpMenu.Controls.Add(this.btnMenuBaoCao);
            this.flpMenu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpMenu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpMenu.Name = "flpMenu";
            this.flpMenu.Padding = new System.Windows.Forms.Padding(0, 4, 0, 10);
            this.flpMenu.Size = new System.Drawing.Size(227, 569);
            this.flpMenu.WrapContents = false;
            //
            // lblNhomTongQuan
            //
            this.lblNhomTongQuan.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNhomTongQuan.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhomTongQuan.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblNhomTongQuan.Name = "lblNhomTongQuan";
            this.lblNhomTongQuan.Padding = new System.Windows.Forms.Padding(16, 6, 0, 0);
            this.lblNhomTongQuan.Size = new System.Drawing.Size(210, 24);
            this.lblNhomTongQuan.Text = "TỔNG QUAN";
            //
            // btnMenuDashboard
            //
            this.btnMenuDashboard.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuDashboard.Name = "btnMenuDashboard";
            this.btnMenuDashboard.Size = new System.Drawing.Size(224, 34);
            this.btnMenuDashboard.Tag = "DASHBOARD";
            this.btnMenuDashboard.Text = "Dashboard";
            this.btnMenuDashboard.Click += new System.EventHandler(this.BtnMenuDashboard_Click);
            //
            // btnMenuDoiMatKhau
            //
            this.btnMenuDoiMatKhau.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuDoiMatKhau.Name = "btnMenuDoiMatKhau";
            this.btnMenuDoiMatKhau.Size = new System.Drawing.Size(224, 34);
            this.btnMenuDoiMatKhau.Tag = "DOI_MAT_KHAU";
            this.btnMenuDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnMenuDoiMatKhau.Click += new System.EventHandler(this.BtnDoiMatKhau_Click);
            //
            // lblNhomBanHang
            //
            this.lblNhomBanHang.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNhomBanHang.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhomBanHang.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblNhomBanHang.Name = "lblNhomBanHang";
            this.lblNhomBanHang.Padding = new System.Windows.Forms.Padding(16, 6, 0, 0);
            this.lblNhomBanHang.Size = new System.Drawing.Size(210, 24);
            this.lblNhomBanHang.Text = "BÁN HÀNG";
            //
            // btnMenuBanHang
            //
            this.btnMenuBanHang.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuBanHang.Name = "btnMenuBanHang";
            this.btnMenuBanHang.Size = new System.Drawing.Size(224, 34);
            this.btnMenuBanHang.Tag = "BAN_HANG";
            this.btnMenuBanHang.Text = "Bán hàng";
            this.btnMenuBanHang.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuHoaDon
            //
            this.btnMenuHoaDon.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuHoaDon.Name = "btnMenuHoaDon";
            this.btnMenuHoaDon.Size = new System.Drawing.Size(224, 34);
            this.btnMenuHoaDon.Tag = "HOA_DON";
            this.btnMenuHoaDon.Text = "Hóa đơn";
            this.btnMenuHoaDon.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuTraHang
            //
            this.btnMenuTraHang.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuTraHang.Name = "btnMenuTraHang";
            this.btnMenuTraHang.Size = new System.Drawing.Size(224, 34);
            this.btnMenuTraHang.Tag = "TRA_HANG";
            this.btnMenuTraHang.Text = "Trả hàng";
            this.btnMenuTraHang.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuKhachHang
            //
            this.btnMenuKhachHang.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuKhachHang.Name = "btnMenuKhachHang";
            this.btnMenuKhachHang.Size = new System.Drawing.Size(224, 34);
            this.btnMenuKhachHang.Tag = "KHACH_HANG";
            this.btnMenuKhachHang.Text = "Khách hàng";
            this.btnMenuKhachHang.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // lblNhomKho
            //
            this.lblNhomKho.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNhomKho.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhomKho.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblNhomKho.Name = "lblNhomKho";
            this.lblNhomKho.Padding = new System.Windows.Forms.Padding(16, 6, 0, 0);
            this.lblNhomKho.Size = new System.Drawing.Size(210, 24);
            this.lblNhomKho.Text = "KHO";
            //
            // btnMenuNhapKho
            //
            this.btnMenuNhapKho.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuNhapKho.Name = "btnMenuNhapKho";
            this.btnMenuNhapKho.Size = new System.Drawing.Size(224, 34);
            this.btnMenuNhapKho.Tag = "NHAP_KHO";
            this.btnMenuNhapKho.Text = "Nhập kho";
            this.btnMenuNhapKho.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuTonKho
            //
            this.btnMenuTonKho.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuTonKho.Name = "btnMenuTonKho";
            this.btnMenuTonKho.Size = new System.Drawing.Size(224, 34);
            this.btnMenuTonKho.Tag = "TON_KHO";
            this.btnMenuTonKho.Text = "Tồn kho";
            this.btnMenuTonKho.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuXuatHuy
            //
            this.btnMenuXuatHuy.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuXuatHuy.Name = "btnMenuXuatHuy";
            this.btnMenuXuatHuy.Size = new System.Drawing.Size(224, 34);
            this.btnMenuXuatHuy.Tag = "XUAT_HUY";
            this.btnMenuXuatHuy.Text = "Xuất hủy";
            this.btnMenuXuatHuy.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuNhaCungCap
            //
            this.btnMenuNhaCungCap.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuNhaCungCap.Name = "btnMenuNhaCungCap";
            this.btnMenuNhaCungCap.Size = new System.Drawing.Size(224, 34);
            this.btnMenuNhaCungCap.Tag = "NHA_CUNG_CAP";
            this.btnMenuNhaCungCap.Text = "Nhà cung cấp";
            this.btnMenuNhaCungCap.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // lblNhomDanhMuc
            //
            this.lblNhomDanhMuc.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNhomDanhMuc.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhomDanhMuc.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblNhomDanhMuc.Name = "lblNhomDanhMuc";
            this.lblNhomDanhMuc.Padding = new System.Windows.Forms.Padding(16, 6, 0, 0);
            this.lblNhomDanhMuc.Size = new System.Drawing.Size(210, 24);
            this.lblNhomDanhMuc.Text = "DANH MỤC";
            //
            // btnMenuSanPham
            //
            this.btnMenuSanPham.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuSanPham.Name = "btnMenuSanPham";
            this.btnMenuSanPham.Size = new System.Drawing.Size(224, 34);
            this.btnMenuSanPham.Tag = "SP_TRA_CUU";
            this.btnMenuSanPham.Text = "Sản phẩm";
            this.btnMenuSanPham.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuDanhMuc
            //
            this.btnMenuDanhMuc.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuDanhMuc.Name = "btnMenuDanhMuc";
            this.btnMenuDanhMuc.Size = new System.Drawing.Size(224, 34);
            this.btnMenuDanhMuc.Tag = "DANH_MUC";
            this.btnMenuDanhMuc.Text = "Danh mục";
            this.btnMenuDanhMuc.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuKhuyenMai
            //
            this.btnMenuKhuyenMai.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuKhuyenMai.Name = "btnMenuKhuyenMai";
            this.btnMenuKhuyenMai.Size = new System.Drawing.Size(224, 34);
            this.btnMenuKhuyenMai.Tag = "KM_XEM";
            this.btnMenuKhuyenMai.Text = "Khuyến mãi";
            this.btnMenuKhuyenMai.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // lblNhomQuanTri
            //
            this.lblNhomQuanTri.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblNhomQuanTri.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNhomQuanTri.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
            this.lblNhomQuanTri.Name = "lblNhomQuanTri";
            this.lblNhomQuanTri.Padding = new System.Windows.Forms.Padding(16, 6, 0, 0);
            this.lblNhomQuanTri.Size = new System.Drawing.Size(210, 24);
            this.lblNhomQuanTri.Text = "QUẢN TRỊ";
            //
            // btnMenuNhanVien
            //
            this.btnMenuNhanVien.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuNhanVien.Name = "btnMenuNhanVien";
            this.btnMenuNhanVien.Size = new System.Drawing.Size(224, 34);
            this.btnMenuNhanVien.Tag = "NHAN_VIEN";
            this.btnMenuNhanVien.Text = "Nhân viên";
            this.btnMenuNhanVien.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuPhanQuyen
            //
            this.btnMenuPhanQuyen.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuPhanQuyen.Name = "btnMenuPhanQuyen";
            this.btnMenuPhanQuyen.Size = new System.Drawing.Size(224, 34);
            this.btnMenuPhanQuyen.Tag = "PHAN_QUYEN";
            this.btnMenuPhanQuyen.Text = "Phân quyền";
            this.btnMenuPhanQuyen.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // btnMenuBaoCao
            //
            this.btnMenuBaoCao.Margin = new System.Windows.Forms.Padding(0);
            this.btnMenuBaoCao.Name = "btnMenuBaoCao";
            this.btnMenuBaoCao.Size = new System.Drawing.Size(224, 34);
            this.btnMenuBaoCao.Tag = "BAO_CAO";
            this.btnMenuBaoCao.Text = "Báo cáo";
            this.btnMenuBaoCao.Click += new System.EventHandler(this.BtnMenuChucNang_Click);
            //
            // pnlLogo
            //
            this.pnlLogo.Controls.Add(this.lblLogoBox);
            this.pnlLogo.Controls.Add(this.lblBrand);
            this.pnlLogo.Controls.Add(this.lblSubBrand);
            this.pnlLogo.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlLogo.Name = "pnlLogo";
            this.pnlLogo.Size = new System.Drawing.Size(227, 68);
            //
            // lblLogoBox
            //
            this.lblLogoBox.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(81)))), ((int)(((byte)(163)))));
            this.lblLogoBox.Font = new System.Drawing.Font("Segoe UI", 14F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))));
            this.lblLogoBox.ForeColor = System.Drawing.Color.White;
            this.lblLogoBox.Location = new System.Drawing.Point(16, 16);
            this.lblLogoBox.Name = "lblLogoBox";
            this.lblLogoBox.Size = new System.Drawing.Size(34, 34);
            this.lblLogoBox.Text = "V";
            this.lblLogoBox.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblBrand
            //
            this.lblBrand.AutoSize = true;
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(81)))), ((int)(((byte)(163)))));
            this.lblBrand.Location = new System.Drawing.Point(58, 13);
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Text = "V-PHARMA";
            //
            // lblSubBrand
            //
            this.lblSubBrand.AutoSize = true;
            this.lblSubBrand.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubBrand.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblSubBrand.Location = new System.Drawing.Point(58, 35);
            this.lblSubBrand.Name = "lblSubBrand";
            this.lblSubBrand.Text = "Nhà thuốc V-Pharma";
            //
            // btnDangXuat
            //
            this.btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangXuat.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.btnDangXuat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(30)))), ((int)(((byte)(30)))));
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Padding = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.btnDangXuat.Size = new System.Drawing.Size(227, 44);
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDangXuat.Click += new System.EventHandler(this.BtnDangXuat_Click);
            //
            // pnlHeader
            //
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblTieuDeTrang);
            this.pnlHeader.Controls.Add(this.lblNguoiDung);
            this.pnlHeader.Controls.Add(this.btnDoiMatKhau);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Padding = new System.Windows.Forms.Padding(24, 10, 24, 10);
            this.pnlHeader.Size = new System.Drawing.Size(956, 60);
            //
            // lblTieuDeTrang
            //
            this.lblTieuDeTrang.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblTieuDeTrang.Name = "lblTieuDeTrang";
            this.lblTieuDeTrang.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
            this.lblTieuDeTrang.Text = "Tổng quan";
            //
            // lblNguoiDung
            //
            this.lblNguoiDung.AutoSize = true;
            this.lblNguoiDung.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblNguoiDung.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblNguoiDung.Name = "lblNguoiDung";
            this.lblNguoiDung.Padding = new System.Windows.Forms.Padding(0, 9, 16, 0);
            this.lblNguoiDung.Text = "Trần Thị Thu Hà - Chủ nhà thuốc";
            //
            // btnDoiMatKhau
            //
            this.btnDoiMatKhau.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnDoiMatKhau.Name = "btnDoiMatKhau";
            this.btnDoiMatKhau.Size = new System.Drawing.Size(150, 40);
            this.btnDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnDoiMatKhau.Click += new System.EventHandler(this.BtnDoiMatKhau_Click);
            //
            // statusStrip
            //
            this.statusStrip.BackColor = System.Drawing.Color.White;
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslMayChu,
            this.tsslKhoangTrong,
            this.tsslThoiGian});
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.SizingGrip = false;
            //
            // tsslMayChu
            //
            this.tsslMayChu.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.tsslMayChu.Name = "tsslMayChu";
            this.tsslMayChu.Text = "Máy chủ: .\\SQLEXPRESS · VPharmaDB";
            //
            // tsslKhoangTrong
            //
            this.tsslKhoangTrong.Name = "tsslKhoangTrong";
            this.tsslKhoangTrong.Spring = true;
            //
            // tsslThoiGian
            //
            this.tsslThoiGian.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.tsslThoiGian.Name = "tsslThoiGian";
            this.tsslThoiGian.Text = "dd/MM/yyyy HH:mm";
            //
            // tmrDongHo
            //
            this.tmrDongHo.Enabled = true;
            this.tmrDongHo.Interval = 30000;
            this.tmrDongHo.Tick += new System.EventHandler(this.TmrDongHo_Tick);
            //
            // pnlDesktop
            //
            this.pnlDesktop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.pnlDesktop.Controls.Add(this.pnlDashboard);
            this.pnlDesktop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDesktop.Name = "pnlDesktop";
            this.pnlDesktop.Padding = new System.Windows.Forms.Padding(22);
            //
            // pnlDashboard
            //
            this.pnlDashboard.AutoScroll = true;
            this.pnlDashboard.Controls.Add(this.tlpBottom);
            this.pnlDashboard.Controls.Add(this.tlpKpi);
            this.pnlDashboard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlDashboard.Name = "pnlDashboard";
            //
            // tlpBottom
            //
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.tlpBottom.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.tlpBottom.Controls.Add(this.pnlChartCard, 0, 0);
            this.tlpBottom.Controls.Add(this.pnlCanhBaoCard, 1, 0);
            this.tlpBottom.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpBottom.Name = "tlpBottom";
            this.tlpBottom.Padding = new System.Windows.Forms.Padding(0, 14, 0, 0);
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpBottom.Size = new System.Drawing.Size(912, 365);
            //
            // pnlChartCard
            //
            this.pnlChartCard.BackColor = System.Drawing.Color.White;
            this.pnlChartCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlChartCard.Controls.Add(this.pnlBieuDo);
            this.pnlChartCard.Controls.Add(this.lblChartTitle);
            this.pnlChartCard.Controls.Add(this.lblChartNote);
            this.pnlChartCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlChartCard.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.pnlChartCard.Name = "pnlChartCard";
            this.pnlChartCard.Padding = new System.Windows.Forms.Padding(18);
            //
            // pnlBieuDo
            //
            this.pnlBieuDo.BackColor = System.Drawing.Color.White;
            this.pnlBieuDo.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBieuDo.Name = "pnlBieuDo";
            this.pnlBieuDo.Paint += new System.Windows.Forms.PaintEventHandler(this.PnlBieuDo_Paint);
            //
            // lblChartTitle
            //
            this.lblChartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblChartTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblChartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(101)))));
            this.lblChartTitle.Name = "lblChartTitle";
            this.lblChartTitle.Size = new System.Drawing.Size(100, 30);
            this.lblChartTitle.Text = "Doanh thu 7 ngày gần nhất";
            //
            // lblChartNote
            //
            this.lblChartNote.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblChartNote.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblChartNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblChartNote.Name = "lblChartNote";
            this.lblChartNote.Size = new System.Drawing.Size(100, 22);
            this.lblChartNote.Text = "Dữ liệu từ CSDL VPharmaDB (hóa đơn đã thanh toán).";
            //
            // pnlCanhBaoCard
            //
            this.pnlCanhBaoCard.BackColor = System.Drawing.Color.White;
            this.pnlCanhBaoCard.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlCanhBaoCard.Controls.Add(this.dgvCanhBaoKho);
            this.pnlCanhBaoCard.Controls.Add(this.lblCanhBaoTitle);
            this.pnlCanhBaoCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCanhBaoCard.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnlCanhBaoCard.Name = "pnlCanhBaoCard";
            this.pnlCanhBaoCard.Padding = new System.Windows.Forms.Padding(18);
            //
            // dgvCanhBaoKho
            //
            this.dgvCanhBaoKho.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colSanPham,
            this.colLo,
            this.colHanDung,
            this.colTon,
            this.colCanhBao});
            this.dgvCanhBaoKho.Cursor = System.Windows.Forms.Cursors.Hand;
            this.dgvCanhBaoKho.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCanhBaoKho.Name = "dgvCanhBaoKho";
            this.dgvCanhBaoKho.ReadOnly = true;
            this.dgvCanhBaoKho.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCanhBaoKho_CellClick);
            this.dgvCanhBaoKho.CellFormatting += new System.Windows.Forms.DataGridViewCellFormattingEventHandler(this.DgvCanhBaoKho_CellFormatting);
            //
            // colSanPham
            //
            this.colSanPham.DataPropertyName = "TenSanPham";
            this.colSanPham.FillWeight = 34F;
            this.colSanPham.HeaderText = "Sản phẩm";
            this.colSanPham.Name = "colSanPham";
            this.colSanPham.ReadOnly = true;
            //
            // colLo
            //
            this.colLo.DataPropertyName = "SoLo";
            this.colLo.FillWeight = 15F;
            this.colLo.HeaderText = "Lô";
            this.colLo.Name = "colLo";
            this.colLo.ReadOnly = true;
            //
            // colHanDung
            //
            this.colHanDung.DataPropertyName = "HanSuDung";
            this.colHanDung.FillWeight = 18F;
            this.colHanDung.HeaderText = "Hạn dùng";
            this.colHanDung.Name = "colHanDung";
            this.colHanDung.ReadOnly = true;
            //
            // colTon
            //
            this.colTon.DataPropertyName = "SoLuongTon";
            this.colTon.FillWeight = 10F;
            this.colTon.HeaderText = "Tồn";
            this.colTon.Name = "colTon";
            this.colTon.ReadOnly = true;
            //
            // colCanhBao
            //
            this.colCanhBao.DataPropertyName = "TrangThaiCanhBao";
            this.colCanhBao.FillWeight = 23F;
            this.colCanhBao.HeaderText = "Cảnh báo";
            this.colCanhBao.Name = "colCanhBao";
            this.colCanhBao.ReadOnly = true;
            //
            // lblCanhBaoTitle
            //
            this.lblCanhBaoTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCanhBaoTitle.Font = new System.Drawing.Font("Segoe UI Semibold", 10F);
            this.lblCanhBaoTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(59)))), ((int)(((byte)(101)))));
            this.lblCanhBaoTitle.Name = "lblCanhBaoTitle";
            this.lblCanhBaoTitle.Size = new System.Drawing.Size(100, 30);
            this.lblCanhBaoTitle.Text = "Cảnh báo kho (bấm vào dòng để xem tồn kho đã lọc)";
            //
            // tlpKpi
            //
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tlpKpi.Controls.Add(this.cardDoanhThu, 0, 0);
            this.tlpKpi.Controls.Add(this.cardHoaDon, 1, 0);
            this.tlpKpi.Controls.Add(this.cardSapHetHang, 2, 0);
            this.tlpKpi.Controls.Add(this.cardSapHetHan, 3, 0);
            this.tlpKpi.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpKpi.Name = "tlpKpi";
            this.tlpKpi.RowCount = 1;
            this.tlpKpi.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpKpi.Size = new System.Drawing.Size(912, 148);
            //
            // cardDoanhThu
            //
            this.cardDoanhThu.ChuThich = "Đang tải...";
            this.cardDoanhThu.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDoanhThu.GiaTri = "0 đ";
            this.cardDoanhThu.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardDoanhThu.Name = "cardDoanhThu";
            this.cardDoanhThu.TieuDe = "Doanh thu hôm nay";
            //
            // cardHoaDon
            //
            this.cardHoaDon.ChuThich = "0 khách mới";
            this.cardHoaDon.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardHoaDon.GiaTri = "0";
            this.cardHoaDon.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardHoaDon.Name = "cardHoaDon";
            this.cardHoaDon.TieuDe = "Hóa đơn hôm nay";
            //
            // cardSapHetHang
            //
            this.cardSapHetHang.ChuThich = "Tồn ≤ mức tối thiểu";
            this.cardSapHetHang.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSapHetHang.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSapHetHang.GiaTri = "0 sản phẩm";
            this.cardSapHetHang.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardSapHetHang.Name = "cardSapHetHang";
            this.cardSapHetHang.TieuDe = "Sắp hết hàng";
            this.cardSapHetHang.Click += new System.EventHandler(this.CardSapHetHang_Click);
            //
            // cardSapHetHan
            //
            this.cardSapHetHan.ChuThich = "≤ 90 ngày";
            this.cardSapHetHan.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSapHetHan.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardSapHetHan.GiaTri = "0 lô";
            this.cardSapHetHan.Margin = new System.Windows.Forms.Padding(0, 0, 12, 0);
            this.cardSapHetHan.Name = "cardSapHetHan";
            this.cardSapHetHan.TieuDe = "Sắp hết hạn";
            this.cardSapHetHan.Click += new System.EventHandler(this.CardSapHetHan_Click);
            //
            // FrmChinh
            //
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(249)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1184, 681);
            this.Controls.Add(this.pnlDesktop);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlSidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.MinimumSize = new System.Drawing.Size(1200, 720);
            this.Name = "FrmChinh";
            this.Text = "V-PHARMA - Hệ thống quản lý nhà thuốc";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmChinh_FormClosing);
            this.Load += new System.EventHandler(this.FrmChinh_Load);
            this.pnlSidebar.ResumeLayout(false);
            this.flpMenu.ResumeLayout(false);
            this.pnlLogo.ResumeLayout(false);
            this.pnlLogo.PerformLayout();
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.pnlDesktop.ResumeLayout(false);
            this.pnlDashboard.ResumeLayout(false);
            this.tlpBottom.ResumeLayout(false);
            this.pnlChartCard.ResumeLayout(false);
            this.pnlCanhBaoCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCanhBaoKho)).EndInit();
            this.tlpKpi.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Panel pnlSidebar;
        private System.Windows.Forms.FlowLayoutPanel flpMenu;
        private System.Windows.Forms.Label lblNhomTongQuan;
        private VPharma.GUI.VMenuButton btnMenuDashboard;
        private VPharma.GUI.VMenuButton btnMenuDoiMatKhau;
        private System.Windows.Forms.Label lblNhomBanHang;
        private VPharma.GUI.VMenuButton btnMenuBanHang;
        private VPharma.GUI.VMenuButton btnMenuHoaDon;
        private VPharma.GUI.VMenuButton btnMenuTraHang;
        private VPharma.GUI.VMenuButton btnMenuKhachHang;
        private System.Windows.Forms.Label lblNhomKho;
        private VPharma.GUI.VMenuButton btnMenuNhapKho;
        private VPharma.GUI.VMenuButton btnMenuTonKho;
        private VPharma.GUI.VMenuButton btnMenuXuatHuy;
        private VPharma.GUI.VMenuButton btnMenuNhaCungCap;
        private System.Windows.Forms.Label lblNhomDanhMuc;
        private VPharma.GUI.VMenuButton btnMenuSanPham;
        private VPharma.GUI.VMenuButton btnMenuDanhMuc;
        private VPharma.GUI.VMenuButton btnMenuKhuyenMai;
        private System.Windows.Forms.Label lblNhomQuanTri;
        private VPharma.GUI.VMenuButton btnMenuNhanVien;
        private VPharma.GUI.VMenuButton btnMenuPhanQuyen;
        private VPharma.GUI.VMenuButton btnMenuBaoCao;
        private System.Windows.Forms.Panel pnlLogo;
        private System.Windows.Forms.Label lblLogoBox;
        private System.Windows.Forms.Label lblBrand;
        private System.Windows.Forms.Label lblSubBrand;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Panel pnlHeader;
        private VPharma.GUI.VTitle lblTieuDeTrang;
        private System.Windows.Forms.Label lblNguoiDung;
        private VPharma.GUI.VButton btnDoiMatKhau;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel tsslMayChu;
        private System.Windows.Forms.ToolStripStatusLabel tsslKhoangTrong;
        private System.Windows.Forms.ToolStripStatusLabel tsslThoiGian;
        private System.Windows.Forms.Timer tmrDongHo;
        private System.Windows.Forms.Panel pnlDesktop;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.TableLayoutPanel tlpBottom;
        private System.Windows.Forms.Panel pnlChartCard;
        private System.Windows.Forms.Panel pnlBieuDo;
        private System.Windows.Forms.Label lblChartTitle;
        private System.Windows.Forms.Label lblChartNote;
        private System.Windows.Forms.Panel pnlCanhBaoCard;
        private VPharma.GUI.VGrid dgvCanhBaoKho;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSanPham;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHanDung;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTon;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCanhBao;
        private System.Windows.Forms.Label lblCanhBaoTitle;
        private System.Windows.Forms.TableLayoutPanel tlpKpi;
        private VPharma.GUI.VStatCard cardDoanhThu;
        private VPharma.GUI.VStatCard cardHoaDon;
        private VPharma.GUI.VStatCard cardSapHetHang;
        private VPharma.GUI.VStatCard cardSapHetHan;
    }
}
