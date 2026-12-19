using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VPharma.BLL.HeThong;
using VPharma.DTO;

namespace VPharma.GUI.HeThong
{
    public partial class FrmPhanQuyen : ModuleFormBase
    {
        private readonly PhanQuyenBLL nghiepVuPhanQuyen = new PhanQuyenBLL();
        private List<PhanQuyenDTO> danhSachQuyenHienTai = new List<PhanQuyenDTO>();
        private readonly Dictionary<int, bool> quyenBanDau = new Dictionary<int, bool>();

        public FrmPhanQuyen()
        {
            InitializeComponent();
        }

        protected override void ApplyTheme()
        {
            ThemeManager.StyleButton(btnLuuPhanQuyen, ThemeManager.ButtonKind.Primary);
            ThemeManager.StyleButton(btnChonTatCa, ThemeManager.ButtonKind.Secondary);
            ThemeManager.StyleButton(btnBoChonTatCa, ThemeManager.ButtonKind.Secondary);

            lblTieuDe.Font = ThemeManager.PageTitleFont;
            lblTieuDe.ForeColor = ThemeManager.TextMain;

            lblGhiChu.Font = ThemeManager.NoteFont;
            lblGhiChu.ForeColor = ThemeManager.TextMuted;

            lblVaiTro.Font = ThemeManager.ButtonFont;
            lblVaiTro.ForeColor = ThemeManager.TextMain;

            lblChucNang.Font = ThemeManager.ButtonFont;
            lblChucNang.ForeColor = ThemeManager.TextMain;

            pnlVaiTro.BackColor = ThemeManager.Surface;
            pnlQuyen.BackColor = ThemeManager.Surface;
            flpNutTacVu.BackColor = ThemeManager.Surface;

            lstVaiTro.BackColor = ThemeManager.Surface;
            lstVaiTro.ForeColor = ThemeManager.TextMain;
            lstVaiTro.Font = ThemeManager.BodyFont;

            CauHinhBangPhanQuyen();
        }

        protected override void OnRuntimeLoad()
        {
            NhanVienDTO nguoiDung = LayNguoiDungHienTai();
            if (nguoiDung == null)
            {
                UiHelpers.ShowWarning("Phiên đăng nhập không hợp lệ. Vui lòng đăng nhập lại.");
                KhoaThaoTacChinhSua(true);
                Close();
                return;
            }

            if (!nghiepVuPhanQuyen.KiemTraLaChuNhaThuoc(nguoiDung))
            {
                UiHelpers.ShowWarning("Chỉ Chủ nhà thuốc mới có quyền sử dụng chức năng này.");
                KhoaThaoTacChinhSua(true);
                Close();
                return;
            }

            TaiDanhSachVaiTro();
            GanSuKienDieuKhien();
        }

        private void CauHinhBangPhanQuyen()
        {
            dgvPhanQuyen.AutoGenerateColumns = false;
            dgvPhanQuyen.ReadOnly = false;
            dgvPhanQuyen.EditMode = DataGridViewEditMode.EditOnEnter;

            colNhomChucNang.ReadOnly = true;
            colTenChucNang.ReadOnly = true;
            colDuocPhep.ReadOnly = false;
        }

        private void GanSuKienDieuKhien()
        {
            WireClick(btnChonTatCa, (nguon, suKien) => DatTatCaQuyen(true));
            WireClick(btnBoChonTatCa, (nguon, suKien) => DatTatCaQuyen(false));
            WireClick(btnLuuPhanQuyen, (nguon, suKien) => LuuPhanQuyenDangChon());

            lstVaiTro.SelectedIndexChanged += (nguon, suKien) => SafeRun(TaiQuyenTheoVaiTroDangChon);
            dgvPhanQuyen.CurrentCellDirtyStateChanged += dgvPhanQuyen_CurrentCellDirtyStateChanged;
        }

        private NhanVienDTO LayNguoiDungHienTai()
        {
            if (CurrentUser != null) return CurrentUser;
            return TaiKhoanBLL.NguoiDungHienTai;
        }

        private void TaiDanhSachVaiTro()
        {
            ServiceResult<List<VaiTroDTO>> ketQua = nghiepVuPhanQuyen.LayDanhSachVaiTro();
            if (!ketQua.Success)
            {
                UiHelpers.ShowWarning(ketQua.Message);
                return;
            }

            lstVaiTro.DisplayMember = "TenVaiTro";
            lstVaiTro.ValueMember = "MaVaiTro";
            lstVaiTro.DataSource = ketQua.Data;

            if (lstVaiTro.Items.Count > 0)
            {
                TaiQuyenTheoVaiTroDangChon();
            }
        }

        private void TaiQuyenTheoVaiTroDangChon()
        {
            VaiTroDTO vaiTro = lstVaiTro.SelectedItem as VaiTroDTO;
            if (vaiTro == null) return;

            ServiceResult<List<PhanQuyenDTO>> ketQua = nghiepVuPhanQuyen.LayQuyenTheoVaiTro(vaiTro.MaVaiTro);
            if (!ketQua.Success)
            {
                UiHelpers.ShowWarning(ketQua.Message);
                return;
            }

            danhSachQuyenHienTai = ketQua.Data ?? new List<PhanQuyenDTO>();
            LuuTrangThaiQuyenBanDau(danhSachQuyenHienTai);
            dgvPhanQuyen.DataSource = null;
            dgvPhanQuyen.DataSource = danhSachQuyenHienTai;

            bool chiXem = nghiepVuPhanQuyen.LaVaiTroChiXem(vaiTro);
            KhoaThaoTacChinhSua(chiXem);
        }

        private void KhoaThaoTacChinhSua(bool chiXem)
        {
            colDuocPhep.ReadOnly = chiXem;
            btnChonTatCa.Enabled = !chiXem;
            btnBoChonTatCa.Enabled = !chiXem;
            btnLuuPhanQuyen.Enabled = !chiXem;
        }

        private void DatTatCaQuyen(bool duocPhep)
        {
            if (danhSachQuyenHienTai == null || danhSachQuyenHienTai.Count == 0) return;

            dgvPhanQuyen.EndEdit();
            foreach (PhanQuyenDTO quyen in danhSachQuyenHienTai)
            {
                quyen.DuocPhep = duocPhep;
            }
            dgvPhanQuyen.Refresh();
        }

        private void LuuPhanQuyenDangChon()
        {
            VaiTroDTO vaiTro = lstVaiTro.SelectedItem as VaiTroDTO;
            if (vaiTro == null)
            {
                UiHelpers.WarnSelect("vai trò");
                return;
            }

            dgvPhanQuyen.EndEdit();

            if (!CoThayDoiPhanQuyen())
            {
                UiHelpers.ShowInfo("Chưa có thay đổi gì trong phân quyền.");
                return;
            }

            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc muốn lưu phân quyền cho vai trò \"" + vaiTro.TenVaiTro + "\"?",
                "V-Pharma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2);

            if (xacNhan != DialogResult.Yes) return;

            ServiceResult ketQua = nghiepVuPhanQuyen.LuuPhanQuyen(
                LayNguoiDungHienTai(),
                vaiTro,
                danhSachQuyenHienTai);

            UiHelpers.ShowResult(ketQua);

            if (ketQua.Success)
            {
                TaiQuyenTheoVaiTroDangChon();
            }
        }

        private void LuuTrangThaiQuyenBanDau(List<PhanQuyenDTO> danhSach)
        {
            quyenBanDau.Clear();
            foreach (PhanQuyenDTO quyen in danhSach)
            {
                quyenBanDau[quyen.MaChucNang] = quyen.DuocPhep;
            }
        }

        private bool CoThayDoiPhanQuyen()
        {
            if (danhSachQuyenHienTai == null) return false;

            foreach (PhanQuyenDTO quyen in danhSachQuyenHienTai)
            {
                bool giaTriBanDau;
                if (!quyenBanDau.TryGetValue(quyen.MaChucNang, out giaTriBanDau) ||
                    quyen.DuocPhep != giaTriBanDau)
                {
                    return true;
                }
            }

            return false;
        }

        private void dgvPhanQuyen_CurrentCellDirtyStateChanged(object nguon, EventArgs suKien)
        {
            if (dgvPhanQuyen.IsCurrentCellDirty)
            {
                dgvPhanQuyen.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }
        }
    }
}
