using System;
using System.Windows.Forms;
using VPharma.BLL.HeThong;
using VPharma.GUI.HeThong;

namespace VPharma.GUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (var formDangNhap = new FrmDangNhap())
            {
                if (formDangNhap.ShowDialog() == DialogResult.OK)
                {
                    // Tạm mở FrmPhanQuyen để chạy thử; nhớ hoàn tác về Form1 trước khi commit.
                    var formPhanQuyen = new FrmPhanQuyen();
                    formPhanQuyen.SetRuntimeContext(TaiKhoanBLL.NguoiDungHienTai);
                    Application.Run(formPhanQuyen);
                }
            }
        }
    }
}
