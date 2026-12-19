// Control VButton
// Chức năng:
// - Nút dùng chung của V-Pharma, tự áp style theo Kind (Primary, Secondary, Danger) bằng ThemeManager.
// - Màu, font, kiểu viền lấy từ ThemeManager nên không ghi vào Designer; Designer chỉ lưu Kind, vị trí, kích thước.
// - Không gọi DAL/BLL, an toàn khi mở bằng View Designer.

using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Nút V-Pharma: chọn kiểu ở thuộc tính Kind trong cửa sổ Properties.
    [ToolboxItem(true)]
    public class VButton : Button
    {
        private ThemeManager.ButtonKind _kind = ThemeManager.ButtonKind.Secondary;

        // Tạo nút với kiểu mặc định Secondary.
        public VButton()
        {
            ThemeManager.StyleButton(this, _kind);
        }

        // Kiểu nút; đổi kiểu thì áp lại style nhưng giữ kích thước và lề đang đặt.
        [Category("V-Pharma")]
        [Description("Kiểu nút: Primary (tô xanh), Secondary (viền xanh), Danger (viền đỏ).")]
        [DefaultValue(ThemeManager.ButtonKind.Secondary)]
        public ThemeManager.ButtonKind Kind
        {
            get { return _kind; }
            set
            {
                _kind = value;
                Size kichThuoc = Size;
                Padding le = Padding;
                ThemeManager.StyleButton(this, value);
                Size = kichThuoc;
                Padding = le;
            }
        }

        // Màu nền do Kind quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }

        // Màu chữ do Kind quyết định, không lưu vào Designer.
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

        // Kiểu viền phẳng do Kind quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FlatStyle FlatStyle
        {
            get { return base.FlatStyle; }
            set { base.FlatStyle = value; }
        }

        // Màu viền, màu khi rê chuột do Kind quyết định, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new FlatButtonAppearance FlatAppearance
        {
            get { return base.FlatAppearance; }
        }

        // Lề trong mặc định của nút V-Pharma (12px hai bên); chỉ lưu vào Designer khi khác mặc định.
        [DefaultValue(typeof(Padding), "12, 0, 12, 0")]
        public new Padding Padding
        {
            get { return base.Padding; }
            set { base.Padding = value; }
        }

        // Con trỏ bàn tay là mặc định của nút V-Pharma; chỉ lưu vào Designer khi khác mặc định.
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

        // Luôn tự tô màu nền theo Kind, không lưu vào Designer.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public new bool UseVisualStyleBackColor
        {
            get { return base.UseVisualStyleBackColor; }
            set { base.UseVisualStyleBackColor = value; }
        }
    }
}
