using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VPharma.BLL;
using VPharma.DTO;

namespace VPharma.GUI
{
    // Form Bán hàng implement interface này để FrmChinh cảnh báo nếu còn đơn chưa thanh toán khi Đăng xuất
    public interface IFormCoDonChuaThanhToan
    {
        bool ConDonChuaThanhToan();
    }

    public partial class FrmChinh : Form
    {
        private readonly DashboardBLL _dashboardBLL = new DashboardBLL();
        private readonly NguoiDungHienTaiDTO _nguoiDung;
        private List<DoanhThuNgayDTO> _dsDoanhThu7Ngay = new List<DoanhThuNgayDTO>();
        private Form _formConDangMo = null;
        private Button _nutMenuDangChon = null;
        private bool _dangDangXuat = false;
        // Bảng ánh xạ mã chức năng với Form tương ứng
        private readonly Dictionary<string, Tuple<string, string, Func<Form>>> _bangMenu =
            new Dictionary<string, Tuple<string, string, Func<Form>>>
        {
            { "BAN_HANG",     Tuple.Create<string, string, Func<Form>>("FrmBanHang", "Bán hàng", null) },
            { "HOA_DON",      Tuple.Create<string, string, Func<Form>>("FrmHoaDon", "Tra cứu hóa đơn", null) },
            { "TRA_HANG",     Tuple.Create<string, string, Func<Form>>("FrmTraHang", "Khách trả hàng", null) },
            { "KHACH_HANG",   Tuple.Create<string, string, Func<Form>>("FrmKhachHang", "Quản lý khách hàng", null) },
            { "NHAP_KHO",     Tuple.Create<string, string, Func<Form>>("FrmNhapKho", "Lập phiếu nhập kho", null) },
            { "TON_KHO",      Tuple.Create<string, string, Func<Form>>("FrmTonKho", "Tồn kho và cảnh báo", null) },
            { "XUAT_HUY",     Tuple.Create<string, string, Func<Form>>("FrmXuatHuy", "Lập phiếu xuất hủy", null) },
            { "NHA_CUNG_CAP", Tuple.Create<string, string, Func<Form>>("FrmNhaCungCap", "Nhà cung cấp", null) },
            { "SP_TRA_CUU",   Tuple.Create<string, string, Func<Form>>("FrmSanPham", "Quản lý sản phẩm", null) },
            { "DANH_MUC",     Tuple.Create<string, string, Func<Form>>("FrmDanhMuc", "Quản lý danh mục", null) },
            { "KM_XEM",       Tuple.Create<string, string, Func<Form>>("FrmKhuyenMai", "Khuyến mãi và voucher", null) },
            { "NHAN_VIEN",    Tuple.Create<string, string, Func<Form>>("FrmNhanVien", "Quản lý nhân viên", null) },
            { "PHAN_QUYEN",   Tuple.Create<string, string, Func<Form>>("FrmPhanQuyen", "Phân quyền chức năng", null) },
            { "BAO_CAO",      Tuple.Create<string, string, Func<Form>>("FrmBaoCao", "Báo cáo thống kê", null) }
        };

        // Constructor mặc định dùng để chạy thử trực tiếp khi chưa ghép FrmDangNhap
        public FrmChinh() : this(new NguoiDungHienTaiDTO
        {
            MaNhanVien = 1,
            HoTen = "Trần Thị Thu Hà",
            MaVaiTro = 1,
            TenVaiTro = "Chủ nhà thuốc",
            TenDangNhap = "chunhathuoc"
        })
        {
        }

        // Constructor nhận thông tin nhân viên từ FrmDangNhap
        public FrmChinh(NguoiDungHienTaiDTO nguoiDung)
        {
            InitializeComponent();
            _nguoiDung = nguoiDung;
        }

        private void FrmChinh_Load(object sender, EventArgs e)
        {
            // Nạp quyền thực tế từ bảng PhanQuyen nếu chưa có sẵn
            if (_nguoiDung.DanhSachMaQuyen == null || _nguoiDung.DanhSachMaQuyen.Count == 0)
            {
                var kqQuyen = _dashboardBLL.LayQuyenTheoVaiTro(_nguoiDung.MaVaiTro);
                if (kqQuyen.Success && kqQuyen.Data != null)
                    _nguoiDung.DanhSachMaQuyen = kqQuyen.Data;
            }

            lblNguoiDung.Text = _nguoiDung.TenVaiTro + " - " + _nguoiDung.HoTen;
            // Cập nhật thông tin kết nối máy chủ
            tsslMayChu.Text = _dashboardBLL.LayThongTinKetNoi();
            ApDungPhanQuyen();

            if (_nguoiDung.CoQuyen("DASHBOARD"))
                HienThiDashboard();
            else
                MoChucNangTheoMa("BAN_HANG", btnMenuBanHang);
        }

        // ================= PHÂN QUYỀN MENU =================
        private void ApDungPhanQuyen()
        {
            foreach (Control ctrl in flpMenu.Controls)
            {
                var btn = ctrl as Button;
                if (btn == null || !(btn.Tag is string)) continue;

                string maCode = (string)btn.Tag;
                bool duocPhep = _nguoiDung.CoQuyen(maCode);
                btn.Enabled = duocPhep;
                btn.Visible = duocPhep;
            }

            bool duocDoiMatKhau = _nguoiDung.CoQuyen("DOI_MAT_KHAU");
            btnMenuDoiMatKhau.Enabled = duocDoiMatKhau;
            btnMenuDoiMatKhau.Visible = duocDoiMatKhau;
        }

        // ================= DASHBOARD TỔNG QUAN =================
        private void TaiDuLieuDashboard()
        {
            var kqThongKe = _dashboardBLL.LayThongKeTongQuan();
            if (!kqThongKe.Success)
            {
                UiHelpers.ShowWarning(kqThongKe.Message);
                return;
            }

            DashboardThongKeDTO tk = kqThongKe.Data;
            lblDoanhThuVal.Text = string.Format("{0:N0} đ", tk.DoanhThuHomNay);
            string dau = tk.PhanTramSoVoiHomQua >= 0 ? "+" : "";
            lblDoanhThuSub.Text = string.Format("{0}{1:0}% so với hôm qua", dau, tk.PhanTramSoVoiHomQua);
            ToMauTagKpi(lblDoanhThuSub, tk.PhanTramSoVoiHomQua >= 0 ? 0 : 3);

            lblHoaDonVal.Text = tk.SoHoaDonHomNay.ToString();
            lblHoaDonSub.Text = tk.SoKhachMoiHomNay + " khách mới";
            ToMauTagKpi(lblHoaDonSub, -1); // Xanh dương nhạt

            lblSapHetHangVal.Text = tk.SoSanPhamSapHetHang + " sản phẩm";
            lblSapHetHangSub.Text = tk.SoSanPhamSapHetHang > 0
                ? "Tồn ≤ mức tối thiểu (bấm để xem)"
                : "Đủ tồn kho an toàn";
            ToMauTagKpi(lblSapHetHangSub, tk.SoSanPhamSapHetHang > 0 ? 2 : 0);

            lblSapHetHanVal.Text = tk.SoLoSapHetHan + " lô";
            lblSapHetHanSub.Text = string.Format("≤ {0} ngày, {1} lô đã hết hạn", tk.NgayCanhBao, tk.SoLoDaHetHan);
            int mauHan = tk.SoLoDaHetHan > 0 ? 1 : (tk.SoLoSapHetHan > 0 ? 3 : 0);
            ToMauTagKpi(lblSapHetHanSub, mauHan);

            var kqBieuDo = _dashboardBLL.LayDoanhThu7NgayGanNhat();
            if (kqBieuDo.Success) { _dsDoanhThu7Ngay = kqBieuDo.Data; pnlBieuDo.Invalidate(); }
            else UiHelpers.ShowWarning(kqBieuDo.Message);

            var kqCanhBao = _dashboardBLL.LayDanhSachCanhBaoKho();
            if (kqCanhBao.Success) dgvCanhBaoKho.DataSource = kqCanhBao.Data;
            else UiHelpers.ShowWarning(kqCanhBao.Message);
        }

        // 0 = xanh lá, 1 = đỏ, 2 = cam, 3 = vàng, -1 = xanh dương nhạt
        private void ToMauTagKpi(Label lbl, int mucDo)
        {
            switch (mucDo)
            {
                case 0:
                    lbl.BackColor = ThemeManager.SuccessBackground;
                    lbl.ForeColor = ThemeManager.Success;
                    break;
                case 1:
                    lbl.BackColor = ThemeManager.DangerBackground;
                    lbl.ForeColor = ThemeManager.Danger;
                    break;
                case 2:
                    lbl.BackColor = Color.FromArgb(255, 222, 190);
                    lbl.ForeColor = Color.FromArgb(175, 70, 0);
                    break;
                case 3:
                    lbl.BackColor = ThemeManager.WarningBackground;
                    lbl.ForeColor = ThemeManager.Warning;
                    break;
                default:
                    lbl.BackColor = ThemeManager.MenuActiveBackground;
                    lbl.ForeColor = ThemeManager.MenuActiveText;
                    break;
            }
        }

        private void HienThiDashboard()
        {
            DongFormConHienTai();
            pnlDashboard.Visible = true;
            pnlDashboard.BringToFront();
            lblTieuDeTrang.Text = "Tổng quan";
            DanhDauMenuDangChon(btnMenuDashboard);
            TaiDuLieuDashboard();
        }

        // ================= MỞ FORM RỖNG THEO MENU (CHỜ GHÉP MODULE) =================
        private void MoChucNangTheoMa(string maCode, Button nutMenu)
        {
            Tuple<string, string, Func<Form>> muc;

            if (!_bangMenu.TryGetValue(maCode, out muc))
                return;

            // Khi có Form thật, thay null trong Dictionary bằng () => new FrmXxx()
            Form frmCon = muc.Item3 != null
                ? muc.Item3()
                : TaoFormRong(muc.Item1, muc.Item2, null);

            MoFormCon(frmCon, muc.Item2, nutMenu);
        }

        // Mở FrmTonKho kèm bộ lọc khi bấm vào cảnh báo trên Dashboard
        private void MoTonKhoDaLoc(string loaiCanhBao, string tuKhoa)
        {
            // Kiểm tra quyền truy cập chức năng tồn kho
            if (!_nguoiDung.CoQuyen("TON_KHO"))
            {
                UiHelpers.ShowWarning("Bạn không có quyền xem Tồn kho và cảnh báo.");
                return;
            }

            string moTaLoc = string.Format(
                "Bộ lọc truyền từ Dashboard: [{0}] | Từ khóa: [{1}]",
                loaiCanhBao,
                string.IsNullOrEmpty(tuKhoa) ? "Tất cả" : tuKhoa
            );

            Form frm = TaoFormRong("FrmTonKho", "Tồn kho và cảnh báo", moTaLoc);

            MoFormCon(frm, "Tồn kho và cảnh báo", btnMenuTonKho);
        }

        private Form TaoFormRong(string tenFormCanThay, string tieuDe, string ghiChuThem)
        {
            var frm = new Form
            {
                BackColor = ThemeManager.Surface,
                Text = tieuDe
            };

            string noiDung = tieuDe + "\n\nForm rỗng — Thay thế bằng " + tenFormCanThay + " tại đây.";
            if (!string.IsNullOrEmpty(ghiChuThem))
                noiDung += "\n\n" + ghiChuThem;

            var lbl = new Label
            {
                Text = noiDung,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = ThemeManager.PageTitleFont,
                ForeColor = ThemeManager.TextMuted
            };

            frm.Controls.Add(lbl);
            return frm;
        }

        private void MoFormCon(Form frmCon, string tieuDe, Button nutMenu)
        {
            DongFormConHienTai();
            pnlDashboard.Visible = false;

            _formConDangMo = frmCon;
            frmCon.TopLevel = false;
            frmCon.FormBorderStyle = FormBorderStyle.None;
            frmCon.Dock = DockStyle.Fill;

            pnlDesktop.Controls.Add(frmCon);
            frmCon.BringToFront();
            frmCon.Show();

            lblTieuDeTrang.Text = tieuDe;
            if (nutMenu != null) DanhDauMenuDangChon(nutMenu);
        }

        private void DongFormConHienTai()
        {
            if (_formConDangMo != null)
            {
                pnlDesktop.Controls.Remove(_formConDangMo);
                _formConDangMo.Close();
                _formConDangMo.Dispose();
                _formConDangMo = null;
            }
        }

        private void DanhDauMenuDangChon(Button btnMoi)
        {
            DatTrangThaiNutMenu(_nutMenuDangChon, false);

            _nutMenuDangChon = btnMoi;

            DatTrangThaiNutMenu(_nutMenuDangChon, true);
        }

        private void DatTrangThaiNutMenu(Button btn, bool dangChon)
        {
            if (btn == null)
                return;

            ThemeManager.StyleMenuButton(btn, dangChon);

            btn.Dock = DockStyle.None;
            btn.Width = 224;
            btn.Height = 34;
        }

        // ================= VẼ BIỂU ĐỒ & TÔ MÀU CẢNH BÁO =================
        private void PnlBieuDo_Paint(object sender, PaintEventArgs e)
        {
            if (_dsDoanhThu7Ngay == null || _dsDoanhThu7Ngay.Count == 0) return;

            Graphics g = e.Graphics;
            int w = pnlBieuDo.Width;
            int h = pnlBieuDo.Height;
            int paddingBottom = 30;
            int paddingTop = 20;
            int chieuCaoToiDa = Math.Max(10, h - paddingBottom - paddingTop);

            decimal maxVal = _dsDoanhThu7Ngay.Max(x => x.DoanhThu);
            if (maxVal <= 0) maxVal = 1;

            int soCot = _dsDoanhThu7Ngay.Count;
            int khoangRongMoiCot = w / soCot;
            int rongCot = Math.Min(42, khoangRongMoiCot - 16);

            Font fontChu = ThemeManager.NoteFont; // KHÔNG bọc using vì là biến static dùng chung

            using (var brushCot = new SolidBrush(ThemeManager.Primary))
            using (var brushChu = new SolidBrush(ThemeManager.TextMuted))
            using (var penDuongKe = new Pen(ThemeManager.Border))
            {
                int yDay = h - paddingBottom;
                g.DrawLine(penDuongKe, 8, yDay, w - 8, yDay);

                for (int i = 0; i < soCot; i++)
                {
                    var item = _dsDoanhThu7Ngay[i];
                    int chieuCaoCot = (int)(item.DoanhThu / maxVal * chieuCaoToiDa);
                    if (item.DoanhThu > 0 && chieuCaoCot < 4) chieuCaoCot = 4;

                    int x = i * khoangRongMoiCot + (khoangRongMoiCot - rongCot) / 2;
                    int y = yDay - chieuCaoCot;

                    g.FillRectangle(brushCot, x, y, rongCot, chieuCaoCot);

                    SizeF sz = g.MeasureString(item.ThuHienThi, fontChu);
                    float xText = i * khoangRongMoiCot + (khoangRongMoiCot - sz.Width) / 2;
                    g.DrawString(item.ThuHienThi, fontChu, brushChu, xText, yDay + 6);
                }
            }
        }

        private void DgvCanhBaoKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCanhBaoKho.Rows.Count) return;

            var item = dgvCanhBaoKho.Rows[e.RowIndex].DataBoundItem as CanhBaoKhoDTO;
            if (item == null) return;

            string colName = dgvCanhBaoKho.Columns[e.ColumnIndex].Name;
            if (colName == "colHanDung")
            {
                e.Value = item.HanSuDung.HasValue ? item.HanSuDung.Value.ToString("dd/MM/yyyy") : "—";
                e.FormattingApplied = true;
            }
            else if (colName == "colCanhBao")
            {
                Color nen, chu;
                if (item.MauCanhBao == 1)
                {
                    nen = ThemeManager.DangerBackground;
                    chu = ThemeManager.Danger;
                }
                else if (item.MauCanhBao == 2)
                {
                    nen = Color.FromArgb(255, 222, 190);
                    chu = Color.FromArgb(175, 70, 0);
                }
                else
                {
                    nen = ThemeManager.WarningBackground;
                    chu = ThemeManager.Warning;
                }

                e.CellStyle.BackColor = nen;
                e.CellStyle.ForeColor = chu;
                e.CellStyle.SelectionBackColor = nen;
                e.CellStyle.SelectionForeColor = chu;
                e.CellStyle.Font = ThemeManager.StatusFont;
            }
        }

        // ================= BẤM VÀO CẢNH BÁO MỞ FrmTonKho ĐÃ LỌC =================
        private void CardSapHetHang_Click(object sender, EventArgs e)
        {
            MoTonKhoDaLoc("SAP_HET_HANG", null);
        }

        private void CardSapHetHan_Click(object sender, EventArgs e)
        {
            MoTonKhoDaLoc("SAP_HET_HAN", null);
        }

        private void DgvCanhBaoKho_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var item = UiHelpers.SelectedItem<CanhBaoKhoDTO>(dgvCanhBaoKho);
            if (item == null) return;

            MoTonKhoDaLoc(item.LoaiCanhBao, item.TenSanPham);
        }

        // ================= SỰ KIỆN MENU, ĐỔI MẬT KHẨU & ĐĂNG XUẤT =================
        private void BtnMenuDashboard_Click(object sender, EventArgs e)
        {
            HienThiDashboard();
        }

        private void BtnMenuChucNang_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn != null && btn.Tag is string)
                MoChucNangTheoMa((string)btn.Tag, btn);
        }

        private void BtnDoiMatKhau_Click(object sender, EventArgs e)
        {
            // Khi có FrmDoiMatKhau thật, thay bằng:
            // using (var frm = new FrmDoiMatKhau(_nguoiDung)) { frm.ShowDialog(this); }
            using (var frm = TaoFormRong("FrmDoiMatKhau", "Đổi mật khẩu", null))
            {
                frm.StartPosition = FormStartPosition.CenterParent;
                frm.Size = new Size(520, 420);
                frm.ShowDialog(this);
            }
        }

        private bool KiemTraConDonChuaThanhToan()
        {
            var frmBanHang = _formConDangMo as IFormCoDonChuaThanhToan;
            return frmBanHang != null && frmBanHang.ConDonChuaThanhToan();
        }

        private void BtnDangXuat_Click(object sender, EventArgs e)
        {
            DialogResult xacNhan = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?",
                "V-Pharma",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (xacNhan != DialogResult.Yes) return;

            if (KiemTraConDonChuaThanhToan())
            {
                DialogResult canhBao = MessageBox.Show(
                    "Hiện vẫn còn đơn hàng đang lập chưa thanh toán!\nNếu đăng xuất ngay, dữ liệu đơn hiện tại sẽ bị mất.\n\nBạn vẫn muốn tiếp tục đăng xuất?",
                    "Cảnh báo đơn chưa thanh toán",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (canhBao != DialogResult.Yes) return;
            }

            DongFormConHienTai();
            _dangDangXuat = true;
            this.DialogResult = DialogResult.Retry;
            this.Close();
        }

        private void FrmChinh_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_dangDangXuat && e.CloseReason == CloseReason.UserClosing && KiemTraConDonChuaThanhToan())
            {
                DialogResult rs = MessageBox.Show(
                    "Hiện còn đơn hàng chưa thanh toán. Bạn có chắc muốn thoát?",
                    "Cảnh báo",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (rs != DialogResult.Yes)
                {
                    e.Cancel = true;
                    return;
                }
            }

            DongFormConHienTai();
        }

        private void TmrDongHo_Tick(object sender, EventArgs e)
        {
            tsslThoiGian.Text = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
        }
    }
}