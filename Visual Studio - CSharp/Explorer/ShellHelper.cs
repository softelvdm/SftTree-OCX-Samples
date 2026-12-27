
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;

namespace Explorer
{
    // Names, types and icons of files and folders as File Explorer shows them.
    internal static class ShellHelper
    {
        private const uint FILE_ATTRIBUTE_DIRECTORY = 0x10, FILE_ATTRIBUTE_NORMAL = 0x80;
        private const uint SHGFI_SMALLICON = 0x1, SHGFI_USEFILEATTRIBUTES = 0x10, SHGFI_ICON = 0x100, SHGFI_DISPLAYNAME = 0x200, SHGFI_TYPENAME = 0x400, SHGFI_SYSICONINDEX = 0x4000;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct SHFILEINFO
        {
            public IntPtr hIcon;
            public int iIcon;
            public uint dwAttributes;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
            public string szDisplayName;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
            public string szTypeName;
        }

        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr SHGetFileInfo(string path, uint attributes, ref SHFILEINFO info, int size, uint flags);

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
        private static extern int StrCmpLogicalW(string text1, string text2);

        [DllImport("shlwapi.dll", CharSet = CharSet.Unicode)]
        private static extern IntPtr StrFormatByteSizeW(long size, StringBuilder text, int length);

        [DllImport("user32.dll")]
        private static extern bool DestroyIcon(IntPtr icon);

        private static readonly Dictionary<int, Icon> icons = new Dictionary<int, Icon>();      // by Windows' number for the icon

        // Compares numbers in names by their value, so "Page 9" comes before "Page 10".
        public static int CompareNames(string name1, string name2) { return StrCmpLogicalW(name1, name2); }

        public static string FormatSize(long size)
        {
            StringBuilder text = new StringBuilder(40);
            StrFormatByteSizeW(size, text, text.Capacity);
            return text.ToString();
        }

        // Windows shows the progress and asks before it replaces anything. Copying can be undone in File Explorer.
        public static void CopyTo(string file, string folder)
        {
            string target = Path.Combine(folder, Path.GetFileName(file));
            if (string.Equals(file, target, StringComparison.OrdinalIgnoreCase))
                return;
            if (Directory.Exists(file))
                FileSystem.CopyDirectory(file, target, UIOption.AllDialogs, UICancelOption.DoNothing);
            else
                FileSystem.CopyFile(file, target, UIOption.AllDialogs, UICancelOption.DoNothing);
        }

        public static string GetName(string path)
        {
            SHFILEINFO info = new SHFILEINFO();
            SHGetFileInfo(path, 0, ref info, Marshal.SizeOf(info), SHGFI_DISPLAYNAME);
            return string.IsNullOrEmpty(info.szDisplayName) ? path : info.szDisplayName;
        }

        // The icon has the size for the DPI of the screen. It belongs to this class, FreeIcons deletes all of them.
        public static Icon GetIcon(string path, bool folder, out string typeName)
        {
            SHFILEINFO info = new SHFILEINFO();
            uint attributes = folder ? FILE_ATTRIBUTE_DIRECTORY : FILE_ATTRIBUTE_NORMAL, flags = 0;
            Icon icon;

            // most icons depend on the extension only, so there is no need to read the file
            string extension = Path.GetExtension(path).ToLowerInvariant();
            if (!folder && extension != ".exe" && extension != ".lnk" && extension != ".ico")
                flags = SHGFI_USEFILEATTRIBUTES;
            SHGetFileInfo(path, attributes, ref info, Marshal.SizeOf(info), flags | SHGFI_TYPENAME | SHGFI_SYSICONINDEX);
            typeName = info.szTypeName;
            if (!icons.TryGetValue(info.iIcon, out icon))
            {
                SHGetFileInfo(path, attributes, ref info, Marshal.SizeOf(info), flags | SHGFI_ICON | SHGFI_SMALLICON);
                if (info.hIcon == IntPtr.Zero)
                    icon = new Icon(SystemIcons.Application, SystemInformation.SmallIconSize);
                else
                {
                    using (Icon temp = Icon.FromHandle(info.hIcon))
                        icon = (Icon)temp.Clone();
                    DestroyIcon(info.hIcon);
                }
                icons.Add(info.iIcon, icon);
            }
            return icon;
        }

        public static void FreeIcons()
        {
            foreach (Icon icon in icons.Values)
                icon.Dispose();
            icons.Clear();
        }
    }
}
