using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace BBPC.Patcher
{
    public static class NativeWarningBox
    {
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

        public static void Show(string message, string title = "Warning")
        {
            if (Environment.OSVersion.Platform == PlatformID.Unix)
            {
                if (!Run("zenity", "--warning --title=\"" + title + "\" --text=\"" + message + "\""))
                {
                    Run("kdialog", "--warning \"" + message + "\" --title \"" + title + "\"");
                }
            }
            else
            {
                MessageBox(IntPtr.Zero, message, title, 0x30);
            }
        }

        private static bool Run(string file, string args)
        {
            try
            {
                Process p = Process.Start(new ProcessStartInfo(file, args) { UseShellExecute = false });
                if (p == null) return false;
                p.WaitForExit();
                return true;
            }
            catch { return false; }
        }
    }
}
