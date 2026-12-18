using System;
using System.Windows.Forms;

namespace Pictures
{
    internal static class Program
    {
        // The SftTree OCX is an STA apartment ActiveX control, so the UI thread must be STA.
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            // App UI follows the Windows light/dark setting (High Contrast is handled by Windows).
            Application.SetColorMode(SystemColorMode.System);
            Application.Run(new Form1());
        }
    }
}
