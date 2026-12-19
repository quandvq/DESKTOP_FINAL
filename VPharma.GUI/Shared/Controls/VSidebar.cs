// Control VSidebar
// Chức năng:
// - Thanh bên của màn hình chính: nền chuyển sắc dọc SidebarFrom -> SidebarVia -> SidebarTo
//   (LinearGradientBrush + ColorBlend 3 điểm), chữ mặc định SidebarText.
// - Là khung chứa: kéo logo, nhãn nhóm menu, VMenuButton vào trong bằng Designer.
//   Control con đặt BackColor = Transparent để thấy nền chuyển sắc.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Thanh bên V-Pharma.
    [ToolboxItem(true)]
    public class VSidebar : Panel
    {
        // Tạo thanh bên với nền chuyển sắc.
        public VSidebar()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.ResizeRedraw, true);
            DoubleBuffered = true;
            // Màu nền "đại diện" (giữa dải) cho control con không trong suốt.
            base.BackColor = ThemeManager.SidebarVia;
            base.ForeColor = ThemeManager.SidebarText;
        }

        // Vẽ nền chuyển sắc dọc 3 điểm.
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Rectangle r = ClientRectangle;
            if (r.Width <= 0 || r.Height <= 0) return;

            using (var brush = new LinearGradientBrush(r, ThemeManager.SidebarFrom, ThemeManager.SidebarTo, LinearGradientMode.Vertical))
            {
                var blend = new ColorBlend(3);
                blend.Colors = new[] { ThemeManager.SidebarFrom, ThemeManager.SidebarVia, ThemeManager.SidebarTo };
                blend.Positions = new[] { 0f, 0.5f, 1f };
                brush.InterpolationColors = blend;
                e.Graphics.FillRectangle(brush, r);
            }
        }

        // Đổi kích thước thì vẽ lại cả dải (để control con trong suốt cũng vẽ lại theo).
        protected override void OnResize(EventArgs eventargs)
        {
            base.OnResize(eventargs);
            Invalidate(true);
        }

        // ===== Thuộc tính do V-Pharma quyết định, không lưu vào Designer =====

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set { base.ForeColor = value; }
        }
    }
}
