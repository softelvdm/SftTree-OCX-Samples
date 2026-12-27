Imports System.Runtime.InteropServices

' Windows' own icons are available in every size, so they are sharp at any DPI.
Friend Module StockIcon

    Public Const Document As Integer = 0
    Public Const Folder As Integer = 3
    Public Const FolderOpen As Integer = 4
    Public Const Lock As Integer = 47
    Public Const Warning As Integer = 78
    Public Const Information As Integer = 79
    Public Const [Error] As Integer = 80

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Private Structure SHSTOCKICONINFO
        Public cbSize As Integer
        Public hIcon As IntPtr
        Public iSysImageIndex As Integer
        Public iIcon As Integer
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)>
        Public szPath As String
    End Structure

    <DllImport("shell32.dll")>
    Private Function SHGetStockIconInfo(ByVal siid As Integer, ByVal uFlags As UInteger, ByRef info As SHSTOCKICONINFO) As Integer
    End Function

    <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
    Private Function SHDefExtractIcon(ByVal iconFile As String, ByVal index As Integer, ByVal flags As UInteger, ByRef large As IntPtr,
        ByVal small As IntPtr, ByVal size As UInteger) As Integer
    End Function

    <DllImport("user32.dll")>
    Private Function DestroyIcon(ByVal icon As IntPtr) As Boolean
    End Function

    Public Function Load(ByVal id As Integer, ByVal size As Integer) As Icon
        Dim info As New SHSTOCKICONINFO()
        info.cbSize = Marshal.SizeOf(info)
        Dim handle As IntPtr = IntPtr.Zero
        If SHGetStockIconInfo(id, 0, info) <> 0 OrElse SHDefExtractIcon(info.szPath, info.iIcon, 0, handle, IntPtr.Zero, CUInt(size)) <> 0 Then
            Return CType(SystemIcons.Application.Clone(), Icon)
        End If
        Using temp As Icon = Icon.FromHandle(handle)
            Dim result As Icon = CType(temp.Clone(), Icon)
            DestroyIcon(handle)
            Return result
        End Using
    End Function

End Module
