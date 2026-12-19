using System;
using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    partial class FrmChinh
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlSidebar, pnlLogo;
        private Label lblLogoBox, lblBrand, lblSubBrand;
        private FlowLayoutPanel flpMenu;
        private Button btnMenuDoiMatKhau;
        private Button btnDangXuat;

        private Panel pnlHeader;
        private Label lblTieuDeTrang, lblNguoiDung;
        private PictureBox picAvatar;

        private StatusStrip statusStrip;
        private ToolStripStatusLabel tsslMayChu, tsslKhoangTrong, tsslThoiGian;
        private Timer tmrDongHo;

        private Panel pnlDesktop, pnlDashboard;

        // 4 thẻ KPI
        private TableLayoutPanel tlpKpi;
        private Panel cardDoanhThu, cardHoaDon, cardSapHetHang, cardSapHetHan;
        private Label lblDoanhThuTitle, lblDoanhThuVal, lblDoanhThuSub;
        private Label lblHoaDonTitle, lblHoaDonVal, lblHoaDonSub;
        private Label lblSapHetHangTitle, lblSapHetHangVal, lblSapHetHangSub;
        private Label lblSapHetHanTitle, lblSapHetHanVal, lblSapHetHanSub;

        // Khu vực dưới: Biểu đồ + Cảnh báo kho
        private TableLayoutPanel tlpBottom;
        private Panel pnlChartCard, pnlBieuDo, pnlCanhBaoCard;
        private Label lblChartTitle, lblChartNote, lblCanhBaoTitle;
        private DataGridView dgvCanhBaoKho;

        // Các nút menu (gắn Tag = MaCode trong bảng dbo.ChucNang)
        private Button btnMenuDashboard;
        private Button btnMenuBanHang, btnMenuHoaDon, btnMenuTraHang, btnMenuKhachHang;
        private Button btnMenuNhapKho, btnMenuTonKho, btnMenuXuatHuy, btnMenuNhaCungCap;
        private Button btnMenuSanPham, btnMenuDanhMuc, btnMenuKhuyenMai;
        private Button btnMenuNhanVien, btnMenuPhanQuyen, btnMenuBaoCao;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();

            this.pnlSidebar = new Panel();
            this.pnlLogo = new Panel();
            this.lblLogoBox = new Label();
            this.lblBrand = new Label();
            this.lblSubBrand = new Label();
            this.flpMenu = new FlowLayoutPanel();
            this.btnMenuDoiMatKhau = new Button();
            this.btnDangXuat = new Button();

            this.pnlHeader = new Panel();
            this.lblTieuDeTrang = new Label();
            this.lblNguoiDung = new Label();
            this.picAvatar = new PictureBox();

            this.statusStrip = new StatusStrip();
            this.tsslMayChu = new ToolStripStatusLabel();
            this.tsslKhoangTrong = new ToolStripStatusLabel();
            this.tsslThoiGian = new ToolStripStatusLabel();
            this.tmrDongHo = new Timer(this.components);

            this.pnlDesktop = new Panel();
            this.pnlDashboard = new Panel();
            this.tlpKpi = new TableLayoutPanel();
            this.tlpBottom = new TableLayoutPanel();
            this.pnlChartCard = new Panel();
            this.lblChartTitle = new Label();
            this.pnlBieuDo = new Panel();
            this.lblChartNote = new Label();
            this.pnlCanhBaoCard = new Panel();
            this.lblCanhBaoTitle = new Label();
            this.dgvCanhBaoKho = new DataGridView();

            this.SuspendLayout();

            // ================= FORM CHÍNH =================
            this.Text = "V-PHARMA - Hệ thống quản lý nhà thuốc";
            this.WindowState = FormWindowState.Maximized;
            this.MinimumSize = new Size(1200, 720);
            this.BackColor = ThemeManager.PageBackground;
            this.Font = ThemeManager.BodyFont;
            this.Load += new EventHandler(this.FrmChinh_Load);
            this.FormClosing += new FormClosingEventHandler(this.FrmChinh_FormClosing);

            // ================= SIDEBAR (TRÁI) =================
            this.pnlSidebar.Dock = DockStyle.Left;
            this.pnlSidebar.Width = 228;
            this.pnlSidebar.BackColor = ThemeManager.Surface;
            this.pnlSidebar.Padding = new Padding(0, 0, 1, 0);

            this.pnlLogo.Dock = DockStyle.Top;
            this.pnlLogo.Height = 68;

            this.lblLogoBox.Text = "V";
            this.lblLogoBox.Font = new Font("Segoe UI", 14F, FontStyle.Bold | FontStyle.Italic);
            this.lblLogoBox.ForeColor = Color.White;
            this.lblLogoBox.BackColor = ThemeManager.Primary;
            this.lblLogoBox.TextAlign = ContentAlignment.MiddleCenter;
            this.lblLogoBox.Size = new Size(34, 34);
            this.lblLogoBox.Location = new Point(16, 16);

            this.lblBrand.Text = "V-PHARMA";
            this.lblBrand.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            this.lblBrand.ForeColor = ThemeManager.Primary;
            this.lblBrand.AutoSize = true;
            this.lblBrand.Location = new Point(58, 13);

            this.lblSubBrand.Text = "Nhà thuốc V-Pharma";
            this.lblSubBrand.Font = ThemeManager.NoteFont;
            this.lblSubBrand.ForeColor = ThemeManager.TextMuted;
            this.lblSubBrand.AutoSize = true;
            this.lblSubBrand.Location = new Point(58, 35);

            this.pnlLogo.Controls.Add(this.lblLogoBox);
            this.pnlLogo.Controls.Add(this.lblBrand);
            this.pnlLogo.Controls.Add(this.lblSubBrand);

            // Nút Đổi mật khẩu nằm ngay trên Đăng xuất
            this.btnMenuDoiMatKhau.Dock = DockStyle.Bottom;
            this.btnMenuDoiMatKhau.Height = 40;
            this.btnMenuDoiMatKhau.Text = "Đổi mật khẩu";
            this.btnMenuDoiMatKhau.Tag = "DOI_MAT_KHAU";
            this.btnMenuDoiMatKhau.FlatStyle = FlatStyle.Flat;
            this.btnMenuDoiMatKhau.FlatAppearance.BorderSize = 0;
            this.btnMenuDoiMatKhau.FlatAppearance.MouseOverBackColor = ThemeManager.MenuHover;
            this.btnMenuDoiMatKhau.BackColor = ThemeManager.Surface;
            this.btnMenuDoiMatKhau.ForeColor = ThemeManager.TextMain;
            this.btnMenuDoiMatKhau.Font = ThemeManager.ButtonFont;
            this.btnMenuDoiMatKhau.TextAlign = ContentAlignment.MiddleLeft;
            this.btnMenuDoiMatKhau.Padding = new Padding(18, 0, 0, 0);
            this.btnMenuDoiMatKhau.Cursor = Cursors.Hand;
            this.btnMenuDoiMatKhau.Click += new EventHandler(this.BtnDoiMatKhau_Click);

            // Nút Đăng xuất ở sát đáy sidebar
            this.btnDangXuat.Dock = DockStyle.Bottom;
            this.btnDangXuat.Height = 44;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.FlatStyle = FlatStyle.Flat;
            this.btnDangXuat.FlatAppearance.BorderSize = 0;
            this.btnDangXuat.ForeColor = ThemeManager.Danger;
            this.btnDangXuat.Font = ThemeManager.ButtonFont;
            this.btnDangXuat.TextAlign = ContentAlignment.MiddleLeft;
            this.btnDangXuat.Padding = new Padding(18, 0, 0, 0);
            this.btnDangXuat.Cursor = Cursors.Hand;
            this.btnDangXuat.Click += new EventHandler(this.BtnDangXuat_Click);

            this.flpMenu.Dock = DockStyle.Fill;
            this.flpMenu.FlowDirection = FlowDirection.TopDown;
            this.flpMenu.WrapContents = false;
            this.flpMenu.AutoScroll = true;
            this.flpMenu.Padding = new Padding(0, 4, 0, 10);

            // Nhóm TỔNG QUAN chỉ còn Dashboard
            this.flpMenu.Controls.Add(TaoNhomMenu("TỔNG QUAN"));
            this.btnMenuDashboard = TaoNutMenu("Dashboard", "DASHBOARD", BtnMenuDashboard_Click);
            this.flpMenu.Controls.Add(this.btnMenuDashboard);

            this.flpMenu.Controls.Add(TaoNhomMenu("BÁN HÀNG"));
            this.btnMenuBanHang = TaoNutMenu("Bán hàng", "BAN_HANG", BtnMenuChucNang_Click);
            this.btnMenuHoaDon = TaoNutMenu("Hóa đơn", "HOA_DON", BtnMenuChucNang_Click);
            this.btnMenuTraHang = TaoNutMenu("Trả hàng", "TRA_HANG", BtnMenuChucNang_Click);
            this.btnMenuKhachHang = TaoNutMenu("Khách hàng", "KHACH_HANG", BtnMenuChucNang_Click);
            this.flpMenu.Controls.AddRange(new Control[] { btnMenuBanHang, btnMenuHoaDon, btnMenuTraHang, btnMenuKhachHang });

            this.flpMenu.Controls.Add(TaoNhomMenu("KHO"));
            this.btnMenuNhapKho = TaoNutMenu("Nhập kho", "NHAP_KHO", BtnMenuChucNang_Click);
            this.btnMenuTonKho = TaoNutMenu("Tồn kho", "TON_KHO", BtnMenuChucNang_Click);
            this.btnMenuXuatHuy = TaoNutMenu("Xuất hủy", "XUAT_HUY", BtnMenuChucNang_Click);
            this.btnMenuNhaCungCap = TaoNutMenu("Nhà cung cấp", "NHA_CUNG_CAP", BtnMenuChucNang_Click);
            this.flpMenu.Controls.AddRange(new Control[] { btnMenuNhapKho, btnMenuTonKho, btnMenuXuatHuy, btnMenuNhaCungCap });

            this.flpMenu.Controls.Add(TaoNhomMenu("DANH MỤC"));
            this.btnMenuSanPham = TaoNutMenu("Sản phẩm", "SP_TRA_CUU", BtnMenuChucNang_Click);
            this.btnMenuDanhMuc = TaoNutMenu("Danh mục", "DANH_MUC", BtnMenuChucNang_Click);
            this.btnMenuKhuyenMai = TaoNutMenu("Khuyến mãi", "KM_XEM", BtnMenuChucNang_Click);
            this.flpMenu.Controls.AddRange(new Control[] { btnMenuSanPham, btnMenuDanhMuc, btnMenuKhuyenMai });

            this.flpMenu.Controls.Add(TaoNhomMenu("QUẢN TRỊ"));
            this.btnMenuNhanVien = TaoNutMenu("Nhân viên", "NHAN_VIEN", BtnMenuChucNang_Click);
            this.btnMenuPhanQuyen = TaoNutMenu("Phân quyền", "PHAN_QUYEN", BtnMenuChucNang_Click);
            this.btnMenuBaoCao = TaoNutMenu("Báo cáo", "BAO_CAO", BtnMenuChucNang_Click);
            this.flpMenu.Controls.AddRange(new Control[] { btnMenuNhanVien, btnMenuPhanQuyen, btnMenuBaoCao });

            // Thứ tự Add để btnMenuDoiMatKhau nằm ngay trên btnDangXuat
            this.pnlSidebar.Controls.Add(this.flpMenu);
            this.pnlSidebar.Controls.Add(this.pnlLogo);
            this.pnlSidebar.Controls.Add(this.btnMenuDoiMatKhau);
            this.pnlSidebar.Controls.Add(this.btnDangXuat);

            // ================= HEADER (TRÊN) =================
            this.pnlHeader.Dock = DockStyle.Top;
            this.pnlHeader.Height = 60;
            this.pnlHeader.BackColor = ThemeManager.Surface;
            this.pnlHeader.Padding = new Padding(24, 10, 24, 10);

            this.lblTieuDeTrang.Text = "Tổng quan";
            this.lblTieuDeTrang.Font = ThemeManager.PageTitleFont;
            this.lblTieuDeTrang.ForeColor = ThemeManager.TextMain;
            this.lblTieuDeTrang.AutoSize = true;
            this.lblTieuDeTrang.Dock = DockStyle.Left;
            this.lblTieuDeTrang.Padding = new Padding(0, 6, 0, 0);

            this.picAvatar.Dock = DockStyle.Right;
            this.picAvatar.Width = 40;
            this.picAvatar.SizeMode = PictureBoxSizeMode.Zoom;
            this.picAvatar.Image = TaoAnhAvatarMacDinh();

            this.lblNguoiDung.Text = "Chủ nhà thuốc - Trần Thị Thu Hà";
            this.lblNguoiDung.Dock = DockStyle.Right;
            this.lblNguoiDung.AutoSize = true;
            this.lblNguoiDung.Padding = new Padding(0, 9, 12, 0);
            this.lblNguoiDung.ForeColor = ThemeManager.TextMuted;

            this.pnlHeader.Controls.Add(this.lblTieuDeTrang);
            this.pnlHeader.Controls.Add(this.lblNguoiDung);
            this.pnlHeader.Controls.Add(this.picAvatar);

            // ================= STATUS BAR (DƯỚI) =================
            this.statusStrip.BackColor = ThemeManager.Surface;
            this.statusStrip.SizingGrip = false;

            this.tsslMayChu.Text = @"Máy chủ: .\SQLEXPRESS · VPharmaDB";
            this.tsslMayChu.ForeColor = ThemeManager.TextMuted;
            this.tsslKhoangTrong.Spring = true;
            this.tsslThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
            this.tsslThoiGian.ForeColor = ThemeManager.TextMuted;

            this.statusStrip.Items.AddRange(new ToolStripItem[] {
                this.tsslMayChu, this.tsslKhoangTrong, this.tsslThoiGian
            });

            this.tmrDongHo.Interval = 30000;
            this.tmrDongHo.Tick += new EventHandler(this.TmrDongHo_Tick);
            this.tmrDongHo.Start();

            // ================= PNL DESKTOP & DASHBOARD =================
            this.pnlDesktop.Dock = DockStyle.Fill;
            this.pnlDesktop.BackColor = ThemeManager.PageBackground;
            this.pnlDesktop.Padding = new Padding(22);

            this.pnlDashboard.Dock = DockStyle.Fill;
            this.pnlDashboard.AutoScroll = true;

            // --- Hàng 1: 4 thẻ KPI ---
            this.tlpKpi.Dock = DockStyle.Top;
            this.tlpKpi.Height = 148;
            this.tlpKpi.ColumnCount = 4;
            this.tlpKpi.RowCount = 1;
            for (int i = 0; i < 4; i++)
                this.tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            this.tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.cardDoanhThu = TaoKpiCard("Doanh thu hôm nay", "0 đ", "Đang tải...",
                out this.lblDoanhThuTitle, out this.lblDoanhThuVal, out this.lblDoanhThuSub);

            this.cardHoaDon = TaoKpiCard("Hóa đơn hôm nay", "0", "0 khách mới",
                out this.lblHoaDonTitle, out this.lblHoaDonVal, out this.lblHoaDonSub);

            this.cardSapHetHang = TaoKpiCard("Sắp hết hàng", "0 sản phẩm", "Tồn ≤ mức tối thiểu",
                out this.lblSapHetHangTitle, out this.lblSapHetHangVal, out this.lblSapHetHangSub);
            GanSuKienClickChoCard(this.cardSapHetHang, this.CardSapHetHang_Click);

            this.cardSapHetHan = TaoKpiCard("Sắp hết hạn", "0 lô", "≤ 90 ngày",
                out this.lblSapHetHanTitle, out this.lblSapHetHanVal, out this.lblSapHetHanSub);
            GanSuKienClickChoCard(this.cardSapHetHan, this.CardSapHetHan_Click);

            this.tlpKpi.Controls.Add(this.cardDoanhThu, 0, 0);
            this.tlpKpi.Controls.Add(this.cardHoaDon, 1, 0);
            this.tlpKpi.Controls.Add(this.cardSapHetHang, 2, 0);
            this.tlpKpi.Controls.Add(this.cardSapHetHan, 3, 0);

            // --- Hàng 2: Biểu đồ 7 ngày + Cảnh báo kho ---
            this.tlpBottom.Dock = DockStyle.Top;
            this.tlpBottom.Height = 365;
            this.tlpBottom.Padding = new Padding(0, 14, 0, 0);
            this.tlpBottom.ColumnCount = 2;
            this.tlpBottom.RowCount = 1;
            this.tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            this.tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            this.tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            this.pnlChartCard.Dock = DockStyle.Fill;
            this.pnlChartCard.BackColor = ThemeManager.Surface;
            this.pnlChartCard.Margin = new Padding(0, 0, 10, 0);
            this.pnlChartCard.Padding = new Padding(18);
            this.pnlChartCard.BorderStyle = BorderStyle.FixedSingle;

            this.lblChartTitle.Text = "Doanh thu 7 ngày gần nhất";
            this.lblChartTitle.Font = ThemeManager.ButtonFont;
            this.lblChartTitle.ForeColor = ThemeManager.TextMain;
            this.lblChartTitle.Dock = DockStyle.Top;
            this.lblChartTitle.Height = 30;

            this.pnlBieuDo.Dock = DockStyle.Fill;
            this.pnlBieuDo.BackColor = ThemeManager.Surface;
            this.pnlBieuDo.Paint += new PaintEventHandler(this.PnlBieuDo_Paint);

            this.lblChartNote.Text = "Dữ liệu từ CSDL VPharmaDB (hóa đơn đã thanh toán).";
            this.lblChartNote.Font = ThemeManager.NoteFont;
            this.lblChartNote.ForeColor = ThemeManager.TextMuted;
            this.lblChartNote.Dock = DockStyle.Bottom;
            this.lblChartNote.Height = 22;

            this.pnlChartCard.Controls.Add(this.pnlBieuDo);
            this.pnlChartCard.Controls.Add(this.lblChartTitle);
            this.pnlChartCard.Controls.Add(this.lblChartNote);

            this.pnlCanhBaoCard.Dock = DockStyle.Fill;
            this.pnlCanhBaoCard.BackColor = ThemeManager.Surface;
            this.pnlCanhBaoCard.Margin = new Padding(10, 0, 0, 0);
            this.pnlCanhBaoCard.Padding = new Padding(18);
            this.pnlCanhBaoCard.BorderStyle = BorderStyle.FixedSingle;

            this.lblCanhBaoTitle.Text = "Cảnh báo kho (bấm vào dòng để xem tồn kho đã lọc)";
            this.lblCanhBaoTitle.Font = ThemeManager.ButtonFont;
            this.lblCanhBaoTitle.ForeColor = ThemeManager.TextMain;
            this.lblCanhBaoTitle.Dock = DockStyle.Top;
            this.lblCanhBaoTitle.Height = 30;

            CauHinhLuoiCanhBao();

            this.pnlCanhBaoCard.Controls.Add(this.dgvCanhBaoKho);
            this.pnlCanhBaoCard.Controls.Add(this.lblCanhBaoTitle);

            this.tlpBottom.Controls.Add(this.pnlChartCard, 0, 0);
            this.tlpBottom.Controls.Add(this.pnlCanhBaoCard, 1, 0);

            this.pnlDashboard.Controls.Add(this.tlpBottom);
            this.pnlDashboard.Controls.Add(this.tlpKpi);
            this.pnlDesktop.Controls.Add(this.pnlDashboard);

            this.Controls.Add(this.pnlDesktop);
            this.Controls.Add(this.pnlHeader);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.pnlSidebar);

            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private Label TaoNhomMenu(string tieuDe)
        {
            return new Label
            {
                Text = tieuDe,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = ThemeManager.TextMuted,
                Width = 210,
                Height = 24,
                Padding = new Padding(16, 6, 0, 0),
                Margin = new Padding(0, 4, 0, 0)
            };
        }

        private Button TaoNutMenu(string tenMenu, string maCode, EventHandler suKienClick)
        {
            var btn = new Button
            {
                Text = tenMenu,
                Tag = maCode
            };
            ThemeManager.StyleMenuButton(btn, false);
            btn.Dock = DockStyle.None;
            btn.Width = 224;
            btn.Height = 34;
            btn.Margin = new Padding(0);
            btn.Click += suKienClick;
            return btn;
        }

        private Panel TaoKpiCard(string tieuDe, string giaTriMacDinh, string chuThichMacDinh,
            out Label lblTitle, out Label lblVal, out Label lblSub)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 12, 0)
            };

            lblTitle = new Label
            {
                Text = tieuDe,
                Dock = DockStyle.Top,
                Height = 22
            };

            lblVal = new Label
            {
                Text = giaTriMacDinh,
                Dock = DockStyle.Top,
                Height = 44
            };

            ThemeManager.StyleKpiCard(card, lblTitle, lblVal);

            lblSub = new Label
            {
                Text = chuThichMacDinh,
                Dock = DockStyle.Bottom,
                Height = 24,
                Font = ThemeManager.StatusFont,
                BackColor = ThemeManager.HeaderBackground,
                ForeColor = ThemeManager.TextMuted,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 0, 0)
            };

            card.Controls.Add(lblSub);
            card.Controls.Add(lblVal);
            card.Controls.Add(lblTitle);
            return card;
        }

        private void GanSuKienClickChoCard(Panel card, EventHandler handler)
        {
            card.Cursor = Cursors.Hand;
            card.Click += handler;
            foreach (Control ctrl in card.Controls)
            {
                ctrl.Cursor = Cursors.Hand;
                ctrl.Click += handler;
            }
        }

        private Image TaoAnhAvatarMacDinh()
        {
            var bmp = new Bitmap(80, 80);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.FromArgb(180, 180, 180)); // Nền xám giống ảnh mẫu

                using (var brushTrang = new SolidBrush(Color.White))
                {
                    // Đầu tròn màu trắng
                    g.FillEllipse(brushTrang, 23, 14, 34, 34);
                    // Vai màu trắng
                    g.FillEllipse(brushTrang, 10, 50, 60, 48);
                }
            }
            return bmp;
        }

        private void CauHinhLuoiCanhBao()
        {
            this.dgvCanhBaoKho.Dock = DockStyle.Fill;
            this.dgvCanhBaoKho.AutoGenerateColumns = false;
            this.dgvCanhBaoKho.ReadOnly = true;
            ThemeManager.StyleGrid(this.dgvCanhBaoKho);
            this.dgvCanhBaoKho.Cursor = Cursors.Hand;

            this.dgvCanhBaoKho.CellFormatting += new DataGridViewCellFormattingEventHandler(this.DgvCanhBaoKho_CellFormatting);
            this.dgvCanhBaoKho.CellClick += new DataGridViewCellEventHandler(this.DgvCanhBaoKho_CellClick);

            this.dgvCanhBaoKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colSanPham", HeaderText = "Sản phẩm", DataPropertyName = "TenSanPham", FillWeight = 34 });
            this.dgvCanhBaoKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colLo", HeaderText = "Lô", DataPropertyName = "SoLo", FillWeight = 15 });
            this.dgvCanhBaoKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colHanDung", HeaderText = "Hạn dùng", DataPropertyName = "HanSuDung", FillWeight = 18 });
            this.dgvCanhBaoKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colTon", HeaderText = "Tồn", DataPropertyName = "SoLuongTon", FillWeight = 10 });
            this.dgvCanhBaoKho.Columns.Add(new DataGridViewTextBoxColumn { Name = "colCanhBao", HeaderText = "Cảnh báo", DataPropertyName = "TrangThaiCanhBao", FillWeight = 23 });
        }
    }
}