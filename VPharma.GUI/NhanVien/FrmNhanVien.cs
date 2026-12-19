using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using VPharma.BLL.NhanVien;
using VPharma.DTO.NhanVien;


namespace VPharma.GUI.NhanVien
{
    public partial class FrmNhanVien : ModuleFormBase
    {
        private readonly NhanVienBLL _bll = new NhanVienBLL();
        private int _maNhanVienDangChon = 0;

        // Tạm lưu mã NV đang đăng nhập (khi tích hợp FrmDangNhap thì lấy từ Session)
        private int _maNhanVienDangDangNhap = 1;

        // Controls Tab 1 - Danh sách nhân viên
        private TabControl _tabControl;
        private TextBox _txtTuKhoa, _txtHoTen, _txtSDT, _txtEmail, _txtDiaChi, _txtTenDN, _txtMatKhau;
        private ComboBox _cboLocVaiTro, _cboLocTrangThai, _cboGioiTinh, _cboVaiTro, _cboTrangThai;
        private DateTimePicker _dtpNgaySinh, _dtpNgayVaoLam;
        private DataGridView _dgvNhanVien;
        private Button _btnTim, _btnLamMoi, _btnThem, _btnSua, _btnKhoaMo;

        // Controls Tab 2 - Doanh số
        private DateTimePicker _dtpTuNgay, _dtpDenNgay;
        private Button _btnXemDoanhSo;
        private DataGridView _dgvDoanhSo;

        public FrmNhanVien()
        {
            InitializeComponent();
            KhoiTaoGiaoDien();
            LoadDanhMuc();
            LoadDanhSachNhanVien();
            ApplyTheme();
        }

        protected override void ApplyTheme()
        {
            base.ApplyTheme();
            ThemeManager.StyleButton(_btnThem, ThemeManager.ButtonKind.Primary);
            ThemeManager.StyleButton(_btnSua, ThemeManager.ButtonKind.Secondary);
            ThemeManager.StyleButton(_btnKhoaMo, ThemeManager.ButtonKind.Danger);
            ThemeManager.StyleButton(_btnTim, ThemeManager.ButtonKind.Primary);
            ThemeManager.StyleButton(_btnLamMoi, ThemeManager.ButtonKind.Secondary);
            ThemeManager.StyleButton(_btnXemDoanhSo, ThemeManager.ButtonKind.Primary);
        }

        private void KhoiTaoGiaoDien()
        {
            Text = "Quản lý Nhân viên";
            Size = new Size(1100, 680);

            _tabControl = new TabControl { Dock = DockStyle.Fill };
            var tabDanhSach = new TabPage("Danh sách nhân viên");
            var tabDoanhSo = new TabPage("Doanh số nhân viên");
            _tabControl.TabPages.Add(tabDanhSach);
            _tabControl.TabPages.Add(tabDoanhSo);
            Controls.Add(_tabControl);

            // --- TAB 1: DANH SÁCH & THÔNG TIN ---
            var pnlTop = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(8) };
            _txtTuKhoa = new TextBox { Location = new Point(10, 12), Width = 200 };
            _cboLocVaiTro = new ComboBox { Location = new Point(220, 12), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboLocTrangThai = new ComboBox { Location = new Point(390, 12), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboLocTrangThai.Items.AddRange(new object[] { "Tất cả", "Hoạt động", "Khóa", "Nghỉ việc" });
            _cboLocTrangThai.SelectedIndex = 0;

            _btnTim = new Button { Text = "Tìm kiếm", Location = new Point(535, 10), Width = 95, Height = 28 };
            _btnTim.Click += (s, e) => LoadDanhSachNhanVien();
            pnlTop.Controls.AddRange(new Control[] { _txtTuKhoa, _cboLocVaiTro, _cboLocTrangThai, _btnTim });

            var pnlInput = new Panel { Dock = DockStyle.Top, Height = 155, Padding = new Padding(8) };
            int y1 = 10, y2 = 45, y3 = 80, y4 = 115;

            pnlInput.Controls.Add(new Label { Text = "Họ tên:", Location = new Point(10, y1 + 4), AutoSize = true });
            _txtHoTen = new TextBox { Location = new Point(90, y1), Width = 180 };

            pnlInput.Controls.Add(new Label { Text = "Ngày sinh:", Location = new Point(285, y1 + 4), AutoSize = true });
            _dtpNgaySinh = new DateTimePicker { Location = new Point(365, y1), Width = 130, Format = DateTimePickerFormat.Short };

            pnlInput.Controls.Add(new Label { Text = "Giới tính:", Location = new Point(510, y1 + 4), AutoSize = true });
            _cboGioiTinh = new ComboBox { Location = new Point(580, y1), Width = 90, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboGioiTinh.Items.AddRange(new object[] { "Nam", "Nữ" });
            _cboGioiTinh.SelectedIndex = 0;

            pnlInput.Controls.Add(new Label { Text = "SĐT:", Location = new Point(10, y2 + 4), AutoSize = true });
            _txtSDT = new TextBox { Location = new Point(90, y2), Width = 180 };

            pnlInput.Controls.Add(new Label { Text = "Email:", Location = new Point(285, y2 + 4), AutoSize = true });
            _txtEmail = new TextBox { Location = new Point(365, y2), Width = 180 };

            pnlInput.Controls.Add(new Label { Text = "Vào làm:", Location = new Point(560, y2 + 4), AutoSize = true });
            _dtpNgayVaoLam = new DateTimePicker { Location = new Point(625, y2), Width = 130, Format = DateTimePickerFormat.Short };

            pnlInput.Controls.Add(new Label { Text = "Địa chỉ:", Location = new Point(10, y3 + 4), AutoSize = true });
            _txtDiaChi = new TextBox { Location = new Point(90, y3), Width = 180 };

            pnlInput.Controls.Add(new Label { Text = "Tên ĐN:", Location = new Point(285, y3 + 4), AutoSize = true });
            _txtTenDN = new TextBox { Location = new Point(365, y3), Width = 130 };

            pnlInput.Controls.Add(new Label { Text = "Mật khẩu:", Location = new Point(510, y3 + 4), AutoSize = true });
            _txtMatKhau = new TextBox { Location = new Point(580, y3), Width = 130, UseSystemPasswordChar = true };

            pnlInput.Controls.Add(new Label { Text = "Vai trò:", Location = new Point(10, y4 + 4), AutoSize = true });
            _cboVaiTro = new ComboBox { Location = new Point(90, y4), Width = 180, DropDownStyle = ComboBoxStyle.DropDownList };

            pnlInput.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(285, y4 + 4), AutoSize = true });
            _cboTrangThai = new ComboBox { Location = new Point(365, y4), Width = 130, DropDownStyle = ComboBoxStyle.DropDownList };
            _cboTrangThai.Items.AddRange(new object[] { "Hoạt động", "Khóa", "Nghỉ việc" });
            _cboTrangThai.SelectedIndex = 0;

            _btnLamMoi = new Button { Text = "Làm mới", Location = new Point(515, y4 - 2), Width = 85, Height = 28 };
            _btnLamMoi.Click += (s, e) => LamMoiForm();

            _btnThem = new Button { Text = "Thêm mới", Location = new Point(610, y4 - 2), Width = 95, Height = 28 };
            _btnThem.Click += BtnThem_Click;

            _btnSua = new Button { Text = "Cập nhật", Location = new Point(715, y4 - 2), Width = 95, Height = 28 };
            _btnSua.Click += BtnSua_Click;

            _btnKhoaMo = new Button { Text = "Khóa / Mở khóa", Location = new Point(820, y4 - 2), Width = 120, Height = 28 };
            _btnKhoaMo.Click += BtnKhoaMo_Click;

            pnlInput.Controls.AddRange(new Control[]
            {
                _txtHoTen, _dtpNgaySinh, _cboGioiTinh, _txtSDT, _txtEmail, _dtpNgayVaoLam,
                _txtDiaChi, _txtTenDN, _txtMatKhau, _cboVaiTro, _cboTrangThai,
                _btnLamMoi, _btnThem, _btnSua, _btnKhoaMo
            });

            _dgvNhanVien = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            _dgvNhanVien.CellClick += DgvNhanVien_CellClick;

            tabDanhSach.Controls.Add(_dgvNhanVien);
            tabDanhSach.Controls.Add(pnlInput);
            tabDanhSach.Controls.Add(pnlTop);

            // --- TAB 2: DOANH SỐ NHÂN VIÊN ---
            var pnlTopDS = new Panel { Dock = DockStyle.Top, Height = 50, Padding = new Padding(8) };
            pnlTopDS.Controls.Add(new Label { Text = "Từ ngày:", Location = new Point(10, 16), AutoSize = true });
            _dtpTuNgay = new DateTimePicker { Location = new Point(75, 12), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            pnlTopDS.Controls.Add(new Label { Text = "Đến ngày:", Location = new Point(225, 16), AutoSize = true });
            _dtpDenNgay = new DateTimePicker { Location = new Point(295, 12), Width = 130, Format = DateTimePickerFormat.Short, Value = DateTime.Today };
            _btnXemDoanhSo = new Button { Text = "Xem doanh số", Location = new Point(445, 10), Width = 115, Height = 28 };
            _btnXemDoanhSo.Click += (s, e) => LoadDoanhSo();
            pnlTopDS.Controls.AddRange(new Control[] { _dtpTuNgay, _dtpDenNgay, _btnXemDoanhSo });

            _dgvDoanhSo = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            tabDoanhSo.Controls.Add(_dgvDoanhSo);
            tabDoanhSo.Controls.Add(pnlTopDS);
        }

        private void LoadDanhMuc()
        {
            DataTable dtVaiTro = _bll.GetDanhSachVaiTro();
            _cboVaiTro.DataSource = dtVaiTro.Copy();
            _cboVaiTro.DisplayMember = "TenVaiTro";
            _cboVaiTro.ValueMember = "MaVaiTro";

            DataTable dtLoc = dtVaiTro.Copy();
            DataRow allRow = dtLoc.NewRow();
            allRow["MaVaiTro"] = 0;
            allRow["TenVaiTro"] = "Tất cả vai trò";
            dtLoc.Rows.InsertAt(allRow, 0);
            _cboLocVaiTro.DataSource = dtLoc;
            _cboLocVaiTro.DisplayMember = "TenVaiTro";
            _cboLocVaiTro.ValueMember = "MaVaiTro";
        }

        private void LoadDanhSachNhanVien()
        {
            int? maVaiTro = _cboLocVaiTro.SelectedValue != null && Convert.ToInt32(_cboLocVaiTro.SelectedValue) > 0
                ? (int?)Convert.ToInt32(_cboLocVaiTro.SelectedValue) : null;
            string trangThai = _cboLocTrangThai.SelectedItem?.ToString();

            _dgvNhanVien.DataSource = _bll.GetDanhSachNhanVien(_txtTuKhoa.Text, maVaiTro, trangThai);
        }

        private void LoadDoanhSo()
        {
            _dgvDoanhSo.DataSource = _bll.GetDoanhSoNhanVien(_dtpTuNgay.Value, _dtpDenNgay.Value);
        }

        private void DgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = _dgvNhanVien.Rows[e.RowIndex];
            _maNhanVienDangChon = Convert.ToInt32(row.Cells["MaNhanVien"].Value);
            _txtHoTen.Text = row.Cells["HoTen"].Value?.ToString();
            if (row.Cells["NgaySinh"].Value != DBNull.Value)
                _dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["NgaySinh"].Value);
            _cboGioiTinh.SelectedItem = row.Cells["GioiTinh"].Value?.ToString();
            _txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString();
            _txtEmail.Text = row.Cells["Email"].Value?.ToString();
            _txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            if (row.Cells["NgayVaoLam"].Value != DBNull.Value)
                _dtpNgayVaoLam.Value = Convert.ToDateTime(row.Cells["NgayVaoLam"].Value);
            _txtTenDN.Text = row.Cells["TenDangNhap"].Value?.ToString();
            _txtTenDN.ReadOnly = true; // Không cho sửa tên đăng nhập
            _txtMatKhau.Clear();
            _txtMatKhau.Enabled = false;
            _cboVaiTro.SelectedValue = Convert.ToInt32(row.Cells["MaVaiTro"].Value);
            _cboTrangThai.SelectedItem = row.Cells["TrangThai"].Value?.ToString();
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            var nv = LayThongTinTuForm();
            string loi = _bll.ThemNhanVien(nv, _txtMatKhau.Text);
            if (!string.IsNullOrEmpty(loi))
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LamMoiForm();
            LoadDanhSachNhanVien();
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            var nv = LayThongTinTuForm();
            nv.MaNhanVien = _maNhanVienDangChon;
            string loi = _bll.SuaNhanVien(nv, _maNhanVienDangDangNhap);
            if (!string.IsNullOrEmpty(loi))
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachNhanVien();
        }

        private void BtnKhoaMo_Click(object sender, EventArgs e)
        {
            if (_maNhanVienDangChon <= 0)
            {
                MessageBox.Show("Vui lòng chọn nhân viên.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string trangThaiHienTai = _cboTrangThai.SelectedItem?.ToString();
            string trangThaiMoi = trangThaiHienTai == "Hoạt động" ? "Khóa" : "Hoạt động";

            string loi = _bll.KhoaMoKhoa(_maNhanVienDangChon, trangThaiMoi, _maNhanVienDangDangNhap);
            if (!string.IsNullOrEmpty(loi))
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show($"Đã chuyển trạng thái sang: {trangThaiMoi}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSachNhanVien();
        }

        private NhanVienDTO LayThongTinTuForm()
        {
            return new NhanVienDTO
            {
                HoTen = _txtHoTen.Text,
                NgaySinh = _dtpNgaySinh.Value.Date,
                GioiTinh = _cboGioiTinh.SelectedItem?.ToString(),
                SoDienThoai = _txtSDT.Text,
                Email = _txtEmail.Text,
                DiaChi = _txtDiaChi.Text,
                NgayVaoLam = _dtpNgayVaoLam.Value.Date,
                TenDangNhap = _txtTenDN.Text,
                MaVaiTro = _cboVaiTro.SelectedValue != null ? Convert.ToInt32(_cboVaiTro.SelectedValue) : 0,
                TrangThai = _cboTrangThai.SelectedItem?.ToString()
            };
        }

        private void LamMoiForm()
        {
            _maNhanVienDangChon = 0;
            _txtHoTen.Clear();
            _txtSDT.Clear();
            _txtEmail.Clear();
            _txtDiaChi.Clear();
            _txtTenDN.Clear();
            _txtTenDN.ReadOnly = false;
            _txtMatKhau.Clear();
            _txtMatKhau.Enabled = true;
            _cboTrangThai.SelectedIndex = 0;
        }
    }
}