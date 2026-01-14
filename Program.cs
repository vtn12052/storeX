using PdfSharp.Fonts;
using System;
using System.Windows.Forms;

namespace storeX
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                GlobalFontSettings.FontResolver = CustomFontResolver.Instance;
                var font = new PdfSharp.Drawing.XFont("Arial", 12, PdfSharp.Drawing.XFontStyleEx.Regular);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Font initialization failed: " + ex.Message);
                return;
            }

            // Set up the application to use visual styles and compatible text rendering
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new WF_Login());
        }
    }
}
