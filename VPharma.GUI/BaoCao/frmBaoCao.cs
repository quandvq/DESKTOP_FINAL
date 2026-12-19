using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;
using VPharma.BLL;

namespace VPharma.GUI.BaoCao
{
    public partial class frmBaoCao : ModuleFormBase
    {
        private readonly BaoCaoBLL _bll = new BaoCaoBLL();

        private string _tenFile = "BaoCao";   // tên gợi ý khi xuất file

        public frmBaoCao()
        {
            InitializeComponent();
            CaiDatDieuKhien();

            lstLoaiBaoCao.DrawItem += lstLoaiBaoCao_DrawItem;
            btnXemBaoCao.Click += btnXemBaoCao_Click;
            btnXuat.Click += btnXuat_Click;
            btnIn.Click += btnIn_Click;
            lstLoaiBaoCao.SelectedIndexChanged += lstLoaiBaoCao_SelectedIndexChanged;
        }

        private void CaiDatDieuKhien()
        {
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDenNgay.Value = DateTime.Today;

            cboGomTheo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGomTheo.Items.Clear();
            cboGomTheo.Items.Add("Ngày");
            cboGomTheo.Items.Add("Tháng");
            cboGomTheo.SelectedIndex = 1;

            lstLoaiBaoCao.DrawMode = DrawMode.OwnerDrawFixed;
            lstLoaiBaoCao.ItemHeight = 40;
            lstLoaiBaoCao.SelectedIndex = 0;

            // chỉ xuất và in được sau khi đã xem báo cáo
            btnXuat.Enabled = false;
            btnIn.Enabled = false;
        }

        protected override void ApplyTheme()
        {
            ThemeManager.StyleButton(btnXemBaoCao, ThemeManager.ButtonKind.Primary);

            ThemeManager.StylePageTitle(label1);
            ThemeManager.StyleSectionTitle(label2);
            ThemeManager.StyleSectionTitle(label3);
            foreach (var lbl in new[] { label4, label5, label6 })
                ThemeManager.StyleCaption(lbl);
            lstLoaiBaoCao.Font = ThemeManager.NoteBoldFont;
        }

        private void lstLoaiBaoCao_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            bool chon = (e.State & DrawItemState.Selected) != 0;

            // Cùng màu với dòng đang chọn của menu bên trái
            Color mauNen = chon ? ThemeManager.MenuActiveBackground : ThemeManager.Surface;
            Color mauChu = chon ? ThemeManager.MenuActiveText : ThemeManager.TextMain;

            using (SolidBrush co = new SolidBrush(mauNen))
                e.Graphics.FillRectangle(co, e.Bounds);

            TextRenderer.DrawText(e.Graphics, lstLoaiBaoCao.Items[e.Index].ToString(), e.Font,
                e.Bounds, mauChu, TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }

        
        private void lstLoaiBaoCao_SelectedIndexChanged(object sender, EventArgs e)
        {
            int loai = lstLoaiBaoCao.SelectedIndex;
            bool canNgay = loai != 3;   

            dtpTuNgay.Enabled = canNgay;
            dtpDenNgay.Enabled = canNgay;
            cboGomTheo.Enabled = loai == 0;
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime tu = dtpTuNgay.Value;
                DateTime den = dtpDenNgay.Value;
                string ky = string.Format("Từ {0:dd/MM/yyyy} đến {1:dd/MM/yyyy}", tu, den);

                switch (lstLoaiBaoCao.SelectedIndex)
                {
                    case 0:
                        bool theoThang = cboGomTheo.Text == "Tháng";
                        HienBaoCao("rptDoanhThu", "dsDoanhThu", _bll.LayDoanhThu(tu, den, theoThang),
                            "BÁO CÁO DOANH THU THEO " + (theoThang ? "THÁNG" : "NGÀY"), ky);
                        break;
                    case 1:
                        HienBaoCao("rptNhanVien", "dsNhanVien", _bll.LayTheoNhanVien(tu, den),
                            "BÁO CÁO DOANH SỐ THEO NHÂN VIÊN", ky);
                        break;
                    case 2:
                        HienBaoCao("rptBanChay", "dsBanChay", _bll.LayBanChay(tu, den),
                            "20 SẢN PHẨM BÁN CHẠY NHẤT", ky);
                        break;
                    case 3:
                        HienBaoCao("rptTonKho", "dsTonKho", _bll.LayTonKho(),
                            "TỒN KHO VÀ HÀNG SẮP HẾT HẠN",
                            string.Format("Tính đến ngày {0:dd/MM/yyyy}", DateTime.Today));
                        break;
                    case 4:
                        HienBaoCao("rptNhapHang", "dsNhapHang", _bll.LayNhapHang(tu, den),
                            "BÁO CÁO NHẬP HÀNG THEO NHÀ CUNG CẤP", ky);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không xem được báo cáo: " + LayLoiGoc(ex));
            }
        }

       
        private void HienBaoCao(string tenFile, string tenDataSet, IEnumerable duLieu, string tieuDe, string ky)
        {
            rpvBaoCao.Reset();   
            rpvBaoCao.LocalReport.ReportPath =
                Path.Combine(Application.StartupPath, "BaoCao", tenFile + ".rdlc");
            rpvBaoCao.LocalReport.DataSources.Add(new ReportDataSource(tenDataSet, duLieu));
            rpvBaoCao.LocalReport.SetParameters(new ReportParameter("TieuDe", tieuDe));
            rpvBaoCao.LocalReport.SetParameters(new ReportParameter("KyBaoCao", ky));
            rpvBaoCao.RefreshReport();

            _tenFile = tenFile.Substring(3);  
            btnXuat.Enabled = true;
            btnIn.Enabled = true;
        }

        private void btnIn_Click(object sender, EventArgs e)
        {
            rpvBaoCao.PrintDialog();
        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog hop = new SaveFileDialog())
            {
                hop.Filter = "PDF (*.pdf)|*.pdf|Excel (*.xlsx)|*.xlsx";
                hop.FileName = _tenFile;
                if (hop.ShowDialog() != DialogResult.OK) return;

                try
                {
                    string kieu = hop.FilterIndex == 1 ? "PDF" : "EXCELOPENXML";
                    File.WriteAllBytes(hop.FileName, rpvBaoCao.LocalReport.Render(kieu));
                    MessageBox.Show("Đã xuất file.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Không xuất được file: " + LayLoiGoc(ex));
                }
            }
        }

       
        private static string LayLoiGoc(Exception ex)
        {
            while (ex.InnerException != null) ex = ex.InnerException;
            return ex.Message;
        }
    }
}
