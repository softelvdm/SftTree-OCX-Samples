' SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

Option Explicit On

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
    Friend WithEvents textName As System.Windows.Forms.TextBox
    Friend WithEvents labelHelp As System.Windows.Forms.Label
    Friend WithEvents checkMouseMove As System.Windows.Forms.CheckBox
    Friend WithEvents buttonClear As System.Windows.Forms.Button
    Friend WithEvents listEvents As System.Windows.Forms.ListView
    Friend WithEvents columnEvent As System.Windows.Forms.ColumnHeader
    Friend WithEvents columnData As System.Windows.Forms.ColumnHeader
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.axSftTree1 = New AxSftTreeLib80.AxSftTree()
        Me.textName = New System.Windows.Forms.TextBox()
        Me.labelHelp = New System.Windows.Forms.Label()
        Me.checkMouseMove = New System.Windows.Forms.CheckBox()
        Me.buttonClear = New System.Windows.Forms.Button()
        Me.listEvents = New System.Windows.Forms.ListView()
        Me.columnEvent = New System.Windows.Forms.ColumnHeader()
        Me.columnData = New System.Windows.Forms.ColumnHeader()
        CType(Me.axSftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'axSftTree1
        '
        Me.axSftTree1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.axSftTree1.Location = New System.Drawing.Point(12, 12)
        Me.axSftTree1.Name = "axSftTree1"
        Me.axSftTree1.OcxState = CType(resources.GetObject("axSftTree1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftTree1.Size = New System.Drawing.Size(530, 236)
        Me.axSftTree1.TabIndex = 0
        '
        'textName
        '
        Me.textName.Location = New System.Drawing.Point(558, 223)
        Me.textName.Name = "textName"
        Me.textName.Size = New System.Drawing.Size(100, 20)
        Me.textName.TabIndex = 1
        Me.textName.Visible = False
        '
        'labelHelp
        '
        Me.labelHelp.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelHelp.Location = New System.Drawing.Point(558, 12)
        Me.labelHelp.Name = "labelHelp"
        Me.labelHelp.Size = New System.Drawing.Size(230, 180)
        Me.labelHelp.TabIndex = 2
        Me.labelHelp.Text = ""
        '
        'checkMouseMove
        '
        Me.checkMouseMove.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkMouseMove.Location = New System.Drawing.Point(558, 198)
        Me.checkMouseMove.Name = "checkMouseMove"
        Me.checkMouseMove.Size = New System.Drawing.Size(200, 17)
        Me.checkMouseMove.TabIndex = 3
        Me.checkMouseMove.Text = "Log &mouse movement"
        Me.checkMouseMove.UseVisualStyleBackColor = True
        '
        'buttonClear
        '
        Me.buttonClear.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonClear.Location = New System.Drawing.Point(558, 223)
        Me.buttonClear.Name = "buttonClear"
        Me.buttonClear.Size = New System.Drawing.Size(92, 25)
        Me.buttonClear.TabIndex = 4
        Me.buttonClear.Text = "&Clear Events"
        Me.buttonClear.UseVisualStyleBackColor = True
        '
        'listEvents
        '
        Me.listEvents.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.listEvents.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.columnEvent, Me.columnData})
        Me.listEvents.FullRowSelect = True
        Me.listEvents.HideSelection = False
        Me.listEvents.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable
        Me.listEvents.Location = New System.Drawing.Point(12, 260)
        Me.listEvents.Name = "listEvents"
        Me.listEvents.Size = New System.Drawing.Size(776, 300)
        Me.listEvents.TabIndex = 5
        Me.listEvents.UseCompatibleStateImageBehavior = False
        Me.listEvents.View = System.Windows.Forms.View.Details
        '
        'columnEvent
        '
        Me.columnEvent.Text = "Event"
        Me.columnEvent.Width = 340
        '
        'columnData
        '
        Me.columnData.Text = "Event Data"
        Me.columnData.Width = 415
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 572)
        Me.Controls.Add(Me.axSftTree1)
        Me.Controls.Add(Me.textName)
        Me.Controls.Add(Me.labelHelp)
        Me.Controls.Add(Me.checkMouseMove)
        Me.Controls.Add(Me.buttonClear)
        Me.Controls.Add(Me.listEvents)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftTree/OCX - Event Viewer"
        CType(Me.axSftTree1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()
    End Sub

#End Region

    <STAThread()> Shared Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New Form1())
    End Sub

    '--locate-marker--

    Private Const ColName As Integer = 0, ColModified As Integer = 1, ColSize As Integer = 2, ColShared As Integer = 3,
        ColCount As Integer = 4
    Private Const KindFile As Integer = 0, KindFolder As Integer = 1, KindLocked As Integer = 2        ' saved in the items' Data property

    Private Class Document
        Public Level As Integer, Kind As Integer
        Public Name As String, Modified As String, Size As String
        Public [Shared] As Boolean
        Public Sub New(ByVal lvl As Integer, ByVal type As Integer, ByVal title As String, ByVal [date] As String,
            Optional ByVal length As String = "", Optional ByVal share As Boolean = False)
            Level = lvl
            Kind = type
            Name = title
            Modified = [date]
            Size = length
            [Shared] = share
        End Sub
    End Class

    Private Shared ReadOnly documents As Document() = {
        New Document(0, KindFolder, "Contracts", "Nov 30, 2026"),
        New Document(1, KindFile, "Contoso Services Agreement.docx", "Nov 30, 2026", "84 KB", True),
        New Document(1, KindFile, "Fabrikam License.pdf", "Jun 12, 2026", "212 KB"),
        New Document(0, KindFolder, "Invoices", "Dec 18, 2026"),
        New Document(1, KindFolder, "November", "Dec 1, 2026"),
        New Document(2, KindFile, "Invoice 10233.pdf", "Nov 9, 2026", "61 KB"),
        New Document(2, KindFile, "Invoice 10234.pdf", "Nov 24, 2026", "58 KB"),
        New Document(1, KindFolder, "December", "Dec 18, 2026"),
        New Document(2, KindFile, "Invoice 10235.pdf", "Dec 18, 2026", "63 KB", True),
        New Document(0, KindLocked, "Personnel (locked)", "Oct 5, 2026"),
        New Document(0, KindFolder, "Reports", "Dec 15, 2026"),
        New Document(1, KindFile, "Annual Report.docx", "Dec 15, 2026", "1,240 KB", True),
        New Document(1, KindFile, "Quarterly Results.xlsx", "Oct 14, 2026", "97 KB")
    }

    Private lastEvent As String = ""        ' the last event logged, so repeated events are collapsed
    Private lastEventRepeated As Boolean
    Private icons As Icon() = New Icon(2) {}        ' one for each kind of item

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
        textName.MaxLength = 100
        InitTree()
        SizeColumns()
        labelHelp.Text = "The tree control's events are listed below with their arguments." & vbLf & vbLf &
            ("- Expand and collapse folders." & vbLf) &
            ("- Drag files and folders into another folder. The locked folder refuses them." & vbLf) &
            ("- Press F2, or click the name of the selected item again, to change it. The characters \ / : * ? are refused." & vbLf) &
            ("- Click a check box or press Space to share a file." & vbLf) & "- Resize and reorder the columns."
        ClearEvents()
    End Sub

    Private Sub Form1_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        For Each icon As Icon In icons
            icon.Dispose()
        Next
    End Sub

    Private Sub InitTree()
        Dim titles As String() = {"Name", "Modified", "Size", "Shared"}
        Dim widths As Integer() = {200, 90, 70, 60}

        ' pixel values, such as column widths, are for 96 DPI
        axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch
        axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto
        axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto

        axSftTree1.ColumnsObj.Count = ColCount
        For col As Short = 0 To ColCount - 1
            axSftTree1.get_Column(col).WidthPix = widths(col)
            axSftTree1.get_Header(col).Text = titles(col)
        Next
        axSftTree1.get_Column(ColSize).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Header(ColSize).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Column(ColShared).CellHAlign = SftTreeHAlignConstants.halignSftTreeCenter
        axSftTree1.get_Header(ColShared).TextHAlign = SftTreeHAlignConstants.halignSftTreeCenter
        axSftTree1.ColumnsObj.OpenEnded = False
        axSftTree1.Headers.Reorderable = True
        axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne

        ' clicks on the expand/collapse buttons and the arrow keys expand and collapse the items
        axSftTree1.AutoRespond = True
        axSftTree1.ButtonStyle = SftTreeButtonStyleConstants.buttonsSftTreeAll
        axSftTree1.ShowTruncated = True
        axSftTree1.ButtonAppearance = SftTreeButtonAppearanceConstants.buttonsSftTreeAutoThemeVista
        axSftTree1.Items.TreeLineStyle = SftTreeTreeLineStyleConstants.treeSftTreeAutomatic0
        axSftTree1.Items.GridStyle = SftTreeGridStyleConstants.gridSftTreeHorz
        axSftTree1.Items.SelectStyle = SftTreeSelectStyleConstants.selectSftTreeAll
        axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll
        axSftTree1.Items.FlybyHighlightStyle = SftTreeFlybyHighlightStyleConstants.flybySftTreeAllColumns
        ' items are dragged once the mouse moves with the button down
        axSftTree1.DragMethod = SftTreeDragMethodConstants.dragSftTreeAuto
        axSftTree1.DragType = SftTreeDragTypeConstants.dragSftTreeBmpPixImm
        axSftTree1.Items.DropHighlightStyle = SftTreeDropHighlightStyleConstants.dropSftTreeOnTop
        axSftTree1.Items.AutoExpandDragDrop = True
        ' keys for what the mouse does on headers and check boxes
        axSftTree1.CommandKeys = CInt(SftTreeCommandKeyConstants.keySftTreeAll)

        axSftTree1.BulkUpdate = True
        For Each document As Document In documents
            Dim index As Integer = axSftTree1.Items.Add(document.Name)
            Dim item As SftTreeItem = axSftTree1.get_Item(index)
            item.Level = CShort(document.Level)
            item.Data = document.Kind
            item.Cell(ColModified).Text = document.Modified
            item.Cell(ColSize).Text = document.Size
            If document.Kind = KindFile Then
                Dim check As SftPictureObject = item.Cell(ColShared).Image
                check.Width = ForDpi(14)
                check.Height = ForDpi(14)
                check.Appearance = If(document.Shared, SftPictureImageConstants.sftImageCheckboxYes,
                    SftPictureImageConstants.sftImageCheckboxNo)
            End If
        Next
        SetItemIcons()
        axSftTree1.BulkUpdate = False
        axSftTree1.Items.Current = 0
        axSftTree1.get_Item(0).Selected = True
    End Sub

    ' Pictures are loaded in the size needed at the DPI of the screen.
    Private Function ForDpi(ByVal pixels As Integer) As Integer
        Return pixels * axSftTree1.DPI \ 96
    End Function

    Private Sub SetItemIcons()
        Dim ids As Integer() = {StockIcon.Document, StockIcon.Folder, StockIcon.Lock}
        For i As Integer = 0 To ids.Length - 1
            icons(i) = StockIcon.Load(ids(i), ForDpi(16))
        Next
        ' an item's own picture is only shown if there are pictures for all items
        SetIcon(axSftTree1.Items.ItemImageExpandable, KindFolder)
        SetIcon(axSftTree1.Items.ItemImageExpanded, KindFolder)
        SetIcon(axSftTree1.Items.ItemImageLeaf, KindFile)
        For i As Integer = 0 To axSftTree1.Items.Count - 1
            SetIcon(axSftTree1.get_Item(i).Image, KindOf(i))
        Next
    End Sub

    Private Sub SetIcon(ByVal picture As SftPictureObject, ByVal kind As Integer)
        picture.IconHandle = CInt(icons(kind).Handle)
    End Sub

    Private Function KindOf(ByVal index As Integer) As Integer
        Return axSftTree1.get_Item(index).Data
    End Function

    Private Function ItemName(ByVal index As Integer) As String
        If index < 0 OrElse index >= axSftTree1.Items.Count Then
            Return ""
        End If
        Return axSftTree1.get_Cell(index, ColName).Text
    End Function

    Private Shared Function IsNameValid(ByVal text As String) As Boolean
        Return text.Length > 0 AndAlso text.IndexOfAny(New Char() {"\"c, "/"c, ":"c, "*"c, "?"c}) < 0
    End Function

    ' Edits a name with the form's text box. The Edit... events show, check and save it.
    Private Sub EditName(ByVal index As Integer)
        axSftTree1.get_Cell(index, ColName).Edit(0, Nothing)
    End Sub

    Private Sub ToggleShared(ByVal index As Integer)
        If KindOf(index) <> KindFile Then
            Return
        End If
        Dim check As SftPictureObject = axSftTree1.get_Cell(index, ColShared).Image
        If check.Appearance = SftPictureImageConstants.sftImageCheckboxYes Then
            check.Appearance = SftPictureImageConstants.sftImageCheckboxNo
        Else
            check.Appearance = SftPictureImageConstants.sftImageCheckboxYes
        End If
    End Sub

    ' Returns the folder the dragged item goes into if it's dropped on an item, or -1.
    Private Function DropFolder(ByVal index As Integer) As Integer
        Dim dragged As Integer = axSftTree1.Items.Current
        If index < 0 OrElse KindOf(dragged) = KindLocked Then
            Return -1
        End If
        If KindOf(index) = KindFile Then
            index = axSftTree1.get_Item(index).Parent
        End If
        If index < 0 OrElse KindOf(index) = KindLocked Then
            Return -1
        End If
        If index >= dragged AndAlso index <= dragged + axSftTree1.get_Item(dragged).DependentAllCount Then
            Return -1        ' a folder can't be moved into itself
        End If
        Return index
    End Function

    ' Moves an item and its dependents to the end of a folder.
    Private Sub MoveToFolder(ByVal index As Integer, ByVal folder As Integer)
        Dim target As SftTreeItem = axSftTree1.get_Item(folder)
        Dim count As Integer = 1 + axSftTree1.get_Item(index).DependentAllCount
        Dim levels As Integer = target.Level + 1 - axSftTree1.get_Item(index).Level

        axSftTree1.BulkUpdate = True
        target.Expand(True, False)
        Dim [to] As Integer = folder + 1 + target.DependentAllCount
        axSftTree1.Items.Move(index, count, [to])
        If [to] > index Then
            [to] -= count
        End If
        For i As Integer = [to] To [to] + count - 1
            axSftTree1.get_Item(i).Level = CShort((axSftTree1.get_Item(i).Level + levels))
        Next
        axSftTree1.Items.Current = [to]
        axSftTree1.get_Item([to]).Selected = True
        axSftTree1.BulkUpdate = False
    End Sub

    Private Sub SizeColumns()
        columnEvent.Width = listEvents.ClientSize.Width * 45 \ 100
        columnData.Width = listEvents.ClientSize.Width - columnEvent.Width
    End Sub

    Private Sub listEvents_Resize(ByVal sender As Object, ByVal e As EventArgs) Handles listEvents.Resize
        If listEvents.IsHandleCreated Then
            listEvents.BeginInvoke(New MethodInvoker(AddressOf SizeColumns))        ' once the list has its new size
        End If
    End Sub

    Private Sub AddEvent(ByVal title As String, ByVal data As String)
        If Not listEvents.IsHandleCreated Then
            Return        ' while the form is created
        End If
        If lastEvent = title Then
            If lastEventRepeated Then
                Return
            End If
            lastEventRepeated = True
            data = "Additional " & title & " events ... now suppressed"
        Else
            lastEvent = title
            lastEventRepeated = False
        End If
        Dim item As ListViewItem = listEvents.Items.Add(title)
        item.SubItems.Add(data)
        listEvents.SelectedItems.Clear()
        item.Selected = True
        item.EnsureVisible()
    End Sub

    ' Lists an event with its arguments, the item it is for and what this sample does about it.
    Private Sub LogEvent(ByVal name As String, Optional ByVal data As String = "", Optional ByVal item As String = "",
        Optional ByVal note As String = "")
        Dim title As String = name
        If item.Length > 0 Then
            title &= (" (" & item & ")")
        End If
        If note.Length > 0 Then
            title &= (" - " & note)
        End If
        AddEvent(title, data)
    End Sub

    Private Sub ClearEvents()
        listEvents.Items.Clear()
        lastEvent = ""
        lastEventRepeated = False
    End Sub

    Private Sub buttonClear_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonClear.Click
        ClearEvents()
    End Sub

    ' The events left out here are for virtual mode, sorting, OLE drag & drop and the built-in cell editing of earlier versions.

    Private Sub axSftTree1_FocusIn(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.FocusIn
        LogEvent("FocusIn")
    End Sub

    Private Sub axSftTree1_FocusOut(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.FocusOut
        LogEvent("FocusOut")
    End Sub

    Private Sub axSftTree1_CaretChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_CaretChangeEvent) Handles axSftTree1.CaretChange
        LogEvent("CaretChange", "ItemIndex=" & e.itemIndex, ItemName(e.itemIndex))
    End Sub

    Private Sub axSftTree1_SelectionChange(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.SelectionChange
        LogEvent("SelectionChange")
    End Sub

    Private Sub axSftTree1_TopChange(ByVal sender As Object, ByVal e As _DSftTreeEvents_TopChangeEvent) Handles axSftTree1.TopChange
        LogEvent("TopChange", "ItemIndex=" & e.itemIndex, ItemName(e.itemIndex))
    End Sub

    Private Sub axSftTree1_OffsetChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_OffsetChangeEvent) Handles axSftTree1.OffsetChange
        LogEvent("OffsetChange", "Offset=" & e.offset)
    End Sub

    Private Sub axSftTree1_ItemClick(ByVal sender As Object, ByVal e As _DSftTreeEvents_ItemClickEvent) Handles axSftTree1.ItemClick
        LogEvent("ItemClick", "ItemIndex=" & e.itemIndex & " ColIndex=" & e.colIndex & " AreaType=" & CType(e.areaType,
            SftTreeAreaTypeConstants).ToString() & " Button=" & e.button & " Shift=" & e.shift, ItemName(e.itemIndex))
        If e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeCellGraphic) Then
            ToggleShared(e.itemIndex)
        End If
    End Sub

    Private Sub axSftTree1_ItemDblClick(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemDblClickEvent) Handles axSftTree1.ItemDblClick
        LogEvent("ItemDblClick", "ItemIndex=" & e.itemIndex & " ColIndex=" & e.colIndex & " AreaType=" & CType(e.areaType,
            SftTreeAreaTypeConstants).ToString() & " Button=" & e.button & " Shift=" & e.shift, ItemName(e.itemIndex))
        If e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeCellGraphic) Then
            ToggleShared(e.itemIndex)
        ElseIf e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeColumnRes) Then
            axSftTree1.get_Column(e.colIndex).MakeOptimal()
        End If
    End Sub

    Private Sub axSftTree1_ItemClickAgain(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemClickAgainEvent) Handles axSftTree1.ItemClickAgain
        LogEvent("ItemClickAgain", "ItemIndex=" & e.itemIndex & " ColIndex=" & e.colIndex & " Button=" & e.button,
            ItemName(e.itemIndex))
        If e.colIndex = ColName Then
            EditName(e.itemIndex)
        End If
    End Sub

    Private Sub axSftTree1_ItemExpanded(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemExpandedEvent) Handles axSftTree1.ItemExpanded
        LogEvent("ItemExpanded", "ItemIndex=" & e.itemIndex, ItemName(e.itemIndex))
    End Sub

    Private Sub axSftTree1_ItemCollapsed(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemCollapsedEvent) Handles axSftTree1.ItemCollapsed
        LogEvent("ItemCollapsed", "ItemIndex=" & e.itemIndex, ItemName(e.itemIndex))
    End Sub

    Private Sub axSftTree1_FlybyHighlightEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_FlybyHighlightEvent) Handles axSftTree1.FlybyHighlightEvent
        LogEvent("FlybyHighlight", "ItemIndex=" & e.itemIndex, ItemName(e.itemIndex))
    End Sub

    Private Sub axSftTree1_EditAllowed(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_EditAllowedEvent) Handles axSftTree1.EditAllowed
        If KindOf(e.itemIndex) = KindLocked Then
            e.allowed = False
        End If
        LogEvent("EditAllowed", "ItemIndex=" & e.itemIndex & " ColIndex=" & e.colIndex & " Allowed=" & e.allowed,
            ItemName(e.itemIndex), If(e.allowed, "", "refused, the folder is locked"))
    End Sub

    Private Sub axSftTree1_EditInitializing(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_EditInitializingEvent) Handles axSftTree1.EditInitializing
        LogEvent("EditInitializing", "EditIndex=" & e.editIndex & " EditCol=" & e.editCol & " LeftPix=" & e.leftPix & " TopPix=" &
            e.topPix & " WidthPix=" & e.widthPix & " HeightPix=" & e.heightPix, ItemName(e.editIndex))
        ' the text box is centered on the cell, Enter is reported by EditNavigating and Escape ends editing without the new name
        textName.Width = e.widthPix
        textName.Text = ItemName(e.editIndex)
        textName.SelectAll()
        e.topPix += (e.heightPix - textName.Height) \ 2
        e.heightPix = textName.Height
        e.window = CInt(textName.Handle)
        axSftTree1.CellEditIntercept(CInt(Keys.Enter), SftTreeCellEditInterceptStyleConstants.cellEditInterceptSftTreeChar)
    End Sub

    Private Sub axSftTree1_EditInitialized(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_EditInitializedEvent) Handles axSftTree1.EditInitialized
        LogEvent("EditInitialized", "EditIndex=" & e.editIndex & " EditCol=" & e.editCol & " LeftPix=" & e.leftPix & " TopPix=" &
            e.topPix & " WidthPix=" & e.widthPix & " HeightPix=" & e.heightPix & " Positioned=" & e.positioned, ItemName(e.editIndex))
    End Sub

    Private Sub axSftTree1_EditNavigating(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_EditNavigatingEvent) Handles axSftTree1.EditNavigating
        LogEvent("EditNavigating", "Key=0x" & e.key.ToString("X2") & " Shift=" & e.shift & " ItemIndex=" & e.itemIndex & " ColIndex=" &
            e.colIndex, ItemName(e.itemIndex))
        If e.key = CInt(Keys.Enter) Then
            axSftTree1.EndEdit(True)
        End If
    End Sub

    Private Sub axSftTree1_EditValidate(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_EditValidateEvent) Handles axSftTree1.EditValidate
        e.inputValid = IsNameValid(textName.Text)
        LogEvent("EditValidate", "EditIndex=" & e.editIndex & " EditCol=" & e.editCol & " InputValid=" & e.inputValid,
            ItemName(e.editIndex), If(e.inputValid, "", "refused, not a valid name"))
    End Sub

    Private Sub axSftTree1_EditEnding(ByVal sender As Object, ByVal e As _DSftTreeEvents_EditEndingEvent) Handles axSftTree1.EditEnding
        LogEvent("EditEnding", "EditIndex=" & e.editIndex & " EditCol=" & e.editCol & " SaveInput=" & e.saveInput,
            ItemName(e.editIndex))
        If e.saveInput Then
            axSftTree1.get_Cell(e.editIndex, e.editCol).Text = textName.Text
        End If
        textName.Visible = False
    End Sub

    Private Sub axSftTree1_EditEnded(ByVal sender As Object, ByVal e As _DSftTreeEvents_EditEndedEvent) Handles axSftTree1.EditEnded
        LogEvent("EditEnded", "Accepted=" & e.accepted & " ItemIndex=" & e.itemIndex & " ColIndex=" & e.colIndex,
            ItemName(e.itemIndex))
    End Sub

    Private Sub axSftTree1_AutoDragging(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_AutoDraggingEvent) Handles axSftTree1.AutoDragging
        e.allowed = DropFolder(e.itemIndex) >= 0
        LogEvent("AutoDragging", "ItemIndex=" & e.itemIndex & " Button=" & e.button & " Shift=" & e.shift & " Allowed=" & e.allowed,
            ItemName(e.itemIndex))
    End Sub

    Private Sub axSftTree1_AutoEndDragging(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_AutoEndDraggingEvent) Handles axSftTree1.AutoEndDragging
        LogEvent("AutoEndDragging", "ItemIndex=" & e.itemIndex & " Button=" & e.button & " Shift=" & e.shift & " Allowed=" & e.allowed,
            ItemName(e.itemIndex))
        If e.allowed Then
            MoveToFolder(axSftTree1.Items.Current, DropFolder(e.itemIndex))
        End If
    End Sub

    Private Sub axSftTree1_AutoCancelDragging(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.AutoCancelDragging
        LogEvent("AutoCancelDragging")
    End Sub

    Private Sub axSftTree1_ColumnSizeStarted(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.ColumnSizeStarted
        LogEvent("ColumnSizeStarted")
    End Sub

    Private Sub axSftTree1_ColumnSize(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.ColumnSize
        LogEvent("ColumnSize")
    End Sub

    Private Sub axSftTree1_ColumnSizeEnded(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.ColumnSizeEnded
        LogEvent("ColumnSizeEnded")
    End Sub

    Private Sub axSftTree1_ColumnsReordered(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.ColumnsReordered
        LogEvent("ColumnsReordered")
    End Sub

    Private Sub axSftTree1_KeyDownEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_KeyDownEvent) Handles axSftTree1.KeyDownEvent
        LogEvent("KeyDown", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
        If e.keyCode = CShort(Keys.F2) Then
            EditName(axSftTree1.Items.Current)
            e.keyCode = 0        ' handled
        ElseIf e.keyCode = CShort(Keys.Space) Then
            ToggleShared(axSftTree1.Items.Current)
            e.keyCode = 0
        End If
    End Sub

    Private Sub axSftTree1_KeyPressEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_KeyPressEvent) Handles axSftTree1.KeyPressEvent
        LogEvent("KeyPress", "KeyAscii=" & e.keyAscii)
    End Sub

    Private Sub axSftTree1_KeyUpEvent(ByVal sender As Object, ByVal e As _DSftTreeEvents_KeyUpEvent) Handles axSftTree1.KeyUpEvent
        LogEvent("KeyUp", "KeyCode=0x" & e.keyCode.ToString("X2") & " Shift=" & e.shift)
    End Sub

    Private Sub axSftTree1_MouseDownEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_MouseDownEvent) Handles axSftTree1.MouseDownEvent
        LogEvent("MouseDown", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.x & " y=" & e.y)
    End Sub

    Private Sub axSftTree1_MouseUpEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_MouseUpEvent) Handles axSftTree1.MouseUpEvent
        LogEvent("MouseUp", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.x & " y=" & e.y)
    End Sub

    Private Sub axSftTree1_MouseMoveEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_MouseMoveEvent) Handles axSftTree1.MouseMoveEvent
        If Not checkMouseMove.Checked Then
            Return
        End If
        LogEvent("MouseMove", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.x & " y=" & e.y)
    End Sub

    Private Sub axSftTree1_MouseEnterControl(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.MouseEnterControl
        LogEvent("MouseEnterControl")
    End Sub

    Private Sub axSftTree1_MouseLeaveControl(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.MouseLeaveControl
        LogEvent("MouseLeaveControl")
    End Sub

    Private Sub axSftTree1_ContextMenuEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ContextMenuEvent) Handles axSftTree1.ContextMenuEvent
        LogEvent("ContextMenu", "Button=" & e.button & " Shift=" & e.shift & " x=" & e.x & " y=" & e.y)
    End Sub

    Private Sub axSftTree1_ToolTipCell(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ToolTipCellEvent) Handles axSftTree1.ToolTipCell
        LogEvent("ToolTipCell", "Text=" & e.text & " ItemIndex=" & e.itemIndex & " ColIndex=" & e.colIndex, ItemName(e.itemIndex))
    End Sub

    Private Sub axSftTree1_ToolTipVScroll(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ToolTipVScrollEvent) Handles axSftTree1.ToolTipVScroll
        LogEvent("ToolTipVScroll", "Text=" & e.text & " ItemIndex=" & e.itemIndex & " ColIndex=" & e.colIndex, ItemName(e.itemIndex))
    End Sub

    Private Sub axSftTree1_DarkModeChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_DarkModeChangeEvent) Handles axSftTree1.DarkModeChange
        LogEvent("DarkModeChange", "Active=" & e.active)
    End Sub

    Private Sub axSftTree1_HighContrastChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_HighContrastChangeEvent) Handles axSftTree1.HighContrastChange
        LogEvent("HighContrastChange", "Active=" & e.active)
    End Sub

    Private Sub axSftTree1_DPIChanged(ByVal sender As Object, ByVal e As _DSftTreeEvents_DPIChangedEvent) Handles axSftTree1.DPIChanged
        LogEvent("DPIChanged", "DPI=" & e.dPI)
    End Sub
End Class
