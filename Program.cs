using System;
using System.Windows.Forms;

namespace HotovnistScreensaver
{
    internal static class Program
    {
        [STAThread]
        private static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string command = args.Length > 0 ? args[0].Trim().ToLowerInvariant() : "/s";

            if (command.StartsWith("/c"))
            {
                MessageBox.Show(
                    "Заставка показує дату, час, напис «ГОТОВНІСТЬ # 1» та погоду для села Боровики.",
                    "Параметри заставки",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (command.StartsWith("/p"))
                return;

            Application.Run(new ScreenSaverForm());
        }
    }
}