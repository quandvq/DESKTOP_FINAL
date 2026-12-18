namespace VPharma.GUI
{
    partial class FrmKhachHang
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle styleDiem = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleLanMua = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleNgay = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle styleTien = new System.Windows.Forms.DataGridViewCellStyle();

            this.lblTieuDe = new System.Windows.Forms.Label();
            // Khu tìm kiếm và danh sách
            this.lblTimKiem = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTim = new System.Windows.Forms.Button();
            this.dgvKhachHang = new System.Windows.Forms.DataGridView();
            this.colHoTen = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSDT = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDiem = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLanMua = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnTrangTruoc = new System.Windows.Forms.Button();
            this.lblTrang = new System.Windows.Forms.Label();
            this.btnTrangSau = new System.Windows.Forms.Button();
            // Khung hồ sơ
            this.pnlHoSo = new System.Windows.Forms.Panel();
            this.lblHoSo = new System.Windows.Forms.Label();
            this.lblHoTen = new System.Windows.Forms.Label();
            this.txtHoTen = new System.Windows.Forms.TextBox();
            this.lblSDT = new System.Windows.Forms.Label();
            this.txtSDT = new System.Windows.Forms.TextBox();
            this.lblNgaySinh = new System.Windows.Forms.Label();
            this.dtpNgaySinh = new System.Windows.Forms.DateTimePicker();
            this.lblGioiTinh = new System.Windows.Forms.Label();
            this.cboGioiTinh = new System.Windows.Forms.ComboBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.lblDiemNhan = new System.Windows.Forms.Label();
            this.lblDiem = new System.Windows.Forms.Label();
            // Khung lịch sử mua
            this.pnlLichSu = new System.Windows.Forms.Panel();
            this.lblLichSu = new System.Windows.Forms.Label();
            this.dgvLichSu = new System.Windows.Forms.DataGridView();
            this.colSoHD = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNgay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTongTien = new System.Windows.Forms.DataGridViewTextBoxColumn();
            // Nút thao tác
            this.btnThem = new System.Windows.Forms.Button();
            this.btnLuu = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).BeginInit();
            this.pnlHoSo.SuspendLayout();
            this.pnlLichSu.SuspendLayout();
            this.SuspendLayout();

            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Location = new System.Drawing.Point(20, 15);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Text = "Quản lý khách hàng";

            // ----- Khu tìm kiếm -----
            this.lblTimKiem.AutoSize = true;
            this.lblTimKiem.Location = new System.Drawing.Point(20, 65);
            this.lblTimKiem.Name = "lblTimKiem";
            this.lblTimKiem.Text = "Tìm theo tên hoặc SĐT";
            this.txtTimKiem.Location = new System.Drawing.Point(20, 92);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(300, 25);
            this.btnTim.Location = new System.Drawing.Point(335, 85);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(80, 40);
            this.btnTim.Text = "Tìm";

            // ----- Bảng danh sách khách hàng -----
            this.dgvKhachHang.AllowUserToAddRows = false;
            this.dgvKhachHang.AllowUserToDeleteRows = false;
            this.dgvKhachHang.AutoGenerateColumns = false;
            this.dgvKhachHang.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colHoTen, this.colSDT, this.colDiem, this.colLanMua});
            this.dgvKhachHang.Location = new System.Drawing.Point(20, 140);
            this.dgvKhachHang.Name = "dgvKhachHang";
            this.dgvKhachHang.ReadOnly = true;
            this.dgvKhachHang.Size = new System.Drawing.Size(660, 395);
            this.colHoTen.DataPropertyName = "HoTen";
            this.colHoTen.FillWeight = 120F;
            this.colHoTen.HeaderText = "Họ tên";
            this.colHoTen.Name = "colHoTen";
            this.colSDT.DataPropertyName = "SoDienThoai";
            this.colSDT.FillWeight = 90F;
            this.colSDT.HeaderText = "Số điện thoại";
            this.colSDT.Name = "colSDT";
            styleDiem.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            this.colDiem.DataPropertyName = "DiemTichLuy";
            this.colDiem.DefaultCellStyle = styleDiem;
            this.colDiem.FillWeight = 50F;
            this.colDiem.HeaderText = "Điểm";
            this.colDiem.Name = "colDiem";
            styleLanMua.Format = "dd/MM/yyyy";
            styleLanMua.NullValue = "—";
            this.colLanMua.DataPropertyName = "LanMuaGanNhat";
            this.colLanMua.DefaultCellStyle = styleLanMua;
            this.colLanMua.FillWeight = 90F;
            this.colLanMua.HeaderText = "Lần mua gần nhất";
            this.colLanMua.Name = "colLanMua";

            // ----- Phân trang -----
            this.btnTrangTruoc.Location = new System.Drawing.Point(200, 548);
            this.btnTrangTruoc.Name = "btnTrangTruoc";
            this.btnTrangTruoc.Size = new System.Drawing.Size(110, 40);
            this.btnTrangTruoc.Text = "‹ Trang trước";
            this.lblTrang.Location = new System.Drawing.Point(315, 548);
            this.lblTrang.Name = "lblTrang";
            this.lblTrang.Size = new System.Drawing.Size(250, 40);
            this.lblTrang.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.btnTrangSau.Location = new System.Drawing.Point(570, 548);
            this.btnTrangSau.Name = "btnTrangSau";
            this.btnTrangSau.Size = new System.Drawing.Size(110, 40);
            this.btnTrangSau.Text = "Trang sau ›";

            // ----- Khung hồ sơ khách hàng -----
            this.pnlHoSo.BackColor = System.Drawing.Color.White;
            this.pnlHoSo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlHoSo.Controls.Add(this.lblHoSo);
            this.pnlHoSo.Controls.Add(this.lblHoTen);
            this.pnlHoSo.Controls.Add(this.txtHoTen);
            this.pnlHoSo.Controls.Add(this.lblSDT);
            this.pnlHoSo.Controls.Add(this.txtSDT);
            this.pnlHoSo.Controls.Add(this.lblNgaySinh);
            this.pnlHoSo.Controls.Add(this.dtpNgaySinh);
            this.pnlHoSo.Controls.Add(this.lblGioiTinh);
            this.pnlHoSo.Controls.Add(this.cboGioiTinh);
            this.pnlHoSo.Controls.Add(this.lblDiaChi);
            this.pnlHoSo.Controls.Add(this.txtDiaChi);
            this.pnlHoSo.Controls.Add(this.lblDiemNhan);
            this.pnlHoSo.Controls.Add(this.lblDiem);
            this.pnlHoSo.Location = new System.Drawing.Point(700, 65);
            this.pnlHoSo.Name = "pnlHoSo";
            this.pnlHoSo.Size = new System.Drawing.Size(380, 285);
            this.lblHoSo.AutoSize = true;
            this.lblHoSo.Location = new System.Drawing.Point(15, 12);
            this.lblHoSo.Name = "lblHoSo";
            this.lblHoSo.Text = "Hồ sơ khách hàng";
            this.lblHoTen.AutoSize = true;
            this.lblHoTen.Location = new System.Drawing.Point(15, 45);
            this.lblHoTen.Name = "lblHoTen";
            this.lblHoTen.Text = "Họ tên";
            this.txtHoTen.Location = new System.Drawing.Point(15, 68);
            this.txtHoTen.MaxLength = 100;
            this.txtHoTen.Name = "txtHoTen";
            this.txtHoTen.Size = new System.Drawing.Size(348, 25);
            this.lblSDT.AutoSize = true;
            this.lblSDT.Location = new System.Drawing.Point(15, 105);
            this.lblSDT.Name = "lblSDT";
            this.lblSDT.Text = "Số điện thoại";
            this.txtSDT.Location = new System.Drawing.Point(15, 128);
            this.txtSDT.MaxLength = 10;
            this.txtSDT.Name = "txtSDT";
            this.txtSDT.Size = new System.Drawing.Size(165, 25);
            this.lblNgaySinh.AutoSize = true;
            this.lblNgaySinh.Location = new System.Drawing.Point(198, 105);
            this.lblNgaySinh.Name = "lblNgaySinh";
            this.lblNgaySinh.Text = "Ngày sinh";
            this.dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            this.dtpNgaySinh.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpNgaySinh.Location = new System.Drawing.Point(198, 128);
            this.dtpNgaySinh.Name = "dtpNgaySinh";
            this.dtpNgaySinh.ShowCheckBox = true;
            this.dtpNgaySinh.Size = new System.Drawing.Size(165, 25);
            this.lblGioiTinh.AutoSize = true;
            this.lblGioiTinh.Location = new System.Drawing.Point(15, 165);
            this.lblGioiTinh.Name = "lblGioiTinh";
            this.lblGioiTinh.Text = "Giới tính";
            this.cboGioiTinh.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboGioiTinh.Items.AddRange(new object[] { "(Không chọn)", "Nam", "Nữ" });
            this.cboGioiTinh.Location = new System.Drawing.Point(15, 188);
            this.cboGioiTinh.Name = "cboGioiTinh";
            this.cboGioiTinh.SelectedIndex = 0;
            this.cboGioiTinh.Size = new System.Drawing.Size(165, 25);
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new System.Drawing.Point(198, 165);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Text = "Địa chỉ";
            this.txtDiaChi.Location = new System.Drawing.Point(198, 188);
            this.txtDiaChi.MaxLength = 200;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(165, 25);
            this.lblDiemNhan.AutoSize = true;
            this.lblDiemNhan.Location = new System.Drawing.Point(15, 238);
            this.lblDiemNhan.Name = "lblDiemNhan";
            this.lblDiemNhan.Text = "Điểm tích lũy";
            this.lblDiem.Location = new System.Drawing.Point(198, 225);
            this.lblDiem.Name = "lblDiem";
            this.lblDiem.Size = new System.Drawing.Size(165, 45);
            this.lblDiem.Text = "0";
            this.lblDiem.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // ----- Khung lịch sử mua -----
            this.pnlLichSu.BackColor = System.Drawing.Color.White;
            this.pnlLichSu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlLichSu.Controls.Add(this.lblLichSu);
            this.pnlLichSu.Controls.Add(this.dgvLichSu);
            this.pnlLichSu.Location = new System.Drawing.Point(700, 362);
            this.pnlLichSu.Name = "pnlLichSu";
            this.pnlLichSu.Size = new System.Drawing.Size(380, 178);
            this.lblLichSu.AutoSize = true;
            this.lblLichSu.Location = new System.Drawing.Point(15, 10);
            this.lblLichSu.Name = "lblLichSu";
            this.lblLichSu.Text = "Lịch sử mua";
            this.dgvLichSu.AllowUserToAddRows = false;
            this.dgvLichSu.AllowUserToDeleteRows = false;
            this.dgvLichSu.AutoGenerateColumns = false;
            this.dgvLichSu.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colSoHD, this.colNgay, this.colTongTien});
            this.dgvLichSu.Location = new System.Drawing.Point(15, 38);
            this.dgvLichSu.Name = "dgvLichSu";
            this.dgvLichSu.ReadOnly = true;
            this.dgvLichSu.Size = new System.Drawing.Size(348, 130);
            this.colSoHD.DataPropertyName = "SoHoaDon";
            this.colSoHD.FillWeight = 40F;
            this.colSoHD.HeaderText = "Số HĐ";
            this.colSoHD.Name = "colSoHD";
            styleNgay.Format = "dd/MM/yyyy";
            this.colNgay.DataPropertyName = "NgayLap";
            this.colNgay.DefaultCellStyle = styleNgay;
            this.colNgay.FillWeight = 32F;
            this.colNgay.HeaderText = "Ngày";
            this.colNgay.Name = "colNgay";
            styleTien.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            styleTien.Format = "N0";
            this.colTongTien.DataPropertyName = "TongThanhToan";
            this.colTongTien.DefaultCellStyle = styleTien;
            this.colTongTien.FillWeight = 36F;
            this.colTongTien.HeaderText = "Tổng tiền";
            this.colTongTien.Name = "colTongTien";

            // ----- Nút thao tác -----
            this.btnThem.Location = new System.Drawing.Point(700, 548);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(120, 40);
            this.btnThem.Text = "Thêm mới";
            this.btnLuu.Location = new System.Drawing.Point(830, 548);
            this.btnLuu.Name = "btnLuu";
            this.btnLuu.Size = new System.Drawing.Size(100, 40);
            this.btnLuu.Text = "Lưu";
            this.btnXoa.Location = new System.Drawing.Point(940, 548);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(100, 40);
            this.btnXoa.Text = "Xóa";

            // FrmKhachHang
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1100, 610);
            this.Controls.Add(this.lblTieuDe);
            this.Controls.Add(this.lblTimKiem);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.dgvKhachHang);
            this.Controls.Add(this.btnTrangTruoc);
            this.Controls.Add(this.lblTrang);
            this.Controls.Add(this.btnTrangSau);
            this.Controls.Add(this.pnlHoSo);
            this.Controls.Add(this.pnlLichSu);
            this.Controls.Add(this.btnThem);
            this.Controls.Add(this.btnLuu);
            this.Controls.Add(this.btnXoa);
            this.Name = "FrmKhachHang";
            this.Text = "Quản lý khách hàng";

            ((System.ComponentModel.ISupportInitialize)(this.dgvKhachHang)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvLichSu)).EndInit();
            this.pnlHoSo.ResumeLayout(false);
            this.pnlHoSo.PerformLayout();
            this.pnlLichSu.ResumeLayout(false);
            this.pnlLichSu.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Label lblTimKiem;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DataGridView dgvKhachHang;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHoTen;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSDT;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDiem;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLanMua;
        private System.Windows.Forms.Button btnTrangTruoc;
        private System.Windows.Forms.Label lblTrang;
        private System.Windows.Forms.Button btnTrangSau;
        private System.Windows.Forms.Panel pnlHoSo;
        private System.Windows.Forms.Label lblHoSo;
        private System.Windows.Forms.Label lblHoTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblSDT;
        private System.Windows.Forms.TextBox txtSDT;
        private System.Windows.Forms.Label lblNgaySinh;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGioiTinh;
        private System.Windows.Forms.ComboBox cboGioiTinh;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.Label lblDiemNhan;
        private System.Windows.Forms.Label lblDiem;
        private System.Windows.Forms.Panel pnlLichSu;
        private System.Windows.Forms.Label lblLichSu;
        private System.Windows.Forms.DataGridView dgvLichSu;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSoHD;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNgay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTongTien;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnXoa;
    }
}