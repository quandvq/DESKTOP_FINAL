using System;
using System.Windows.Forms;
using VPharma.BLL.HeThong;
using VPharma.DTO;

namespace VPharma.GUI.HeThong
{
    public partial class FrmDoiMatKhau : Form
    {
        private readonly TaiKhoanBLL nghiepVuTaiKhoan = new TaiKhoanBLL();

        public FrmDoiMatKhau()
        {
            InitializeComponent();
            ApDungGiaoDien();
        }

        private void ApDungGiaoDien()
        {
            ThemeManager.ApplyForm(this);
            ThemeManager.StyleButton(btnLuu, ThemeManager.ButtonKind.Primary);
            ThemeManager.StyleButton(btnHuy, ThemeManager.ButtonKind.Secondary);
        }

        private void btnLuu_Click(object nguonPhatSinh, EventArgs suKien)
        {
            ServiceResult ketQua = nghiepVuTaiKhoan.DoiMatKhau(
                txtMatKhauHienTai.Text,
                txtMatKhauMoi.Text,
                txtNhapLaiMatKhauMoi.Text);

            if (!ketQua.Success)
            {
                UiHelpers.ShowWarning(ketQua.Message);
                ChonOTiepTheoKhiLoi();
                return;
            }

            UiHelpers.ShowInfo(ketQua.Message);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ChonOTiepTheoKhiLoi()
        {
            if (string.IsNullOrWhiteSpace(txtMatKhauHienTai.Text))
            {
                txtMatKhauHienTai.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtMatKhauMoi.Text))
            {
                txtMatKhauMoi.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNhapLaiMatKhauMoi.Text))
            {
                txtNhapLaiMatKhauMoi.Focus();
                return;
            }

            txtMatKhauHienTai.Focus();
            txtMatKhauHienTai.SelectAll();
        }

        private void btnHuy_Click(object nguonPhatSinh, EventArgs suKien)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
