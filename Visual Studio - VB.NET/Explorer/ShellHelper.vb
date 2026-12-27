
Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text
Imports System.Windows.Forms
Imports Microsoft.VisualBasic.FileIO

' Names, types and icons of files and folders as File Explorer shows them.
Friend Module ShellHelper

    Private Const FILE_ATTRIBUTE_DIRECTORY As UInteger = &H10, FILE_ATTRIBUTE_NORMAL As UInteger = &H80
    Private Const SHGFI_SMALLICON As UInteger = &H1, SHGFI_USEFILEATTRIBUTES As UInteger = &H10, SHGFI_ICON As UInteger = &H100
    Private Const SHGFI_DISPLAYNAME As UInteger = &H200, SHGFI_TYPENAME As UInteger = &H400, SHGFI_SYSICONINDEX As UInteger = &H4000

    <StructLayout(LayoutKind.Sequential, CharSet:=CharSet.Unicode)>
    Private Structure SHFILEINFO
        Public hIcon As IntPtr
        Public iIcon As Integer
        Public dwAttributes As UInteger
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=260)>
        Public szDisplayName As String
        <MarshalAs(UnmanagedType.ByValTStr, SizeConst:=80)>
        Public szTypeName As String
    End Structure

    <DllImport("shell32.dll", CharSet:=CharSet.Unicode)>
    Private Function SHGetFileInfo(ByVal path As String, ByVal attributes As UInteger, ByRef info As SHFILEINFO, ByVal size As Integer, ByVal flags As UInteger) As IntPtr
    End Function

    <DllImport("shlwapi.dll", CharSet:=CharSet.Unicode)>
    Private Function StrCmpLogicalW(ByVal text1 As String, ByVal text2 As String) As Integer
    End Function

    <DllImport("shlwapi.dll", CharSet:=CharSet.Unicode)>
    Private Function StrFormatByteSizeW(ByVal size As Long, ByVal text As StringBuilder, ByVal length As Integer) As IntPtr
    End Function

    <DllImport("user32.dll")>
    Private Function DestroyIcon(ByVal icon As IntPtr) As Boolean
    End Function

    Private ReadOnly icons As New Dictionary(Of Integer, Icon)()        ' by Windows' number for the icon

    ' Compares numbers in names by their value, so "Page 9" comes before "Page 10".
    Public Function CompareNames(ByVal name1 As String, ByVal name2 As String) As Integer
        Return StrCmpLogicalW(name1, name2)
    End Function

    Public Function FormatSize(ByVal size As Long) As String
        Dim text As New StringBuilder(40)
        StrFormatByteSizeW(size, text, text.Capacity)
        Return text.ToString()
    End Function

    ' Windows shows the progress and asks before it replaces anything. Copying can be undone in File Explorer.
    Public Sub CopyTo(ByVal file As String, ByVal folder As String)
        Dim target As String = Path.Combine(folder, Path.GetFileName(file))
        If String.Equals(file, target, StringComparison.OrdinalIgnoreCase) Then
            Return
        End If
        If Directory.Exists(file) Then
            My.Computer.FileSystem.CopyDirectory(file, target, UIOption.AllDialogs, UICancelOption.DoNothing)
        Else
            My.Computer.FileSystem.CopyFile(file, target, UIOption.AllDialogs, UICancelOption.DoNothing)
        End If
    End Sub

    Public Function GetName(ByVal path As String) As String
        Dim info As New SHFILEINFO()
        SHGetFileInfo(path, 0, info, Marshal.SizeOf(info), SHGFI_DISPLAYNAME)
        Return If(String.IsNullOrEmpty(info.szDisplayName), path, info.szDisplayName)
    End Function

    ' The icon has the size for the DPI of the screen. It belongs to this module, FreeIcons deletes all of them.
    Public Function GetIcon(ByVal filePath As String, ByVal folder As Boolean, <Out()> ByRef typeName As String) As Icon
        Dim info As New SHFILEINFO()
        Dim attributes As UInteger = If(folder, FILE_ATTRIBUTE_DIRECTORY, FILE_ATTRIBUTE_NORMAL), flags As UInteger = 0
        Dim icon As Icon = Nothing

        ' most icons depend on the extension only, so there is no need to read the file
        Dim extension As String = Path.GetExtension(filePath).ToLowerInvariant()
        If Not folder AndAlso extension <> ".exe" AndAlso extension <> ".lnk" AndAlso extension <> ".ico" Then
            flags = SHGFI_USEFILEATTRIBUTES
        End If
        SHGetFileInfo(filePath, attributes, info, Marshal.SizeOf(info), flags Or SHGFI_TYPENAME Or SHGFI_SYSICONINDEX)
        typeName = info.szTypeName
        If Not icons.TryGetValue(info.iIcon, icon) Then
            SHGetFileInfo(filePath, attributes, info, Marshal.SizeOf(info), flags Or SHGFI_ICON Or SHGFI_SMALLICON)
            If info.hIcon = IntPtr.Zero Then
                icon = New Icon(SystemIcons.Application, SystemInformation.SmallIconSize)
            Else
                Using temp As Icon = Icon.FromHandle(info.hIcon)
                    icon = CType(temp.Clone(), Icon)
                End Using
                DestroyIcon(info.hIcon)
            End If
            icons.Add(info.iIcon, icon)
        End If
        Return icon
    End Function

    Public Sub FreeIcons()
        For Each icon As Icon In icons.Values
            icon.Dispose()
        Next
        icons.Clear()
    End Sub

End Module
