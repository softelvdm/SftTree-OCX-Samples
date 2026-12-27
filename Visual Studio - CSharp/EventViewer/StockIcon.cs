using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Text;

namespace EventViewer
{
    // Windows' own icons are available in every size, so they are sharp at any DPI.
    internal static class StockIcon
    {
        public const int Document = 0;
        public const int Folder = 3;
        public const int FolderOpen = 4;
        public const int Lock = 47;
        public const int Warning = 78;
        public const int Information = 79;
        public const int Error = 80;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHSTOCKICONINFO
        {
            public int cbSize;
            public IntPtr hIcon;
            public int iSysImageIndex;
            public int iIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szPath;
        }

        [DllImport("shell32.dll")]
        private static extern int SHGetStockIconInfo(int siid, uint uFlags, ref SHSTOCKICONINFO info);

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern int SHDefExtractIcon(string iconFile, int index, uint flags, out IntPtr large, IntPtr small, uint size);

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr icon);

        public static Icon Load(int id, int size)
        {
            SHSTOCKICONINFO info = new SHSTOCKICONINFO();
            info.cbSize = Marshal.SizeOf(info);
            IntPtr icon;
            if (SHGetStockIconInfo(id, 0, ref info) != 0 || SHDefExtractIcon(info.szPath, info.iIcon, 0, out icon, IntPtr.Zero, (uint)size) != 0)
                return (Icon)SystemIcons.Application.Clone();
            using (Icon temp = Icon.FromHandle(icon))
            {
                Icon result = (Icon)temp.Clone();
                DestroyIcon(icon);
                return result;
            }
        }
    }
}
