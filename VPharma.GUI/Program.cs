// Điểm khởi động ứng dụng V-Pharma
// Chức năng:
// - Cấu hình kiểu hiển thị của WinForms.
// - Mở biểu mẫu đầu tiên của ứng dụng.

using System;
using System.Windows.Forms;

namespace VPharma.GUI
{
    // Lớp khởi động của tầng giao diện.
    internal static class Program
    {
        // Hàm vào chính của ứng dụng.
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Tạm chạy Form1; đổi thành new FrmDangNhap() khi biểu mẫu đăng nhập được tạo.
            Application.Run(new FrmChinh());
        }
    }
}
