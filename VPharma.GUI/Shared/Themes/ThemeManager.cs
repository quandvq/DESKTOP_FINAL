// Lớp tiện ích giao diện ThemeManager
// Chức năng:
// - Lưu bảng màu và phông chữ chung của V-Pharma (lấy từ khu vực nhân viên của KTHT_FE_demo)
// - Áp style cho form, nút, ô nhập, bảng, menu bên và thẻ KPI
// - Tô nhãn trạng thái theo giá trị nghiệp vụ

using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using VPharma.DTO;

namespace VPharma.GUI
{
    // Lớp tầng giao diện quản lý màu sắc, phông chữ và style dùng chung cho mọi biểu mẫu.
    public static class ThemeManager
    {
        public static readonly Color Primary = Color.FromArgb(27, 81, 163);
        public static readonly Color PrimaryHover = Color.FromArgb(21, 63, 128);
        public static readonly Color PageBackground = Color.FromArgb(245, 249, 253);
        public static readonly Color Surface = Color.White;
        public static readonly Color TextMain = Color.FromArgb(23, 59, 101);
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);
        // Chữ đậm gần đen, dùng cho nút menu chưa chọn.
        public static readonly Color TextStrong = Color.FromArgb(24, 24, 27);
        public static readonly Color Border = Color.FromArgb(226, 232, 240);
        public static readonly Color HeaderBackground = Color.FromArgb(248, 250, 252);
        // Nền dòng xen kẽ trong bảng.
        public static readonly Color RowAlternate = Color.FromArgb(252, 253, 254);
        public static readonly Color MenuActiveBackground = Color.FromArgb(238, 242, 251);
        public static readonly Color MenuActiveText = Color.FromArgb(45, 86, 163);
        public static readonly Color MenuActiveBar = Color.FromArgb(73, 103, 170);
        public static readonly Color MenuHover = Color.FromArgb(244, 246, 251);
        public static readonly Color Success = Color.FromArgb(22, 116, 73);
        public static readonly Color SuccessBackground = Color.FromArgb(228, 245, 235);
        // Vàng: "sắp hết / cần chú ý" (ví dụ sắp hết hạn, dưới mức tồn tối thiểu, chờ duyệt).
        public static readonly Color Warning = Color.FromArgb(154, 103, 0);
        public static readonly Color WarningBackground = Color.FromArgb(255, 240, 214);
        // Đỏ đậm để chữ đỏ trên nền trắng đủ tương phản (khoảng 5.7:1).
        public static readonly Color Danger = Color.FromArgb(200, 30, 30);
        public static readonly Color DangerBackground = Color.FromArgb(253, 232, 232);
        // Cam: "gấp, cần xử lý ngay" - mức giữa Warning và Danger (ví dụ lô còn <= 30 ngày là hết hạn).
        public static readonly Color Caution = Color.FromArgb(175, 70, 0);
        public static readonly Color CautionBackground = Color.FromArgb(255, 222, 190);

        public static readonly Font BodyFont = new Font("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font NoteFont = new Font("Segoe UI", 9F, FontStyle.Regular);
        public static readonly Font ButtonFont = new Font("Segoe UI Semibold", 10F, FontStyle.Regular);
        public static readonly Font PageTitleFont = new Font("Segoe UI Semibold", 14F, FontStyle.Regular);
        public static readonly Font LargeTitleFont = new Font("Segoe UI Semibold", 18F, FontStyle.Regular);
        public static readonly Font KpiFont = new Font("Segoe UI Semibold", 22F, FontStyle.Regular);
        public static readonly Font StatusFont = new Font("Segoe UI Semibold", 8.5F, FontStyle.Regular);
        // Nhãn chú thích nhỏ phía trên ô nhập (ví dụ "Số hóa đơn gốc").
        public static readonly Font CaptionFont = new Font("Segoe UI Semibold", 8F, FontStyle.Regular);
        public static readonly Font NoteBoldFont = new Font("Segoe UI Semibold", 9F, FontStyle.Regular);
        public static readonly Font BodyBoldFont = new Font("Segoe UI Semibold", 10F, FontStyle.Regular);
        public static readonly Font SectionTitleFont = new Font("Segoe UI Semibold", 11F, FontStyle.Regular);
        // Số tiền lớn (Khách phải trả, Tổng tiền hoàn).
        public static readonly Font AmountFont = new Font("Segoe UI Semibold", 16F, FontStyle.Regular);

        // Áp nền, phông chữ cho biểu mẫu rồi duyệt toàn bộ điều khiển con để áp style theo loại.
        public static void ApplyForm(Form form)
        {
            if (form == null) return;

            form.BackColor = PageBackground;
            form.ForeColor = TextMain;
            form.Font = BodyFont;
            ApplyChildren(form.Controls);
        }

        // Duyệt đệ quy các điều khiển con và áp style mặc định theo loại điều khiển.
        private static void ApplyChildren(Control.ControlCollection controls)
        {
            foreach (Control c in controls)
            {
                if (c is VMenuButton)
                {
                    // Nút menu tự giữ style theo Active.
                }
                else if (c is VButton)
                {
                    StyleButton((Button)c, ((VButton)c).Kind);
                }
                else if (c is Button)
                {
                    StyleButton((Button)c, ButtonKind.Secondary);
                }
                else if (c is TextBox)
                {
                    StyleTextBox((TextBox)c);
                }
                else if (c is ComboBox)
                {
                    StyleComboBox((ComboBox)c);
                }
                else if (c is DateTimePicker)
                {
                    StyleDateTimePicker((DateTimePicker)c);
                }
                else if (c is NumericUpDown)
                {
                    StyleNumericUpDown((NumericUpDown)c);
                }
                else if (c is CheckBox || c is RadioButton)
                {
                    ((ButtonBase)c).FlatStyle = FlatStyle.Flat;
                    c.ForeColor = TextMain;
                }
                else if (c is ListBox)
                {
                    var list = (ListBox)c;
                    list.BorderStyle = BorderStyle.FixedSingle;
                    list.BackColor = Surface;
                    list.ForeColor = TextMain;
                }
                else if (c is TreeView)
                {
                    var tree = (TreeView)c;
                    tree.BorderStyle = BorderStyle.FixedSingle;
                    tree.BackColor = Surface;
                    tree.ForeColor = TextMain;
                }
                else if (c is TabControl)
                {
                    StyleTabControl((TabControl)c);
                }
                else if (c is DataGridView)
                {
                    StyleGrid((DataGridView)c);
                }
                else if (c is GroupBox)
                {
                    // Chỉ tiêu đề GroupBox màu nhạt: điều khiển con kế thừa ForeColor của cha nên đặt lại màu chữ chính cho chúng.
                    c.ForeColor = TextMuted;
                    foreach (Control child in c.Controls)
                    {
                        // VTitle tự giữ màu theo Level (Caption màu nhạt).
                        if (child is VTitle) continue;
                        child.ForeColor = TextMain;
                    }
                }

                // Không duyệt vào bên trong bảng (thanh cuộn, ô đang sửa) vì StyleGrid đã lo phần này,
                // và bên trong NumericUpDown (ô sửa bên trong là TextBox, áp StyleTextBox sẽ thành hai lớp viền).
                if (c.HasChildren && !(c is DataGridView) && !(c is NumericUpDown)) ApplyChildren(c.Controls);
            }
        }

        // Kiểu nút: chính (tô xanh), phụ (viền xanh), nguy hiểm (viền đỏ).
        public enum ButtonKind
        {
            Primary,
            Secondary,
            Danger
        }

        // Kiểu đã áp cho từng nút, để bật lại (Enabled = true) thì tô lại đúng kiểu cũ.
        // Dùng ConditionalWeakTable để nút bị hủy không bị giữ lại trong bộ nhớ.
        private sealed class KieuNut
        {
            public ButtonKind Kind;
        }

        private static readonly ConditionalWeakTable<Button, KieuNut> _kieuNut = new ConditionalWeakTable<Button, KieuNut>();

        // Áp style cho nút theo kiểu chính, phụ hoặc nguy hiểm.
        // Không đổi chiều cao hay lề: nút giữ kích thước đặt trong Designer, chỉ không thấp hơn 36px.
        // Nút bị vô hiệu hóa (Enabled = false) hiện nền xám nhạt, viền xám; bật lại thì về đúng kiểu cũ.
        public static void StyleButton(Button button, ButtonKind kind)
        {
            if (button == null) return;

            _kieuNut.GetValue(button, b => new KieuNut()).Kind = kind;

            // Gỡ rồi gắn lại để mỗi nút chỉ có đúng một handler dù StyleButton được gọi nhiều lần.
            button.EnabledChanged -= Nut_EnabledChanged;
            button.EnabledChanged += Nut_EnabledChanged;

            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.Font = ButtonFont;
            button.MinimumSize = new Size(0, 36);
            button.Cursor = Cursors.Hand;
            button.FlatAppearance.BorderSize = 1;

            ApMauNut(button, kind);
        }

        // Nút đổi trạng thái bật/tắt: tô lại theo kiểu đã lưu.
        private static void Nut_EnabledChanged(object sender, EventArgs e)
        {
            var button = sender as Button;
            KieuNut kieu;
            if (button != null && _kieuNut.TryGetValue(button, out kieu)) ApMauNut(button, kieu.Kind);
        }

        // Tô màu nền, chữ, viền của nút theo kiểu và trạng thái Enabled.
        private static void ApMauNut(Button button, ButtonKind kind)
        {
            if (!button.Enabled)
            {
                button.BackColor = HeaderBackground;
                button.ForeColor = TextMuted;
                button.FlatAppearance.BorderColor = Border;
                button.FlatAppearance.MouseOverBackColor = HeaderBackground;
                button.FlatAppearance.MouseDownBackColor = HeaderBackground;
                return;
            }

            if (kind == ButtonKind.Primary)
            {
                button.BackColor = Primary;
                button.ForeColor = Color.White;
                button.FlatAppearance.BorderColor = Primary;
                button.FlatAppearance.MouseOverBackColor = PrimaryHover;
                button.FlatAppearance.MouseDownBackColor = PrimaryHover;
            }
            else if (kind == ButtonKind.Danger)
            {
                button.BackColor = Surface;
                button.ForeColor = Danger;
                button.FlatAppearance.BorderColor = Danger;
                button.FlatAppearance.MouseOverBackColor = DangerBackground;
                button.FlatAppearance.MouseDownBackColor = DangerBackground;
            }
            else
            {
                button.BackColor = Surface;
                button.ForeColor = Primary;
                button.FlatAppearance.BorderColor = Primary;
                button.FlatAppearance.MouseOverBackColor = MenuActiveBackground;
                button.FlatAppearance.MouseDownBackColor = MenuActiveBackground;
            }
        }

        // Áp style cho ô nhập: viền mảnh, nền trắng, phông nội dung.
        public static void StyleTextBox(TextBox textBox)
        {
            if (textBox == null) return;

            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.BackColor = textBox.ReadOnly ? HeaderBackground : Surface;
            textBox.ForeColor = TextMain;
            textBox.Font = BodyFont;
        }

        // Áp style cho ô chọn: phẳng, nền trắng, chữ màu chính.
        public static void StyleComboBox(ComboBox comboBox)
        {
            if (comboBox == null) return;

            comboBox.FlatStyle = FlatStyle.Flat;
            comboBox.BackColor = Surface;
            comboBox.ForeColor = TextMain;
        }

        // Áp style cho ô chọn ngày: phông nội dung, lịch thả xuống cùng màu với ô nhập.
        // Phần ô hiển thị ngày do Windows tự vẽ nên không đổi được màu nền.
        public static void StyleDateTimePicker(DateTimePicker picker)
        {
            if (picker == null) return;

            picker.Font = BodyFont;
            picker.CalendarMonthBackground = Surface;
            picker.CalendarForeColor = TextMain;
        }

        // Áp style cho ô nhập số: giống ô nhập chữ (viền mảnh, nền trắng, phông nội dung).
        public static void StyleNumericUpDown(NumericUpDown numeric)
        {
            if (numeric == null) return;

            numeric.BorderStyle = BorderStyle.FixedSingle;
            numeric.BackColor = numeric.ReadOnly ? HeaderBackground : Surface;
            numeric.ForeColor = TextMain;
            numeric.Font = BodyFont;
        }

        // Áp style cho thẻ tab: tiêu đề tab dùng phông nút, trang con nền như nền trang.
        // Trang con đặt lại phông nội dung để điều khiển bên trong không kế thừa phông đậm của tiêu đề tab.
        public static void StyleTabControl(TabControl tabControl)
        {
            if (tabControl == null) return;

            tabControl.Font = ButtonFont;
            foreach (TabPage page in tabControl.TabPages)
            {
                page.BackColor = PageBackground;
                page.Font = BodyFont;
            }
        }

        // Áp style cho bảng: tiêu đề nền nhạt, dòng cao 36px, chỉ kẻ ngang, chọn cả dòng.
        // Lưu ý: hàm này đổi cả hành vi (không thêm dòng, chọn một dòng, cột giãn hết bề ngang);
        // form nào cần khác thì đặt lại trong ApplyTheme().
        public static void StyleGrid(DataGridView grid)
        {
            if (grid == null) return;

            grid.BackgroundColor = Surface;
            grid.BorderStyle = BorderStyle.None;
            grid.GridColor = Border;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = 40;
            grid.ColumnHeadersDefaultCellStyle.BackColor = HeaderBackground;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = TextMuted;
            grid.ColumnHeadersDefaultCellStyle.Font = NoteFont;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBackground;
            grid.RowHeadersVisible = false;
            grid.RowTemplate.Height = 36;
            grid.DefaultCellStyle.Font = BodyFont;
            grid.DefaultCellStyle.ForeColor = TextMain;
            grid.DefaultCellStyle.SelectionBackColor = MenuActiveBackground;
            grid.DefaultCellStyle.SelectionForeColor = MenuActiveText;
            grid.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            grid.AlternatingRowsDefaultCellStyle.BackColor = RowAlternate;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // Áp style cho nút menu bên trái; trạng thái đang chọn có nền xanh nhạt và chữ xanh.
        public static void StyleMenuButton(Button button, bool active)
        {
            if (button == null) return;

            button.UseVisualStyleBackColor = false;
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = active ? MenuActiveBackground : MenuHover;
            button.Font = ButtonFont;
            button.Height = 48;
            button.Dock = DockStyle.Top;
            button.TextAlign = ContentAlignment.MiddleLeft;
            button.ImageAlign = ContentAlignment.MiddleLeft;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.Padding = new Padding(14, 0, 0, 0);
            button.Cursor = Cursors.Hand;
            button.BackColor = active ? MenuActiveBackground : Surface;
            button.ForeColor = active ? MenuActiveText : TextStrong;

            // Vạch dọc ở mép trái chỉ vẽ khi đang chọn: luôn gỡ handler trước, chỉ gắn lại khi active,
            // nên bỏ chọn là gỡ sạch và gọi nhiều lần cũng không bị gắn trùng.
            button.Paint -= VeVachMenuDangChon;
            if (active) button.Paint += VeVachMenuDangChon;
            button.Invalidate();
        }

        // Độ rộng vạch đánh dấu mục menu đang chọn.
        private const int DoRongVachMenu = 4;

        // Vẽ vạch dọc 4px màu MenuActiveBar ở mép trái nút menu đang chọn.
        private static void VeVachMenuDangChon(object sender, PaintEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            using (var brush = new SolidBrush(MenuActiveBar))
            {
                e.Graphics.FillRectangle(brush, 0, 0, DoRongVachMenu, button.Height);
            }
        }

        // ===== Style nhãn theo vai trò =====

        // Tiêu đề trang trong form con (ví dụ "Khách trả hàng").
        public static void StylePageTitle(Label label)
        {
            if (label == null) return;
            label.Font = PageTitleFont;
            label.ForeColor = TextMain;
        }

        // Tiêu đề một mục trong form (ví dụ "Hóa đơn gốc", "Thanh toán").
        public static void StyleSectionTitle(Control control)
        {
            if (control == null) return;
            control.Font = SectionTitleFont;
            control.ForeColor = TextMain;
        }

        // Nhãn chú thích nhỏ, màu nhạt, đặt phía trên ô nhập.
        public static void StyleCaption(Label label)
        {
            if (label == null) return;
            label.Font = CaptionFont;
            label.ForeColor = TextMuted;
        }

        // Áp style cho thẻ KPI: nền trắng, viền mảnh, số liệu chữ lớn.
        public static void StyleKpiCard(Panel card, Label lblTitle, Label lblValue)
        {
            if (card != null)
            {
                card.BackColor = Surface;
                // Viền hệ thống (FixedSingle) là màu đen; tắt đi và tự vẽ viền 1px màu Border trong Paint.
                card.BorderStyle = BorderStyle.None;
                card.Padding = new Padding(16);
                card.Paint -= VeVienTheKpi;
                card.Paint += VeVienTheKpi;
                // Đổi kích thước thì vẽ lại cả thẻ, không để sót viền cũ ở mép.
                card.Resize -= VeLaiTheKpi;
                card.Resize += VeLaiTheKpi;
                card.Invalidate();
            }

            if (lblTitle != null)
            {
                lblTitle.Font = NoteFont;
                lblTitle.ForeColor = TextMuted;
            }

            if (lblValue != null)
            {
                lblValue.Font = KpiFont;
                lblValue.ForeColor = TextMain;
            }
        }

        // Vẽ viền 1px màu Border quanh thẻ KPI.
        private static void VeVienTheKpi(object sender, PaintEventArgs e)
        {
            var card = sender as Control;
            if (card == null) return;
            ControlPaint.DrawBorder(e.Graphics, card.ClientRectangle, Border, ButtonBorderStyle.Solid);
        }

        private static void VeLaiTheKpi(object sender, EventArgs e)
        {
            var card = sender as Control;
            if (card != null) card.Invalidate();
        }

        // Tô nhãn trạng thái theo nhóm khai báo trong AppConstants: xanh là ổn, vàng là cần chú ý, đỏ là lỗi hoặc đã hủy.
        // Trạng thái chưa khai báo (hoặc gõ sai) hiện màu xám để dễ phát hiện, không bị tô đỏ nhầm.
        public static void StyleStatus(Label label, string status)
        {
            if (label == null) return;

            label.AutoSize = true;
            label.Padding = new Padding(8, 3, 8, 3);
            label.Font = StatusFont;
            label.Text = status;

            Color nen, chu;
            LayMauTrangThai(status, out nen, out chu);
            label.BackColor = nen;
            label.ForeColor = chu;
        }

        // Tô ô trạng thái trong bảng, cùng bộ nhóm và cùng màu với StyleStatus.
        // Gọi trong sự kiện CellFormatting của bảng, chỉ cho cột trạng thái. Dòng đang chọn vẫn giữ màu trạng thái.
        public static void StyleStatusCell(DataGridViewCellFormattingEventArgs e)
        {
            if (e == null || e.CellStyle == null) return;

            string status = e.Value == null || e.Value == DBNull.Value ? null : Convert.ToString(e.Value);
            if (string.IsNullOrEmpty(status)) return;

            Color nen, chu;
            LayMauTrangThai(status, out nen, out chu);
            e.CellStyle.BackColor = nen;
            e.CellStyle.ForeColor = chu;
            e.CellStyle.SelectionBackColor = nen;
            e.CellStyle.SelectionForeColor = chu;
            e.CellStyle.Font = StatusFont;
        }

        // Cặp màu nền/chữ theo nhóm trạng thái trong AppConstants; chưa khai báo thì xám.
        private static void LayMauTrangThai(string status, out Color nen, out Color chu)
        {
            if (Array.IndexOf(AppConstants.TrangThaiTot, status) >= 0)
            {
                nen = SuccessBackground;
                chu = Success;
            }
            else if (Array.IndexOf(AppConstants.TrangThaiCanChuY, status) >= 0)
            {
                nen = WarningBackground;
                chu = Warning;
            }
            else if (Array.IndexOf(AppConstants.TrangThaiXau, status) >= 0)
            {
                nen = DangerBackground;
                chu = Danger;
            }
            else
            {
                nen = HeaderBackground;
                chu = TextMuted;
            }
        }
    }
}
