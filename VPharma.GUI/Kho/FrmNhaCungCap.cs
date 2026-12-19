using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using VPharma.BLL.Kho;
using VPharma.DTO.Kho;

namespace VPharma.GUI.Kho
{
    public partial class FrmNhaCungCap : ModuleFormBase
    {
        private int? _selectedMaNCC = null;
        private readonly NhaCungCapBLL _bll = new NhaCungCapBLL();
        public FrmNhaCungCap()

        {
            InitializeComponent();
        }
        protected override void ApplyTheme()
        {
            if (DesignMode) return;
            base.ApplyTheme();
            if (btnThem != null) ThemeManager.StyleButton(btnThem, ThemeManager.ButtonKind.Primary);
            if (btnXoa != null) ThemeManager.StyleButton(btnXoa, ThemeManager.ButtonKind.Danger);
        }
        private void LoadDanhSach(string tuKhoa = "")
        {
            dgvNCC.DataSource = _bll.GetAll(tuKhoa);
        }

        private NhaCungCapDTO LayDuLieuTuForm()
        {
            return new NhaCungCapDTO
            {
                MaNCC = _selectedMaNCC ?? 0,
                TenNCC = txtTenNCC.Text,
                MaSoThue = txtMaSoThue.Text,
                SoDienThoai = txtSđt.Text,
                Email = txtEmail.Text,
                DiaChi = txtDiaChi.Text,
                TrangThai = cboTrangThai.Text
            };
        }
        private void FrmNhaCungCap_Load(object sender, EventArgs e)
        {
            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0; // Mặc định chọn "Đang hợp tác"
            LoadDanhSach();
        }

        private void dgvNCC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // Bỏ qua nếu bấm trúng thanh tiêu đề cột

            DataGridViewRow row = dgvNCC.Rows[e.RowIndex];

            if (row.Cells["MaNCC"]?.Value != null &&
                int.TryParse(row.Cells["MaNCC"].Value.ToString(), out int ma))
            {
                _selectedMaNCC = ma;
                txtTenNCC.Text = row.Cells["TenNCC"]?.Value?.ToString() ?? "";
                txtMaSoThue.Text = row.Cells["MaSoThue"]?.Value?.ToString() ?? "";
                txtSđt.Text = row.Cells["Sđt"]?.Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"]?.Value?.ToString() ?? "";
                txtDiaChi.Text = row.Cells["DiaChi"]?.Value?.ToString() ?? "";
                cboTrangThai.Text = row.Cells["TrangThai"]?.Value?.ToString() ?? "Đang hợp tác";
            }
            if (_selectedMaNCC.HasValue)
            {
                dgvLichSu.DataSource = _bll.GetLichSuNhap(_selectedMaNCC.Value);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            _selectedMaNCC = null;
            txtTenNCC.Clear();
            txtMaSoThue.Clear();
            txtSđt.Clear();
            txtEmail.Clear();
            txtDiaChi.Clear();

            if (cboTrangThai.Items.Count > 0)
                cboTrangThai.SelectedIndex = 0;

            txtTenNCC.Focus();
            dgvLichSu.DataSource = null;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            NhaCungCapDTO ncc = LayDuLieuTuForm();
            string loi = _bll.Them(ncc);
            if (loi != null)
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Thêm nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSach();
            btnLamMoi_Click(sender, e);
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_selectedMaNCC == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần sửa trên bảng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            NhaCungCapDTO ncc = LayDuLieuTuForm();
            string loi = _bll.Sua(ncc);
            if (loi != null)
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show("Cập nhật nhà cung cấp thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSach();
            btnLamMoi_Click(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_selectedMaNCC == null)
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa/ngừng hợp tác nhà cung cấp này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            string loi = _bll.XoaHoacNgungHopTac(_selectedMaNCC.Value, out bool daNgungHopTac);
            if (loi != null)
            {
                MessageBox.Show(loi, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string thongBao = daNgungHopTac
                ? "Nhà cung cấp đã có phiếu nhập nên đã chuyển sang trạng thái 'Ngừng hợp tác'."
                : "Đã xóa nhà cung cấp thành công!";

            MessageBox.Show(thongBao, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadDanhSach();
            btnLamMoi_Click(sender, e);
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            LoadDanhSach(txtTimKiem.Text.Trim());
        }
    }
}
