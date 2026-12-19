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
            dgvKhuyenMai.CellFormatting += DgvKhuyenMai_CellFormatting;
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
                dgvKhuyenMai.Columns["Tên chương trình"].FillWeight = 220;

            dgvVoucher.DataSource = _dal.LayTatCaVoucher();
        }

        // Tô màu cột trạng thái chương trình (TT) theo nhóm trạng thái chung (ThemeManager.StyleStatusCell).
        private void DgvKhuyenMai_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvKhuyenMai.Columns[e.ColumnIndex].Name == "TT") ThemeManager.StyleStatusCell(e);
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