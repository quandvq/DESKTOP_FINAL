// Control VMenuButton
// Chức năng:
// - Nút menu ở sidebar của màn hình chính, tự áp style theo trạng thái Active bằng ThemeManager.
// - Màu, font, kiểu viền không ghi vào Designer; Designer chỉ lưu Active, vị trí, kích thước, Tag.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Nút menu V-Pharma: Active = true là mục đang chọn.
    [ToolboxItem(true)]
    public class VMenuButton : Button
    {
        private bool _active;

        // Tạo nút menu ở trạng thái chưa chọn, không neo (Dock = None) để Designer tự đặt vị trí.
        public VMenuButton()
        {
            ThemeManager.StyleMenuButton(this, false);
            Dock = DockStyle.None;
        }

        // Trạng thái đang chọn; đổi trạng thái chỉ đổi màu, giữ nguyên vị trí, kích thước, lề.
        [Category("V-Pharma")]
        [Description("Mục menu đang được chọn.")]
        [DefaultValue(false)]
        public bool Active
        {
            get { return _active; }
            set
            {
                _active = value;
                DockStyle neo = Dock;
                Size kichThuoc = Size;
                Padding le = Padding;
                ThemeManager.StyleMenuButton(this, value);
                Dock = neo;
                Size = kichThuoc;
                Padding = le;
            }
        }

        // Màu nền do Active quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        // Màu chữ do Active quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set { base.ForeColor = value; }
        }

        // Font do ThemeManager quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Font Font
        {
            get { return base.Font; }
            set { base.Font = value; }
        }

        // Kiểu viền phẳng cố định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FlatStyle FlatStyle
        {
            get { return base.FlatStyle; }
            set { base.FlatStyle = value; }
        }

        // Màu khi rê chuột do Active quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FlatButtonAppearance FlatAppearance
        {
            get { return base.FlatAppearance; }
        }

        // Chữ canh trái là mặc định của nút menu; chỉ lưu vào Designer khi khác mặc định.
        [DefaultValue(ContentAlignment.MiddleLeft)]
        public override ContentAlignment TextAlign
        {
            get { return base.TextAlign; }
            set { base.TextAlign = value; }
        }

        // Icon canh trái là mặc định của nút menu; chỉ lưu vào Designer khi khác mặc định.
        [DefaultValue(ContentAlignment.MiddleLeft)]
        public new ContentAlignment ImageAlign
        {
            get { return base.ImageAlign; }
            set { base.ImageAlign = value; }
        }

        // Icon đứng trước chữ là mặc định của nút menu; chỉ lưu vào Designer khi khác mặc định.
        [DefaultValue(TextImageRelation.ImageBeforeText)]
        public new TextImageRelation TextImageRelation
        {
            get { return base.TextImageRelation; }
            set { base.TextImageRelation = value; }
        }

        // Lề trái 14px là mặc định của nút menu; chỉ lưu vào Designer khi khác mặc định.
        [DefaultValue(typeof(Padding), "14, 0, 0, 0")]
        public new Padding Padding
        {
            get { return base.Padding; }
            set { base.Padding = value; }
        }

        // Con trỏ bàn tay là mặc định của nút menu; chỉ lưu vào Designer khi khác mặc định.
        public override Cursor Cursor
        {
            get { return base.Cursor; }
            set { base.Cursor = value; }
        }

        // Designer gọi hàm này để biết có cần lưu Cursor không.
        private bool ShouldSerializeCursor()
        {
            return Cursor != Cursors.Hand;
        }

        // Nút Reset trong cửa sổ Properties đưa Cursor về bàn tay.
        private void ResetCursor()
        {
            Cursor = Cursors.Hand;
        }

        // Luôn tự tô màu nền, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool UseVisualStyleBackColor
        {
            get { return base.UseVisualStyleBackColor; }
            set { base.UseVisualStyleBackColor = value; }
        }
    }
}
