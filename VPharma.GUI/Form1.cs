using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI
{
    public partial class Form1 : Form
    {
        private TonKhoBLL bll = new TonKhoBLL();
        private CultureInfo viVN = new CultureInfo("vi-VN");   // để số hiển thị dạng 195.000
        private bool daKhoiTao = false;                        // tránh tải dữ liệu khi form chưa sẵn sàng

        public Form1()
        {
            InitializeComponent();
        }

        // ===== Mở form =====
        private void Form1_Load(object sender, EventArgs e)
        {
            CauHinhLuoi(dgvTheoSanPham);
            CauHinhLuoi(dgvTheoLo);
            CauHinhLuoi(dgvCanhBao);
            CauHinhLuoi(dgvLichSu);

            TaoCotTheoSanPham();
            TaoCotTheoLo();
            TaoCotCanhBao();
            TaoCotLichSu();

            daKhoiTao = true;          // đặt TRƯỚC khi truy vấn để nút Tìm vẫn chạy lại được nếu lần đầu bị lỗi
            if (NapComboNhom())
                TaiDuLieu();
        }

        // ===== Nút Tìm / nhấn Enter / đổi tab =====
        private void btnTim_Click(object sender, EventArgs e)
        {
            TaiDuLieu();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                TaiDuLieu();
            }
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            TaiDuLieu();   // mỗi lần đổi tab thì tải lại dữ liệu của tab đó
        }

        // ===== Nạp dữ liệu =====
        private bool NapComboNhom()
        {
            try
            {
                var ds = bll.LayDanhSachNhom();
                ds.Insert(0, new NhomDTO { MaNhom = 0, TenNhom = "Tất cả" });

                cboNhom.DisplayMember = "TenNhom";
                cboNhom.ValueMember = "MaNhom";
                cboNhom.DataSource = ds;
                return true;
            }
            catch (Exception ex)
            {
                HienLoi("Không tải được danh sách nhóm", ex);
                return false;
            }
        }

        private void TaiDuLieu()
        {
            if (!daKhoiTao) return;

            string tuKhoa = txtTimKiem.Text.Trim();

            int? maNhom = null;
            if (cboNhom.SelectedValue != null && (int)cboNhom.SelectedValue != 0)
                maNhom = (int)cboNhom.SelectedValue;

            try
            {
                if (tabMain.SelectedTab == tpTheoSanPham)
                {
                    dgvTheoSanPham.DataSource = bll.LayTheoSanPham(tuKhoa, maNhom);
                }
                else if (tabMain.SelectedTab == tpTheoLo)
                {
                    var ds = bll.LayTheoLo(tuKhoa, maNhom);
                    dgvTheoLo.DataSource = ds;
                    CapNhatChuThich(ds);
                }
                else if (tabMain.SelectedTab == tpCanhBao)
                {
                    dgvCanhBao.DataSource = bll.LayCanhBao(tuKhoa, maNhom);
                }
                else
                {
                    dgvLichSu.DataSource = bll.LayLichSu(tuKhoa, maNhom);
                }
            }
            catch (Exception ex)
            {
                HienLoi("Không tải được dữ liệu tồn kho", ex);
            }
        }

        // Hiện đầy đủ nội dung lỗi (kể cả lỗi bên trong) để biết nguyên nhân thật
        private void HienLoi(string tieuDe, Exception ex)
        {
            string chiTiet = "";
            for (Exception loi = ex; loi != null; loi = loi.InnerException)
                chiTiet += "- " + loi.Message + "\n";

            MessageBox.Show(tieuDe + ":\n\n" + chiTiet, "Lỗi",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        // Ba nhãn đếm dưới lưới tab "Theo lô": đỏ / cam / vàng
        private void CapNhatChuThich(List<TonKhoLoDTO> ds)
        {
            int soHetHan = ds.Count(x => x.MauCanhBao == TonKhoBLL.MAU_DO);
            int soHanGap = ds.Count(x => x.MauCanhBao == TonKhoBLL.MAU_CAM);
            int soSapHetHan = ds.Count(x => x.MauCanhBao == TonKhoBLL.MAU_VANG);

            lblHetHan.Text = soHetHan + " lô hết hạn";
            lblHanGap.Text = soHanGap + " lô còn ≤ " + TonKhoBLL.NGAY_HAN_GAP + " ngày";
            lblSapHetHan.Text = soSapHetHan + " lô còn " + (TonKhoBLL.NGAY_HAN_GAP + 1)
                                + "–" + bll.LayNgayCanhBao() + " ngày";
        }

        // ===== Cột của các lưới =====
        private void TaoCotTheoSanPham()
        {
            ThemCot(dgvTheoSanPham, "TenSanPham", "Sản phẩm", 30);
            ThemCot(dgvTheoSanPham, "TenNhom", "Nhóm", 18);
            ThemCot(dgvTheoSanPham, "TonBanDuoc", "Tồn bán được", 12, "N0", true);
            ThemCot(dgvTheoSanPham, "TonHetHan", "Tồn hết hạn", 12, "N0", true);
            ThemCot(dgvTheoSanPham, "MucTonToiThieu", "Tồn tối thiểu", 12, "N0", true);
            ThemCot(dgvTheoSanPham, "TrangThai", "Trạng thái", 14);
        }

        private void TaoCotTheoLo()
        {
            ThemCot(dgvTheoLo, "TenSanPham", "Sản phẩm", 26);
            ThemCot(dgvTheoLo, "SoLo", "Số lô", 11);
            ThemCot(dgvTheoLo, "NgayNhap", "Ngày nhập", 11, "dd/MM/yyyy");
            ThemCot(dgvTheoLo, "HanSuDung", "Hạn dùng", 11, "dd/MM/yyyy");
            ThemCot(dgvTheoLo, "SoNgayCon", "Còn (ngày)", 9, "N0", true);
            ThemCot(dgvTheoLo, "SoLuongTon", "Tồn", 7, "N0", true);
            ThemCot(dgvTheoLo, "GiaNhap", "Giá nhập", 10, "N0", true);
            ThemCot(dgvTheoLo, "TrangThai", "Trạng thái", 14);
        }

        private void TaoCotCanhBao()
        {
            ThemCot(dgvCanhBao, "TenSanPham", "Sản phẩm", 34);
            ThemCot(dgvCanhBao, "SoLo", "Lô", 12);
            ThemCot(dgvCanhBao, "HanSuDung", "Hạn dùng", 12, "dd/MM/yyyy");
            ThemCot(dgvCanhBao, "Ton", "Tồn", 8, "N0", true);
            ThemCot(dgvCanhBao, "CanhBao", "Cảnh báo", 24);
        }

        private void TaoCotLichSu()
        {
            ThemCot(dgvLichSu, "Ngay", "Ngày", 14, "dd/MM/yyyy HH:mm");
            ThemCot(dgvLichSu, "Loai", "Loại", 13);
            ThemCot(dgvLichSu, "SoChungTu", "Số chứng từ", 12);
            ThemCot(dgvLichSu, "TenSanPham", "Sản phẩm", 28);
            ThemCot(dgvLichSu, "SoLo", "Số lô", 11);
            ThemCot(dgvLichSu, "SoLuong", "Số lượng", 9, "+#,##0;-#,##0", true);   // +40 / -34
        }

        // Thêm 1 cột vào lưới: tên thuộc tính DTO, tiêu đề, độ rộng, định dạng, canh phải
        private void ThemCot(DataGridView dgv, string thuocTinh, string tieuDe, int doRong,
                             string dinhDang = null, bool canhPhai = false)
        {
            var cot = new DataGridViewTextBoxColumn();
            cot.Name = thuocTinh;
            cot.DataPropertyName = thuocTinh;
            cot.HeaderText = tieuDe;
            cot.FillWeight = doRong;
            cot.DefaultCellStyle.NullValue = "—";      // ô rỗng (ví dụ cảnh báo hết hàng không có lô) hiện dấu —

            if (dinhDang != null)
            {
                cot.DefaultCellStyle.Format = dinhDang;
                cot.DefaultCellStyle.FormatProvider = viVN;
            }
            if (canhPhai)
            {
                cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                cot.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            dgv.Columns.Add(cot);
        }

        // ===== Giao diện chung của lưới =====
        private void CauHinhLuoi(DataGridView dgv)
        {
            dgv.AutoGenerateColumns = false;       // tự khai báo cột, không để tự sinh
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(226, 232, 240);
            dgv.RowTemplate.Height = 36;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(247, 249, 252);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(100, 116, 139);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(247, 249, 252);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(22, 58, 104);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(237, 242, 252);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(26, 80, 163);

            dgv.CellFormatting += dgv_CellFormatting;
        }

        // Tô màu ô "Trạng thái" / "Cảnh báo" theo MauCanhBao do BLL tính
        private void dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var dgv = (DataGridView)sender;
            if (e.RowIndex < 0) return;

            string tenCot = dgv.Columns[e.ColumnIndex].Name;
            if (tenCot != "TrangThai" && tenCot != "CanhBao") return;

            var dong = dgv.Rows[e.RowIndex].DataBoundItem as ICoMauCanhBao;
            if (dong == null) return;

            Color nen, chu;
            LayMau(dong.MauCanhBao, out nen, out chu);

            e.CellStyle.BackColor = nen;
            e.CellStyle.ForeColor = chu;
            // Giữ nguyên màu khi dòng đang được chọn
            e.CellStyle.SelectionBackColor = nen;
            e.CellStyle.SelectionForeColor = chu;
        }

        // Bảng màu: sửa màu ở đây
        private void LayMau(int mau, out Color nen, out Color chu)
        {
            switch (mau)
            {
                case TonKhoBLL.MAU_DO:      // đỏ
                    nen = Color.FromArgb(253, 232, 232); chu = Color.FromArgb(200, 30, 30); break;
                case TonKhoBLL.MAU_CAM:     // cam
                    nen = Color.FromArgb(255, 222, 190); chu = Color.FromArgb(175, 70, 0); break;
                case TonKhoBLL.MAU_VANG:    // vàng
                    nen = Color.FromArgb(255, 246, 196); chu = Color.FromArgb(122, 92, 0); break;
                default:                    // xanh lá
                    nen = Color.FromArgb(228, 245, 234); chu = Color.FromArgb(22, 120, 60); break;
            }
        }
    }
}