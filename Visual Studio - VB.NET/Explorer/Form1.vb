' SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

Option Explicit On

Imports System.Collections.Generic
Imports System.Collections.Specialized
Imports System.Diagnostics
Imports System.IO
Imports AxSftTreeLib80
Imports SftTreeLib80

Public Class Form1
    Inherits System.Windows.Forms.Form

#Region " Windows Form Designer generated code "

    Public Sub New()
        MyBase.New()

        'This call is required by the Windows Form Designer.
        InitializeComponent()
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.
    'Do not modify it using the code editor.
    Friend WithEvents axSftTree1 As AxSftTreeLib80.AxSftTree
    Friend WithEvents labelStatus As System.Windows.Forms.Label
    Friend WithEvents buttonOpen As System.Windows.Forms.Button
    Friend WithEvents buttonShow As System.Windows.Forms.Button
    Friend WithEvents buttonCopy As System.Windows.Forms.Button
    Friend WithEvents buttonPaste As System.Windows.Forms.Button
    Friend WithEvents buttonRefresh As System.Windows.Forms.Button
    Friend WithEvents buttonClose As System.Windows.Forms.Button
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.axSftTree1 = New AxSftTreeLib80.AxSftTree()
        Me.labelStatus = New System.Windows.Forms.Label()
        Me.buttonOpen = New System.Windows.Forms.Button()
        Me.buttonShow = New System.Windows.Forms.Button()
        Me.buttonCopy = New System.Windows.Forms.Button()
        Me.buttonPaste = New System.Windows.Forms.Button()
        Me.buttonRefresh = New System.Windows.Forms.Button()
        Me.buttonClose = New System.Windows.Forms.Button()
        CType(Me.axSftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'axSftTree1
        '
        Me.axSftTree1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.axSftTree1.Location = New System.Drawing.Point(12, 12)
        Me.axSftTree1.Name = "axSftTree1"
        Me.axSftTree1.OcxState = CType(resources.GetObject("axSftTree1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftTree1.Size = New System.Drawing.Size(776, 446)
        Me.axSftTree1.TabIndex = 0
        '
        'labelStatus
        '
        Me.labelStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelStatus.Location = New System.Drawing.Point(12, 466)
        Me.labelStatus.Name = "labelStatus"
        Me.labelStatus.Size = New System.Drawing.Size(776, 13)
        Me.labelStatus.TabIndex = 1
        Me.labelStatus.Text = ""
        Me.labelStatus.UseMnemonic = False
        Me.labelStatus.AutoEllipsis = True
        '
        'buttonOpen
        '
        Me.buttonOpen.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonOpen.Location = New System.Drawing.Point(265, 488)
        Me.buttonOpen.Name = "buttonOpen"
        Me.buttonOpen.Size = New System.Drawing.Size(75, 25)
        Me.buttonOpen.TabIndex = 2
        Me.buttonOpen.Text = "&Open"
        Me.buttonOpen.UseVisualStyleBackColor = True
        '
        'buttonShow
        '
        Me.buttonShow.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonShow.Location = New System.Drawing.Point(346, 488)
        Me.buttonShow.Name = "buttonShow"
        Me.buttonShow.Size = New System.Drawing.Size(118, 25)
        Me.buttonShow.TabIndex = 3
        Me.buttonShow.Text = "&Show in Explorer"
        Me.buttonShow.UseVisualStyleBackColor = True
        '
        'buttonCopy
        '
        Me.buttonCopy.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonCopy.Location = New System.Drawing.Point(470, 488)
        Me.buttonCopy.Name = "buttonCopy"
        Me.buttonCopy.Size = New System.Drawing.Size(75, 25)
        Me.buttonCopy.TabIndex = 4
        Me.buttonCopy.Text = "&Copy"
        Me.buttonCopy.UseVisualStyleBackColor = True
        '
        'buttonPaste
        '
        Me.buttonPaste.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonPaste.Location = New System.Drawing.Point(551, 488)
        Me.buttonPaste.Name = "buttonPaste"
        Me.buttonPaste.Size = New System.Drawing.Size(75, 25)
        Me.buttonPaste.TabIndex = 5
        Me.buttonPaste.Text = "&Paste"
        Me.buttonPaste.UseVisualStyleBackColor = True
        '
        'buttonRefresh
        '
        Me.buttonRefresh.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonRefresh.Location = New System.Drawing.Point(632, 488)
        Me.buttonRefresh.Name = "buttonRefresh"
        Me.buttonRefresh.Size = New System.Drawing.Size(75, 25)
        Me.buttonRefresh.TabIndex = 6
        Me.buttonRefresh.Text = "&Refresh"
        Me.buttonRefresh.UseVisualStyleBackColor = True
        '
        'buttonClose
        '
        Me.buttonClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.buttonClose.Location = New System.Drawing.Point(713, 488)
        Me.buttonClose.Name = "buttonClose"
        Me.buttonClose.Size = New System.Drawing.Size(75, 25)
        Me.buttonClose.TabIndex = 7
        Me.buttonClose.Text = "Close"
        Me.buttonClose.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.buttonClose
        Me.ClientSize = New System.Drawing.Size(800, 525)
        Me.Controls.Add(Me.axSftTree1)
        Me.Controls.Add(Me.labelStatus)
        Me.Controls.Add(Me.buttonOpen)
        Me.Controls.Add(Me.buttonShow)
        Me.Controls.Add(Me.buttonCopy)
        Me.Controls.Add(Me.buttonPaste)
        Me.Controls.Add(Me.buttonRefresh)
        Me.Controls.Add(Me.buttonClose)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftTree/OCX - Explorer"
        CType(Me.axSftTree1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

#End Region

    <STAThread()> Shared Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New Form1())
    End Sub

    '--locate-marker--

    Private Const ColName As Integer = 0, ColModified As Integer = 1, ColType As Integer = 2, ColSize As Integer = 3,
        ColCount As Integer = 4
    Private Const EffectNone As Integer = 0, EffectCopy As Integer = 1        ' values for OLE drag and drop

    Private Class FileEntry
        Public FullPath As String
        Public IsFolder As Boolean
        Public Size As Long
        Public Modified As DateTime
    End Class

    Private entries As Dictionary(Of Integer, FileEntry) = New Dictionary(Of Integer, FileEntry)()        ' by the ID the control gives each item

    Private Function EntryOf(ByVal index As Integer) As FileEntry
        Return entries(axSftTree1.get_Item(index).ID)
    End Function

    ' Returns the item itself if it is a folder, otherwise the folder it is in.
    Private Function FolderOf(ByVal index As Integer) As Integer
        Return If(EntryOf(index).IsFolder, index, axSftTree1.get_Item(index).Parent)
    End Function

    ' ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and sizes
    Protected Overrides Sub ScaleControl(ByVal factor As SizeF, ByVal specified As BoundsSpecified)
        MyBase.ScaleControl(factor, specified)
        For Each c As Control In Controls
            If TypeOf c Is AxHost Then
                c.SetBounds(CInt(Math.Round(c.Left * factor.Width)), CInt(Math.Round(c.Top * factor.Height)),
                    CInt(Math.Round(c.Width * factor.Width)), CInt(Math.Round(c.Height * factor.Height)))
            End If
        Next
    End Sub

    Private Sub Form1_Load(ByVal sender As Object, ByVal e As EventArgs) Handles MyBase.Load
        InitTree()
        LoadRoots()
        ActiveControl = axSftTree1
    End Sub

    Private Sub Form1_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        ShellHelper.FreeIcons()
    End Sub

    Private Sub InitTree()
        Dim titles As String() = {"Name", "Modified", "Type", "Size"}
        Dim widths As Integer() = {330, 130, 200, 80}

        ' pixel values, such as column widths, are for 96 DPI
        axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch
        axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto
        axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto

        For col As Short = 0 To ColCount - 1
            axSftTree1.get_Column(col).WidthPix = widths(col)
            axSftTree1.get_Column(col).ToolTip = True
            axSftTree1.get_Header(col).Text = titles(col)
        Next
        axSftTree1.get_Column(ColSize).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Header(ColSize).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Footer(ColSize).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.ColumnsObj.OpenEnded = True
        axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne
        axSftTree1.Headers.Reorderable = True
        axSftTree1.Headers.SortIndicators = SftTreeHeaderSortIndicatorsConstants.headerSortIndicatorsSftTreeAuto
        axSftTree1.get_Header(ColName).SortIndicator = SftTreeSortIndicatorConstants.sortIndicatorSftTreeAscending
        axSftTree1.Footers.Appearance = axSftTree1.Headers.Appearance
        axSftTree1.RowHeaders.Appearance = SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeNone
        axSftTree1.Scrollbars = SftTreeScrollbarsConstants.scrollSftTreeBoth

        ' the application expands and collapses the items, because it opens files with the same clicks and keys
        axSftTree1.AutoRespond = False
        axSftTree1.ButtonStyle = SftTreeButtonStyleConstants.buttonsSftTreeAll
        axSftTree1.ButtonAppearance = SftTreeButtonAppearanceConstants.buttonsSftTreeAutoThemeVista
        axSftTree1.ShowTruncated = True
        axSftTree1.Items.TreeLineStyle = SftTreeTreeLineStyleConstants.treeSftTreeAutomatic0
        axSftTree1.Items.MultiSelect = SftTreeMultiSelectConstants.selectSftTreeMulti
        axSftTree1.Items.SelectStyle = SftTreeSelectStyleConstants.selectSftTreeAll
        axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll

        ' files can be dragged to and from any application, such as File Explorer
        axSftTree1.DragMethod = SftTreeDragMethodConstants.dragSftTreeOLE
        axSftTree1.DragType = SftTreeDragTypeConstants.dragSftTreeBmpPixImm
        axSftTree1.OLEDropMode = SftTreeOLEDropModeConstants.OLEDropSftTreeManual
        axSftTree1.Items.DropHighlightStyle = SftTreeDropHighlightStyleConstants.dropSftTreeOnTop
        axSftTree1.Items.AutoExpandDragDrop = True
    End Sub

    ' Adds the user's folders and the drives of this PC, or the folder on the command line.
    Private Sub LoadRoots()
        Dim roots As List(Of String) = New List(Of String)()
        Dim args As String() = Environment.GetCommandLineArgs()
        If args.Length > 1 AndAlso Directory.Exists(args(1)) Then
            roots.Add(Path.GetFullPath(args(1)))
        Else
            roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory))
            roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments))
            roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"))
            roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures))
            For Each drive As DriveInfo In DriveInfo.GetDrives()
                roots.Add(drive.Name)
            Next
        End If

        ' every item has a picture of its own, these three define the size
        Dim typeName As String = Nothing
        Dim folderIcon As Integer = CInt(ShellHelper.GetIcon(roots(0), True, typeName).Handle)
        axSftTree1.Items.ItemImageExpandable.IconHandle = folderIcon
        axSftTree1.Items.ItemImageExpanded.IconHandle = folderIcon
        axSftTree1.Items.ItemImageLeaf.IconHandle = folderIcon

        axSftTree1.BulkUpdate = True
        For Each root As String In roots
            Dim entry As FileEntry = New FileEntry()
            entry.FullPath = root
            entry.IsFolder = True
            AddItem(axSftTree1.Items.Count, 0, ShellHelper.GetName(root), entry)
        Next
        axSftTree1.BulkUpdate = False
        If roots.Count = 1 Then
            ReadFolder(0)
        End If
        SelectOnly(0)
    End Sub

    Private Sub AddItem(ByVal index As Integer, ByVal level As Short, ByVal name As String, ByVal entry As FileEntry)
        Dim typeName As String = Nothing
        axSftTree1.Items.Insert(index, name)
        Dim item As SftTreeItem = axSftTree1.get_Item(index)
        item.Level = level
        entries(item.ID) = entry
        item.Image.IconHandle = CInt(ShellHelper.GetIcon(entry.FullPath, entry.IsFolder, typeName).Handle)
        item.Cell(ColType).Text = typeName
        If entry.IsFolder Then
            item.Expandable = True        ' its files are read when it is expanded
        Else
            item.Cell(ColSize).Text = ShellHelper.FormatSize(entry.Size)
        End If
        If entry.Modified <> DateTime.MinValue Then
            item.Cell(ColModified).Text = entry.Modified.ToString("g")
        End If
    End Sub

    ' Reads the files of a folder, again if it already has some, and expands it.
    Private Sub ReadFolder(ByVal index As Integer)
        Dim parent As SftTreeItem = axSftTree1.get_Item(index)
        Dim files As FileSystemInfo()
        Cursor = Cursors.WaitCursor
        Try
            files = New DirectoryInfo(EntryOf(index).FullPath).GetFileSystemInfos()
        Catch ex As Exception
            Cursor = Cursors.Default
            parent.Collapse(True)
            ShowMessage(ex.Message)
            Return
        End Try

        axSftTree1.BulkUpdate = True
        For i As Integer = index + 1 To index + parent.DependentAllCount
            entries.Remove(axSftTree1.get_Item(i).ID)
        Next
        parent.Expandable = False        ' deletes the items it has
        parent.Expandable = True
        parent.Expand(True, False)
        Dim [next] As Integer = index + 1
        Dim level As Short = CShort((parent.Level + 1))
        For Each file As FileSystemInfo In files
            If (file.Attributes And FileAttributes.Hidden) = 0 Then
                Dim entry As FileEntry = New FileEntry()
                entry.FullPath = file.FullName
                entry.IsFolder = TypeOf file Is DirectoryInfo
                entry.Modified = file.LastWriteTime
                If Not entry.IsFolder Then
                    entry.Size = CType(file, FileInfo).Length
                End If
                AddItem([next], level, file.Name, entry)
                [next] += 1
            End If
        Next
        If [next] = index + 1 Then
            parent.Expandable = False
        Else
            SortFolder(index)
        End If
        axSftTree1.Items.RecalcHorizontalExtent()
        axSftTree1.BulkUpdate = False
        Cursor = Cursors.Default
    End Sub

    ' Shows a message below the tree control. Screen readers read it.
    Private Sub ShowMessage(ByVal text As String)
        labelStatus.Text = text
        axSftTree1.Announce(text, SftTreeAnnounceConstants.announceSftTreeWarning, True)
    End Sub

    Private Sub SelectOnly(ByVal index As Integer)
        If index >= axSftTree1.Items.Count Then
            Return
        End If
        axSftTree1.Items.SelectRange(0, axSftTree1.Items.Count - 1, False)
        axSftTree1.Items.Current = index
        axSftTree1.get_Item(index).Selected = True
        axSftTree1.get_Item(index).MakeVisible()
        ShowSelection()
    End Sub

    ' Returns the selected items without those in a selected folder.
    Private Function GetSelectedItems() As List(Of Integer)
        Dim items As List(Of Integer) = New List(Of Integer)()
        Dim index As Integer = 0
        While index < axSftTree1.Items.Count
            If axSftTree1.get_Item(index).Selected Then
                items.Add(index)
                index += axSftTree1.get_Item(index).DependentAllCount
            End If
            index += 1
        End While
        Return items
    End Function

    Private Function GetSelectedFiles() As String()
        Dim files As List(Of String) = New List(Of String)()
        For Each index As Integer In GetSelectedItems()
            files.Add(EntryOf(index).FullPath)
        Next
        Return files.ToArray()
    End Function

    ' The footer shows how many items are selected and how large the files are.
    Private Sub ShowSelection()
        Dim size As Long = 0
        Dim count As Integer = 0
        For i As Integer = 0 To axSftTree1.Items.SelectionCount - 1
            size += EntryOf(axSftTree1.Items.Selection(i)).Size
            count += 1
        Next
        axSftTree1.get_Footer(ColName).Text = count & " selected"
        axSftTree1.get_Footer(ColSize).Text = If(size > 0, ShellHelper.FormatSize(size), "")
        Dim current As Integer = axSftTree1.Items.Current
        labelStatus.Text = If(current >= 0, EntryOf(current).FullPath, "")
        buttonOpen.Enabled = count > 0
        buttonShow.Enabled = count > 0
        buttonCopy.Enabled = count > 0
    End Sub

    Private Sub axSftTree1_SelectionChange(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.SelectionChange
        ShowSelection()
    End Sub

    ' Expands or collapses a folder, or opens a file with the application Windows has for it.
    Private Sub OpenItem(ByVal index As Integer)
        Dim entry As FileEntry = EntryOf(index)
        Dim item As SftTreeItem = axSftTree1.get_Item(index)
        If Not entry.IsFolder Then
            Dim info As ProcessStartInfo = New ProcessStartInfo(entry.FullPath)
            info.UseShellExecute = True
            info.ErrorDialog = True
            info.ErrorDialogParentHandle = Handle
            Try
                Process.Start(info)
            Catch ex As System.ComponentModel.Win32Exception
                ShowMessage(ex.Message)        ' for example, the user canceled
            End Try
        ElseIf item.Expanded Then
            item.Collapse(True)
        ElseIf item.Expandable Then
            item.Expand(True, False)
        End If
    End Sub

    Private Sub axSftTree1_ItemClick(ByVal sender As Object, ByVal e As _DSftTreeEvents_ItemClickEvent) Handles axSftTree1.ItemClick
        If e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeButton) Then
            OpenItem(e.itemIndex)
        ElseIf e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeColumnHeader) Then
            SortAll()
        End If
    End Sub

    ' The Enter key raises this event too.
    Private Sub axSftTree1_ItemDblClick(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemDblClickEvent) Handles axSftTree1.ItemDblClick
        If e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeColumnRes) Then
            axSftTree1.get_Column(e.colIndex).MakeOptimal()
            axSftTree1.Items.RecalcHorizontalExtent()
        ElseIf e.itemIndex >= 0 Then
            OpenItem(e.itemIndex)
        End If
    End Sub

    ' An item was expanded, also by the control itself while files are dragged over a folder.
    ' Items can't be changed in this event, so the folder is read afterwards.
    Private Sub axSftTree1_ItemExpanded(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemExpandedEvent) Handles axSftTree1.ItemExpanded
        If e.itemIndex >= 0 AndAlso axSftTree1.get_Item(e.itemIndex).DependentCount = 0 Then
            BeginInvoke(New Action(Of Integer)(AddressOf ReadExpandedFolder), e.itemIndex)
        End If
    End Sub

    Private Sub ReadExpandedFolder(ByVal index As Integer)
        Dim item As SftTreeItem = axSftTree1.get_Item(index)
        If item.Expandable AndAlso item.DependentCount = 0 Then
            ReadFolder(index)
        End If
    End Sub

    ' Folders come first, and items with the same size, type or date are in the order of their names.
    Private Sub axSftTree1_SortCompare(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_SortCompareEvent) Handles axSftTree1.SortCompare
        Dim entry1 As FileEntry = EntryOf(e.itemData1), entry2 As FileEntry = EntryOf(e.itemData2)
        Dim col As Integer = axSftTree1.Headers.SortedColumn, result As Integer = 0

        If entry1.IsFolder <> entry2.IsFolder Then
            e.retVal = CShort(If(entry1.IsFolder, -1, 1))
            Return
        End If
        If col = ColSize Then
            result = entry1.Size.CompareTo(entry2.Size)
        ElseIf col = ColType Then
            result = String.Compare(e.stringVal1, e.stringVal2, StringComparison.CurrentCultureIgnoreCase)
        ElseIf col = ColModified Then
            result = entry1.Modified.CompareTo(entry2.Modified)
        End If
        If result = 0 Then
            result = ShellHelper.CompareNames(entry1.FullPath, entry2.FullPath)
        End If
        If col >= 0 AndAlso axSftTree1.get_Header(CShort(col)).SortIndicator = SftTreeSortIndicatorConstants.sortIndicatorSftTreeDescending Then
            result = -result
        End If
        e.retVal = CShort(Math.Sign(result))
    End Sub

    ' SortDependents sorts one level, so it is called for every folder that was read.
    Private Sub SortFolder(ByVal index As Integer)
        axSftTree1.Items.SortDependents(index, CShort(Math.Max(ColName, CInt(axSftTree1.Headers.SortedColumn))),
            SftTreeSortTypeConstants.sortSftTreeEventWithIndex)
        Dim child As Integer = axSftTree1.get_Item(index).FirstDependent
        While child >= 0
            If axSftTree1.get_Item(child).DependentCount > 0 Then
                SortFolder(child)
            End If
            child = axSftTree1.get_Item(child).NextSibling
        End While
    End Sub

    ' A click on a header has changed the sort indicators. Sorting drops the selection, so the same items are selected again afterwards.
    Private Sub SortAll()
        Dim selected As List(Of Integer) = New List(Of Integer)()
        For i As Integer = 0 To axSftTree1.Items.SelectionCount - 1
            selected.Add(axSftTree1.get_Item(axSftTree1.Items.Selection(i)).ID)
        Next
        Dim current As Integer = axSftTree1.get_Item(axSftTree1.Items.Current).ID

        axSftTree1.BulkUpdate = True
        Dim index As Integer = 0
        While index >= 0
            If axSftTree1.get_Item(index).DependentCount > 0 Then
                SortFolder(index)
            End If
            index = axSftTree1.get_Item(index).NextSibling
        End While
        axSftTree1.Items.SelectRange(0, axSftTree1.Items.Count - 1, False)
        axSftTree1.Items.Current = axSftTree1.Items.ItemIndex(current)
        For Each id As Integer In selected
            axSftTree1.get_Item(axSftTree1.Items.ItemIndex(id)).Selected = True
        Next
        axSftTree1.get_Item(axSftTree1.Items.Current).MakeVisible()
        axSftTree1.BulkUpdate = False
    End Sub

    Private Sub CopyTo(ByVal files As String(), ByVal folder As String)
        Dim message As String = Nothing
        Try
            For Each file As String In files
                ShellHelper.CopyTo(file, folder)
            Next
        Catch ex As Exception
            message = ex.Message
        End Try

        ' shows the folder with its new files
        For i As Integer = 0 To axSftTree1.Items.Count - 1
            If String.Equals(EntryOf(i).FullPath, folder, StringComparison.OrdinalIgnoreCase) Then
                ReadFolder(i)
                SelectOnly(i)
                Exit For
            End If
        Next
        If message IsNot Nothing Then
            ShowMessage(message)
        End If
    End Sub

    Private Sub CopyFiles()
        Dim files As StringCollection = New StringCollection()
        files.AddRange(GetSelectedFiles())
        If files.Count > 0 Then
            Clipboard.SetFileDropList(files)
        End If
    End Sub

    Private Sub PasteFiles()
        Dim list As StringCollection = Clipboard.GetFileDropList()
        If list.Count = 0 Then
            ShowMessage("There are no files on the clipboard.")
            Return
        End If
        Dim files As String() = New String(list.Count - 1) {}
        list.CopyTo(files, 0)
        CopyTo(files, EntryOf(FolderOf(axSftTree1.Items.Current)).FullPath)
    End Sub

    ' Reads the current folder again.
    Private Sub RefreshFolder()
        Dim index As Integer = FolderOf(axSftTree1.Items.Current)
        ReadFolder(index)
        SelectOnly(index)
    End Sub

    Private Sub buttonOpen_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonOpen.Click
        OpenItem(axSftTree1.Items.Current)
    End Sub

    Private Sub buttonShow_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonShow.Click
        Process.Start("explorer.exe", "/select,""" & EntryOf(axSftTree1.Items.Current).FullPath & """")
    End Sub

    Private Sub buttonCopy_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonCopy.Click
        CopyFiles()
    End Sub

    Private Sub buttonPaste_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonPaste.Click
        PasteFiles()
    End Sub

    Private Sub buttonRefresh_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonRefresh.Click
        RefreshFolder()
    End Sub

    Private Sub buttonClose_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonClose.Click
        Close()
    End Sub

    Private Sub axSftTree1_KeyDownEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_KeyDownEvent) Handles axSftTree1.KeyDownEvent
        Dim ctrl As Boolean = e.shift = CShort(SftTreeKeyConstants.constSftTreeCtrlMask)
        If e.keyCode = CShort(Keys.F5) Then
            RefreshFolder()
        ElseIf ctrl AndAlso e.keyCode = CShort(Keys.C) Then
            CopyFiles()
        ElseIf ctrl AndAlso e.keyCode = CShort(Keys.V) Then
            PasteFiles()
        Else
            Return
        End If
        e.keyCode = 0        ' handled
    End Sub

    ' The menu opens at the mouse pointer, or below the current item when it was opened with the keyboard.
    Private Sub axSftTree1_ContextMenuEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ContextMenuEvent) Handles axSftTree1.ContextMenuEvent
        Dim pt As Point = New Point(0, 0)
        Dim left As Integer, top As Integer, width As Integer, height As Integer
        Dim span As Short
        Dim index As Integer = axSftTree1.Items.Current
        If e.x = -1 AndAlso e.y = -1 Then        ' Shift+F10
            axSftTree1.get_Item(index).MakeVisible()
            If axSftTree1.get_Cell(index, ColName).GetPositionPix(left, top, width, height, span) Then
                pt = New Point(left, top + height)
            End If
        Else
            pt = axSftTree1.PointToClient(Cursor.Position)
            index = axSftTree1.Items.HitTestPix(pt.X, pt.Y)
            If index >= 0 AndAlso index < axSftTree1.Items.Count Then
                If axSftTree1.get_Item(index).Selected Then
                    axSftTree1.Items.Current = index
                Else
                    SelectOnly(index)
                End If
            End If
        End If

        Dim menu As ContextMenuStrip = New ContextMenuStrip()
        Dim selected As Boolean = axSftTree1.Items.SelectionCount > 0
        AddMenuItem(menu, "&Open", "Enter", New EventHandler(AddressOf buttonOpen_Click), selected)
        AddMenuItem(menu, "&Show in Explorer", "", New EventHandler(AddressOf buttonShow_Click), selected)
        menu.Items.Add(New ToolStripSeparator())
        AddMenuItem(menu, "&Copy", "Ctrl+C", New EventHandler(AddressOf buttonCopy_Click), selected)
        AddMenuItem(menu, "&Paste", "Ctrl+V", New EventHandler(AddressOf buttonPaste_Click), Clipboard.ContainsFileDropList())
        menu.Items.Add(New ToolStripSeparator())
        AddMenuItem(menu, "&Refresh", "F5", New EventHandler(AddressOf buttonRefresh_Click), True)
        axSftTree1.CancelMode()
        menu.Show(axSftTree1, pt)
    End Sub

    Private Shared Sub AddMenuItem(ByVal menu As ContextMenuStrip, ByVal text As String, ByVal keys As String,
        ByVal handler As EventHandler, ByVal enabled As Boolean)
        Dim item As ToolStripMenuItem = New ToolStripMenuItem(text, Nothing, handler)
        item.ShortcutKeyDisplayString = keys
        item.Enabled = enabled
        menu.Items.Add(item)
    End Sub

    ' The user drags the selected files and folders. They can be dropped on any application that accepts files.
    Private Sub axSftTree1_OLEStartDrag(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_OLEStartDragEvent) Handles axSftTree1.OLEStartDrag
        For Each file As String In GetSelectedFiles()
            e.data.Files.Add(file, Type.Missing)
        Next
        e.data.SetData(Type.Missing, CShort(SftOLEClipboardConstants.sftCFFiles))
        e.allowedEffects = EffectCopy
    End Sub

    ' Returns the folder for files dropped at a position. Files dropped on a file go into the folder it is in.
    Private Function GetDropFolder(ByVal x As Single, ByVal y As Single) As Integer
        Dim index As Integer = axSftTree1.Items.HitTest(x, y)
        Return If(index >= 0 AndAlso index < axSftTree1.Items.Count, FolderOf(index), -1)
    End Function

    ' The control highlights the item under the mouse pointer, and scrolls and expands folders.
    Private Sub axSftTree1_OLEDragOver(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_OLEDragOverEvent) Handles axSftTree1.OLEDragOver
        Dim index As Integer = -1
        If e.state <> CShort(SftTreeOLEDragOverConstants.leaveSftTree) AndAlso
            e.data.GetFormat(CShort(SftOLEClipboardConstants.sftCFFiles)) Then
            index = GetDropFolder(e.x, e.y)
        End If
        e.effect = If(index >= 0, EffectCopy, EffectNone)
        Dim text As String = If(index >= 0, "Copy to " & EntryOf(index).FullPath, "")
        If labelStatus.Text <> text Then
            labelStatus.Text = text
        End If
    End Sub

    ' The files are copied after this event, so the application they come from doesn't have to wait.
    Private Sub axSftTree1_OLEDragDrop(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_OLEDragDropEvent) Handles axSftTree1.OLEDragDrop
        Dim index As Integer = GetDropFolder(e.x, e.y)
        Dim files As String() = New String(e.data.Files.Count - 1) {}
        For i As Integer = 0 To files.Length - 1
            files(i) = e.data.Files(i + 1)
        Next
        If index >= 0 AndAlso files.Length > 0 Then
            e.effect = EffectCopy
            BeginInvoke(New Action(Of String(), String)(AddressOf CopyTo), files, EntryOf(index).FullPath)
        End If
    End Sub
End Class
