using System;
using System.Windows.Forms;
using VPharma.BLL.BanHang;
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
            dgvHoaDon.DataBindingComplete += DgvHoaDon_DataBindingComplete;
            dgvYeuCauHuy.DataBindingComplete += DgvHoaDon_DataBindingComplete;
            dgvChiTiet.DataBindingComplete += DgvChiTiet_DataBindingComplete;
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

        protected override void ApplyTheme()
        {
            UiHelpers.DatGoiY(txtSDT, "Nhập SĐT");
        }

        // Cột trạng thái tô badge qua VGrid.CotTrangThai; ở đây chỉ đặt tiêu đề cột và kiểu chữ.
        private void DgvHoaDon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var g = (DataGridView)sender;
            DatCot(g, "MaHoaDon", null);
            DatCot(g, "SoHoaDon", "Số HĐ");
            DatCot(g, "NgayLap", "Ngày lập");
            DatCot(g, "TenNhanVien", "Nhân viên");
            DatCot(g, "TenKhachHang", "Khách hàng");
            DatCot(g, "TongThanhToan", "Phải trả");
            DatCot(g, "PhuongThucTT", "Thanh toán");
            DatCot(g, "TrangThai", "Trạng thái");
            if (g.Columns.Contains("SoHoaDon")) g.Columns["SoHoaDon"].DefaultCellStyle.Font = ThemeManager.MonoFont;
            if (g.Columns.Contains("NgayLap")) g.Columns["NgayLap"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
        }

        private void DgvChiTiet_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            var g = (DataGridView)sender;
            DatCot(g, "TenSanPham", "Sản phẩm");
            DatCot(g, "SoLo", "Lô");
            DatCot(g, "SoLuong", "SL");
            DatCot(g, "DonGia", "Đơn giá");
            DatCot(g, "TienGiam", "Giảm");
            DatCot(g, "ThanhTien", "Thành tiền");
            DatCot(g, "SoLuongDaTra", "Đã trả");
            if (g.Columns.Contains("SoLo")) g.Columns["SoLo"].DefaultCellStyle.Font = ThemeManager.MonoFont;
        }

        // Đặt tiêu đề cột; tiêu đề null thì ẩn cột (cột khóa dùng nội bộ).
        private static void DatCot(DataGridView g, string ten, string tieuDe)
        {
            if (!g.Columns.Contains(ten)) return;
            if (tieuDe == null) g.Columns[ten].Visible = false;
            else g.Columns[ten].HeaderText = tieuDe;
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

        // In lại hóa đơn đang chọn (bản in có dòng "Bản in lại"; hóa đơn đã hủy in kèm dấu ĐÃ HỦY).
        private void btnInLai_Click(object sender, EventArgs e)
        {
            if (_maHoaDonChon == 0)
            {
                UiHelpers.WarnSelect("hóa đơn");
                return;
            }
            try
            {
                var hd = new BanHangBLL().LayHoaDonDeIn(_maHoaDonChon);
                if (hd == null)
                {
                    UiHelpers.ShowWarning("Không tìm thấy hóa đơn đã chọn.");
                    return;
                }
                HoaDonIn.XemVaIn(FindForm(), hd, true);
            }
            catch (Exception ex)
            {
                UiHelpers.ShowError("Không in được hóa đơn: " + ex.Message);
            }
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