using System;
using System.Windows.Forms;
using VPharma.DAL.KhuyenMai;
using VPharma.DTO.KhuyenMai;

namespace VPharma.GUI.KhuyenMai
{
    public partial class FrmKhuyenMai : ModuleFormBase
    {
        private readonly KhuyenMaiDAL _dal = new KhuyenMaiDAL();
        private readonly bool _laChuNhaThuoc;
        private int _maKMChon = 0;

        public FrmKhuyenMai(bool laChuNhaThuoc)
        {
            InitializeComponent();
            _laChuNhaThuoc = laChuNhaThuoc;
            btnThem.Enabled = btnLuu.Enabled = btnBatTat.Enabled = _laChuNhaThuoc;
        }

        private void FrmKhuyenMai_Load(object sender, EventArgs e)
        {
            cboLoai.Items.AddRange(new object[] { "Sản phẩm", "Đơn hàng" });
            cboHinhThuc.Items.AddRange(new object[] { "Phần trăm", "Số tiền" });
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            dgvKhuyenMai.DataSource = _dal.LayTatCaKhuyenMai();

            string[] cotAn = { "MaKhuyenMai", "LoaiApDung", "HinhThucGiam", "GiaTriGiam", "GiamToiDa", "TuNgay", "DenNgay", "DangBat" };
            foreach (string col in cotAn)
            {
                if (dgvKhuyenMai.Columns.Contains(col))
                    dgvKhuyenMai.Columns[col].Visible = false;
            }

            if (dgvKhuyenMai.Columns.Contains("Tên chương trình"))
                dgvKhuyenMai.Columns["Tên chương trình"].FillWeight = 200;
            if (dgvKhuyenMai.Columns.Contains("Loại")) dgvKhuyenMai.Columns["Loại"].FillWeight = 70;
            if (dgvKhuyenMai.Columns.Contains("Giảm")) dgvKhuyenMai.Columns["Giảm"].FillWeight = 60;
            if (dgvKhuyenMai.Columns.Contains("Thời gian")) dgvKhuyenMai.Columns["Thời gian"].FillWeight = 100;
            if (dgvKhuyenMai.Columns.Contains("TT")) dgvKhuyenMai.Columns["TT"].FillWeight = 95;

            dgvVoucher.DataSource = _dal.LayTatCaVoucher();
        }

        // Cột TT vẽ badge qua VGrid.CotTrangThai (Đang chạy = Tốt, Sắp diễn ra = Thông tin,
        // Đã kết thúc = Trung tính, Đã tắt = Lỗi theo AppConstants).
        protected override void ApplyTheme()
        {
            lstSanPhamApDung.BackColor = ThemeManager.HeaderBackground;
            lstSanPhamApDung.ForeColor = ThemeManager.TextMain;
            lstSanPhamApDung.Font = ThemeManager.NoteFont;
        }

        // Đường kẻ mảnh phía trên tiêu đề "Sản phẩm áp dụng", tách khỏi các ô nhập.
        private void lblSanPhamApDung_Paint(object sender, PaintEventArgs e)
        {
            using (var but = new System.Drawing.Pen(ThemeManager.Border))
                e.Graphics.DrawLine(but, 0, 0, lblSanPhamApDung.Width, 0);
        }

        private void dgvVoucher_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            string[,] cot =
            {
                { "MaCode", "Mã voucher" }, { "HinhThucGiam", "Hình thức" }, { "GiaTriGiam", "Giá trị" },
                { "GiamToiDa", "Giảm tối đa" }, { "DonToiThieu", "Đơn tối thiểu" }, { "SoLuotToiDa", "Lượt tối đa" },
                { "SoLuotDaDung", "Đã dùng" }, { "TuNgay", "Từ ngày" }, { "DenNgay", "Đến ngày" }, { "DangBat", "Đang bật" }
            };
            for (int i = 0; i < cot.GetLength(0); i++)
                if (dgvVoucher.Columns.Contains(cot[i, 0])) dgvVoucher.Columns[cot[i, 0]].HeaderText = cot[i, 1];
            if (dgvVoucher.Columns.Contains("MaVoucher")) dgvVoucher.Columns["MaVoucher"].Visible = false;
            if (dgvVoucher.Columns.Contains("MaCode")) dgvVoucher.Columns["MaCode"].DefaultCellStyle.Font = ThemeManager.MonoFont;
            if (dgvVoucher.Columns.Contains("TuNgay")) dgvVoucher.Columns["TuNgay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvVoucher.Columns.Contains("DenNgay")) dgvVoucher.Columns["DenNgay"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvVoucher.Columns.Contains("GiaTriGiam")) dgvVoucher.Columns["GiaTriGiam"].DefaultCellStyle.Format = "#,##0.##";
        }

        private void dgvKhuyenMai_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var r = dgvKhuyenMai.Rows[e.RowIndex];
            _maKMChon = Convert.ToInt32(r.Cells["MaKhuyenMai"].Value);
            txtTenKM.Text = r.Cells["Tên chương trình"].Value.ToString();
            cboLoai.Text = r.Cells["LoaiApDung"].Value.ToString();
            cboHinhThuc.Text = r.Cells["HinhThucGiam"].Value.ToString();
            txtGiaTri.Text = r.Cells["GiaTriGiam"].Value.ToString();
            txtGiamToiDa.Text = r.Cells["GiamToiDa"].Value?.ToString() ?? "";
            dtpTuNgay.Value = Convert.ToDateTime(r.Cells["TuNgay"].Value);
            dtpDenNgay.Value = Convert.ToDateTime(r.Cells["DenNgay"].Value);
            chkDangBat.Checked = Convert.ToBoolean(r.Cells["DangBat"].Value);

            lstSanPhamApDung.Items.Clear();
            if (cboLoai.Text == "Sản phẩm")
            {
                var dtSP = _dal.LaySanPhamTheoKhuyenMai(_maKMChon);
                foreach (System.Data.DataRow rowSP in dtSP.Rows)
                {
                    lstSanPhamApDung.Items.Add(rowSP["TenSanPham"].ToString());
                }
                lblSanPhamApDung.Text = $"Sản phẩm áp dụng ({dtSP.Rows.Count} sản phẩm)";
            }
            else
            {
                lblSanPhamApDung.Text = "Sản phẩm áp dụng (Áp dụng toàn đơn hàng)";
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            var km = new KhuyenMaiDTO
            {
                MaKhuyenMai = _maKMChon,
                TenKhuyenMai = txtTenKM.Text.Trim(),
                LoaiApDung = cboLoai.Text,
                HinhThucGiam = cboHinhThuc.Text,
                GiaTriGiam = decimal.Parse(txtGiaTri.Text),
                GiamToiDa = string.IsNullOrWhiteSpace(txtGiamToiDa.Text) ? (decimal?)null : decimal.Parse(txtGiamToiDa.Text),
                TuNgay = dtpTuNgay.Value,
                DenNgay = dtpDenNgay.Value,
                DangBat = chkDangBat.Checked
            };
            _dal.LuuKhuyenMai(km);
            MessageBox.Show("Đã lưu chương trình khuyến mãi!");
            TaiDuLieu();
        }

        private void btnBatTat_Click(object sender, EventArgs e)
        {
            if (_maKMChon == 0) return;
            _dal.BatTatKhuyenMai(_maKMChon, !chkDangBat.Checked);
            TaiDuLieu();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            _maKMChon = 0;
            txtTenKM.Clear();
            txtGiaTri.Clear();
            txtGiamToiDa.Clear();
            chkDangBat.Checked = true;
            lstSanPhamApDung.Items.Clear();
            lblSanPhamApDung.Text = "Sản phẩm áp dụng (0 sản phẩm)";
        }
    }
}