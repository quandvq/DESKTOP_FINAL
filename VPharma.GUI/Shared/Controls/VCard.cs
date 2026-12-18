// Control VCard
// Chức năng:
// - Thẻ KPI dùng chung của V-Pharma: tiêu đề, giá trị lớn, dòng chú thích phía dưới.
// - Tự tạo 3 nhãn bên trong, áp style bằng ThemeManager.StyleKpiCard, vẽ viền 1px màu ThemeManager.Border.
// - Bấm vào bất kỳ nhãn nào bên trong cũng kích hoạt sự kiện Click của thẻ.
// - Designer chỉ lưu TieuDe, GiaTri, ChuThich, vị trí; 3 nhãn bên trong không ghi vào Designer.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Thẻ KPI V-Pharma. Dùng ControlDesigner để Designer không cho kéo control khác vào trong
    // và không ghi 3 nhãn nội bộ vào file .Designer.cs.
    [ToolboxItem(true)]
    [Designer("System.Windows.Forms.Design.ControlDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
    public class VCard : Panel
    {
        private readonly Label _lblTieuDe;
        private readonly Label _lblGiaTri;
        private readonly Label _lblChuThich;

        // Tạo thẻ cùng 3 nhãn bên trong và áp style chung.
        public VCard()
        {
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, true);

            _lblTieuDe = new Label { Dock = DockStyle.Top, Height = 22 };
            _lblGiaTri = new Label { Dock = DockStyle.Top, Height = 44 };
            _lblChuThich = new Label
            {
                Dock = DockStyle.Bottom,
                Height = 24,
                Font = ThemeManager.StatusFont,
                BackColor = ThemeManager.HeaderBackground,
                ForeColor = ThemeManager.TextMuted,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(6, 0, 0, 0)
            };

            ThemeManager.StyleKpiCard(this, _lblTieuDe, _lblGiaTri);
            // Viền vẽ trong OnPaint bằng màu Border thay cho viền hệ thống.
            base.BorderStyle = BorderStyle.None;

            Controls.Add(_lblChuThich);
            Controls.Add(_lblGiaTri);
            Controls.Add(_lblTieuDe);

            _lblTieuDe.Click += NhanCon_Click;
            _lblGiaTri.Click += NhanCon_Click;
            _lblChuThich.Click += NhanCon_Click;
        }

        // Tiêu đề thẻ, ví dụ "Doanh thu hôm nay".
        [Category("V-Pharma")]
        [Description("Tiêu đề thẻ.")]
        [DefaultValue("")]
        public string TieuDe
        {
            get { return _lblTieuDe.Text; }
            set { _lblTieuDe.Text = value; }
        }

        // Giá trị hiển thị lớn, ví dụ "0 đ".
        [Category("V-Pharma")]
        [Description("Giá trị hiển thị chữ lớn.")]
        [DefaultValue("")]
        public string GiaTri
        {
            get { return _lblGiaTri.Text; }
            set { _lblGiaTri.Text = value; }
        }

        // Dòng chú thích nhỏ phía dưới, ví dụ "Đang tải...".
        [Category("V-Pharma")]
        [Description("Dòng chú thích phía dưới thẻ.")]
        [DefaultValue("")]
        public string ChuThich
        {
            get { return _lblChuThich.Text; }
            set { _lblChuThich.Text = value; }
        }

        // Nhãn giá trị, dùng ở code để đổi màu chữ theo mức cảnh báo.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Label NhanGiaTri
        {
            get { return _lblGiaTri; }
        }

        // Nhãn chú thích, dùng ở code để tô màu nền theo mức cảnh báo.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Label NhanChuThich
        {
            get { return _lblChuThich; }
        }

        // Màu nền lấy từ ThemeManager, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        // Viền luôn vẽ trong OnPaint, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new BorderStyle BorderStyle
        {
            get { return base.BorderStyle; }
            set { base.BorderStyle = value; }
        }

        // Lề trong 16px là mặc định của thẻ; chỉ lưu vào Designer khi khác mặc định.
        [DefaultValue(typeof(Padding), "16, 16, 16, 16")]
        public new Padding Padding
        {
            get { return base.Padding; }
            set { base.Padding = value; }
        }

        // Vẽ viền 1px màu ThemeManager.Border quanh thẻ.
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (var but = new Pen(ThemeManager.Border, 1f))
            {
                e.Graphics.DrawRectangle(but, 0, 0, Width - 1, Height - 1);
            }
        }

        // Đổi con trỏ chuột của thẻ thì 3 nhãn bên trong đổi theo.
        protected override void OnCursorChanged(EventArgs e)
        {
            base.OnCursorChanged(e);
            _lblTieuDe.Cursor = Cursor;
            _lblGiaTri.Cursor = Cursor;
            _lblChuThich.Cursor = Cursor;
        }

        // Bấm vào nhãn bên trong thì coi như bấm vào thẻ.
        private void NhanCon_Click(object sender, EventArgs e)
        {
            OnClick(e);
        }
    }
}
