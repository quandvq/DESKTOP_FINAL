using System;
using System.Windows.Forms;
using VPharma.DAL.BanHang;

namespace VPharma.GUI.BanHang
{
    public partial class FrmHoaDon : ModuleFormBase
    {
        private readonly DALHoaDon _dal = new DALHoaDon();
        private readonly int _maNhanVien;
        private readonly bool _laChuNhaThuoc;
        private int _maHoaDonChon = 0;

        public FrmHoaDon(int maNhanVien, bool laChuNhaThuoc)
        {
            InitializeComponent();
            dgvHoaDon.CellFormatting += DgvTrangThai_CellFormatting;
            dgvYeuCauHuy.CellFormatting += DgvTrangThai_CellFormatting;
            _maNhanVien = maNhanVien;
            _laChuNhaThuoc = laChuNhaThuoc;
            btnDuyetHuy.Visible = _laChuNhaThuoc;
            if (!_laChuNhaThuoc)
            {
                tabMain.TabPages.Remove(tpYeuCauHuy);
            }
        }

        private void FrmHoaDon_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today.AddDays(-15);
            dtpDenNgay.Value = DateTime.Today;

            cboNhanVien.Items.Add("Tất cả");
            cboNhanVien.SelectedIndex = 0;

            cboTrangThai.Items.AddRange(new object[] { "Tất cả", "Đã thanh toán", "Chờ duyệt hủy", "Đã hủy" });
            cboTrangThai.SelectedIndex = 0;

            TaiDanhSach();
        }

        private void btnTim_Click(object sender, EventArgs e) => TaiDanhSach();

        // Tô màu cột trạng thái hóa đơn theo nhóm trạng thái chung (ThemeManager.StyleStatusCell).
        private void DgvTrangThai_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var grid = (DataGridView)sender;
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (grid.Columns[e.ColumnIndex].Name == "TrangThai") ThemeManager.StyleStatusCell(e);
        }

        private void TaiDanhSach()
        {
            dgvHoaDon.DataSource = _dal.TraCuuHoaDon(
                dtpTuNgay.Value, dtpDenNgay.Value, null,
                txtSDT.Text.Trim(), cboTrangThai.Text);

            if (_laChuNhaThuoc)
            {
                var dtChoDuyet = _dal.TraCuuHoaDon(
                    dtpTuNgay.Value, dtpDenNgay.Value, null,
                    "", "Chờ duyệt hủy");
                dgvYeuCauHuy.DataSource = dtChoDuyet;
                tpYeuCauHuy.Text = $"Yêu cầu hủy ({dtChoDuyet.Rows.Count} chờ duyệt)";
            }
        }

        private void dgvHoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvHoaDon.Rows[e.RowIndex];
            _maHoaDonChon = Convert.ToInt32(row.Cells["MaHoaDon"].Value);
            string soHD = row.Cells["SoHoaDon"].Value?.ToString() ?? "";
            lblChiTietTitle.Text = $"Chi tiết {soHD}";
            dgvChiTiet.DataSource = _dal.LayChiTietHoaDon(_maHoaDonChon);
        }

        private void dgvYeuCauHuy_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            _maHoaDonChon = Convert.ToInt32(dgvYeuCauHuy.Rows[e.RowIndex].Cells["MaHoaDon"].Value);
        }

        private void btnGuiYeuCauHuy_Click(object sender, EventArgs e)
        {
            if (_maHoaDonChon == 0)
            {
                MessageBox.Show("Vui lòng chọn một hóa đơn trên bảng.");
                return;
            }
            try
            {
                _dal.GuiYeuCauHuy(_maHoaDonChon, _maNhanVien, "Nhân viên gửi yêu cầu hủy từ màn hình tra cứu");
                MessageBox.Show("Đã gửi yêu cầu hủy hóa đơn, chờ Chủ nhà thuốc duyệt.");
                TaiDanhSach();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void btnDuyetHuy_Click(object sender, EventArgs e)
        {
            if (_maHoaDonChon == 0 || !_laChuNhaThuoc) return;
            if (MessageBox.Show("Duyệt hủy sẽ hoàn tồn kho, trừ điểm KH và hoàn lượt voucher. Tiếp tục?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                _dal.DuyetHuyHoaDon(_maHoaDonChon, _maNhanVien);
                MessageBox.Show("Đã duyệt hủy hóa đơn thành công!");
                TaiDanhSach();
            }
        }
    }
}