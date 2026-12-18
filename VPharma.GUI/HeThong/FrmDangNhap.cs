using System;
using System.Drawing;
using System.Windows.Forms;
using VPharma.BLL.HeThong;
using VPharma.DTO;

namespace VPharma.GUI.HeThong
{
    public partial class FrmDangNhap : Form
    {
        private readonly TaiKhoanBLL nghiepVuTaiKhoan = new TaiKhoanBLL();

        public NhanVienDTO NguoiDungDangNhap { get; private set; }

        public FrmDangNhap()
        {
            InitializeComponent();
            ApDungGiaoDien();
            CanGiuaKhungDangNhap();
        }

        private void ApDungGiaoDien()
        {
            ThemeManager.ApplyForm(this);
            ThemeManager.StyleButton(btnDangNhap, ThemeManager.ButtonKind.Primary);
            ThemeManager.StyleButton(btnThoat, ThemeManager.ButtonKind.Secondary);

            pnlKhungDangNhap.BackColor = ThemeManager.Surface;
            pnlBieuTuong.BackColor = ThemeManager.Primary;

            lblChuV.ForeColor = Color.White;
            lblChuV.Font = ThemeManager.KpiFont;

            lblTenThuongHieu.Font = ThemeManager.LargeTitleFont;
            lblTenThuongHieu.ForeColor = ThemeManager.Primary;

            lblMoTaHeThong.Font = ThemeManager.NoteFont;
            lblMoTaHeThong.ForeColor = ThemeManager.TextMuted;

            pnlThongBaoLoi.BackColor = ThemeManager.DangerBackground;
            lblThongBaoLoi.ForeColor = ThemeManager.Danger;
            lblThongBaoLoi.Font = ThemeManager.NoteFont;
        }

        private void btnDangNhap_Click(object nguonPhatSinh, EventArgs suKien)
        {
            AnThongBaoLoi();

            ServiceResult<NhanVienDTO> ketQuaDangNhap = nghiepVuTaiKhoan.DangNhap(
                txtTenDangNhap.Text,
                txtMatKhau.Text);

            if (!ketQuaDangNhap.Success)
            {
                HienThongBaoLoi(ketQuaDangNhap.Message);
                if (string.IsNullOrWhiteSpace(txtTenDangNhap.Text))
                {
                    txtTenDangNhap.Focus();
                }
                else
                {
                    txtMatKhau.Focus();
                    txtMatKhau.SelectAll();
                }
                return;
            }

            NguoiDungDangNhap = ketQuaDangNhap.Data;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnThoat_Click(object nguonPhatSinh, EventArgs suKien)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void chkHienMatKhau_CheckedChanged(object nguonPhatSinh, EventArgs suKien)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }

        private void oNhapLieu_TextChanged(object nguonPhatSinh, EventArgs suKien)
        {
            AnThongBaoLoi();
        }

        private void HienThongBaoLoi(string noiDungLoi)
        {
            lblThongBaoLoi.Text = noiDungLoi;
            pnlThongBaoLoi.Visible = true;
        }

        private void AnThongBaoLoi()
        {
            if (!pnlThongBaoLoi.Visible) return;
            lblThongBaoLoi.Text = string.Empty;
            pnlThongBaoLoi.Visible = false;
        }

        private void FrmDangNhap_Resize(object nguonPhatSinh, EventArgs suKien)
        {
            CanGiuaKhungDangNhap();
        }

        private void CanGiuaKhungDangNhap()
        {
            int viTriX = Math.Max(16, (ClientSize.Width - pnlKhungDangNhap.Width) / 2);
            int viTriY = Math.Max(16, (ClientSize.Height - pnlKhungDangNhap.Height) / 2);
            pnlKhungDangNhap.Location = new Point(viTriX, viTriY);
        }
    }
}
