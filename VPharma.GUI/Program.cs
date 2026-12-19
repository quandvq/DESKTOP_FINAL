using System;
using System.Windows.Forms;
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
                    Application.Run(new FrmChinh());
                }
            }
        }
    }
}
