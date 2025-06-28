using System;
using System.Windows.Forms;
using PdfSharp.Fonts;

namespace storeX
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            GlobalFontSettings.FontResolver = CustomFontResolver.Instance;
            PdfSharp.Drawing.XFont font = new PdfSharp.Drawing.XFont("Arial", 12, PdfSharp.Drawing.XFontStyleEx.Regular);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new loginForm());
        }
    }
}
