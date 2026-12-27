' SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

Option Explicit On

Imports System.Collections.Generic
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
    Friend WithEvents labelFind As System.Windows.Forms.Label
    Friend WithEvents textFind As System.Windows.Forms.TextBox
    Friend WithEvents buttonFindNext As System.Windows.Forms.Button
    Friend WithEvents checkFollow As System.Windows.Forms.CheckBox
    Friend WithEvents labelStatus As System.Windows.Forms.Label
    Friend WithEvents axSftTree1 As AxSftTreeLib80.AxSftTree
    Friend WithEvents textDetails As System.Windows.Forms.TextBox
    Friend WithEvents timer1 As System.Windows.Forms.Timer
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.components = New System.ComponentModel.Container()
        Me.labelFind = New System.Windows.Forms.Label()
        Me.textFind = New System.Windows.Forms.TextBox()
        Me.buttonFindNext = New System.Windows.Forms.Button()
        Me.checkFollow = New System.Windows.Forms.CheckBox()
        Me.labelStatus = New System.Windows.Forms.Label()
        Me.axSftTree1 = New AxSftTreeLib80.AxSftTree()
        Me.textDetails = New System.Windows.Forms.TextBox()
        Me.timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.axSftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'labelFind
        '
        Me.labelFind.Location = New System.Drawing.Point(11, 16)
        Me.labelFind.Name = "labelFind"
        Me.labelFind.Size = New System.Drawing.Size(33, 13)
        Me.labelFind.TabIndex = 0
        Me.labelFind.Text = "F&ind:"
        '
        'textFind
        '
        Me.textFind.Location = New System.Drawing.Point(46, 12)
        Me.textFind.Name = "textFind"
        Me.textFind.Size = New System.Drawing.Size(225, 20)
        Me.textFind.TabIndex = 1
        '
        'buttonFindNext
        '
        Me.buttonFindNext.Location = New System.Drawing.Point(279, 10)
        Me.buttonFindNext.Name = "buttonFindNext"
        Me.buttonFindNext.Size = New System.Drawing.Size(84, 25)
        Me.buttonFindNext.TabIndex = 2
        Me.buttonFindNext.Text = "Find &Next"
        Me.buttonFindNext.UseVisualStyleBackColor = True
        '
        'checkFollow
        '
        Me.checkFollow.Location = New System.Drawing.Point(381, 14)
        Me.checkFollow.Name = "checkFollow"
        Me.checkFollow.Size = New System.Drawing.Size(135, 17)
        Me.checkFollow.TabIndex = 3
        Me.checkFollow.Text = "&Follow new records"
        Me.checkFollow.UseVisualStyleBackColor = True
        '
        'labelStatus
        '
        Me.labelStatus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelStatus.Location = New System.Drawing.Point(530, 16)
        Me.labelStatus.Name = "labelStatus"
        Me.labelStatus.Size = New System.Drawing.Size(299, 13)
        Me.labelStatus.TabIndex = 4
        Me.labelStatus.Text = ""
        Me.labelStatus.TextAlign = System.Drawing.ContentAlignment.TopRight
        '
        'axSftTree1
        '
        Me.axSftTree1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.axSftTree1.Location = New System.Drawing.Point(11, 42)
        Me.axSftTree1.Name = "axSftTree1"
        Me.axSftTree1.OcxState = CType(resources.GetObject("axSftTree1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftTree1.Size = New System.Drawing.Size(818, 390)
        Me.axSftTree1.TabIndex = 5
        '
        'textDetails
        '
        Me.textDetails.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.textDetails.Location = New System.Drawing.Point(11, 441)
        Me.textDetails.Name = "textDetails"
        Me.textDetails.Size = New System.Drawing.Size(818, 84)
        Me.textDetails.TabIndex = 6
        Me.textDetails.Multiline = True
        Me.textDetails.ReadOnly = True
        Me.textDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        '
        'timer1
        '
        Me.timer1.Interval = 250
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.AcceptButton = Me.buttonFindNext
        Me.ClientSize = New System.Drawing.Size(840, 536)
        Me.Controls.Add(Me.labelFind)
        Me.Controls.Add(Me.textFind)
        Me.Controls.Add(Me.buttonFindNext)
        Me.Controls.Add(Me.checkFollow)
        Me.Controls.Add(Me.labelStatus)
        Me.Controls.Add(Me.axSftTree1)
        Me.Controls.Add(Me.textDetails)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftTree/OCX - Log Viewer"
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

    Private Const ColRecord As Integer = 0, ColTime As Integer = 1, ColLevel As Integer = 2, ColSource As Integer = 3,
        ColDuration As Integer = 4, ColMessage As Integer = 5, ColCount As Integer = 6
    Private Const LevelInfo As Integer = 1, LevelWarning As Integer = 2, LevelError As Integer = 3
    Private Const FirstRecords As Integer = 1000000        ' records when the application starts
    Private Const RecordTime As Integer = 250        ' milliseconds from one record to the next
    ' commands of the menus, the first two are followed by the number of the level or source
    Private Const MenuLevel As Integer = 0, MenuSource As Integer = 100, MenuOnlyLevel As Integer = 200,
        MenuOnlySource As Integer = 201, MenuShowAll As Integer = 202

    Private Class LogMessage
        Public Level As Integer, Source As Integer
        Public Text As String
        Public Sub New(ByVal lvl As Integer, ByVal src As Integer, ByVal format As String)
            Level = lvl
            Source = src
            Text = format
        End Sub
    End Class

    Private Structure LogRecord
        Public Message As LogMessage
        Public Number As Integer, Duration As Integer
    End Structure

    Private Shared ReadOnly levelNames As String() = {"Debug", "Info", "Warning", "Error"}
    Private Shared ReadOnly sourceNames As String() = {"Cache", "Database", "Mail", "Payments", "Scheduler", "Web"}
    Private Shared ReadOnly messages As LogMessage() = {
        New LogMessage(0, 0, "Session {0} was found"),
        New LogMessage(0, 0, "Product {0} was added"),
        New LogMessage(0, 1, "Query returned {0} rows"),
        New LogMessage(0, 4, "Job {0} isn't due yet"),
        New LogMessage(1, 5, "GET /products/{0}"),
        New LogMessage(1, 5, "GET /orders/{0}"),
        New LogMessage(1, 5, "POST /cart/{0}"),
        New LogMessage(1, 2, "Message {0} was sent"),
        New LogMessage(1, 3, "Payment {0} was approved"),
        New LogMessage(1, 4, "Job {0} is finished"),
        New LogMessage(2, 5, "GET /products/{0} was answered with 404, the product doesn't exist"),
        New LogMessage(2, 1, "Query {0} took longer than expected"),
        New LogMessage(2, 2, "Message {0} couldn't be delivered and will be sent again"),
        New LogMessage(2, 0, "Product {0} was removed because memory is low"),
        New LogMessage(3, 1, "Transaction {0} was rolled back because of a deadlock"),
        New LogMessage(3, 5, "POST /cart/{0} was answered with 500, the server failed"),
        New LogMessage(3, 3, "Payment {0} failed, the bank doesn't answer")
    }
    Private Const FirstWarning As Integer = 10, FirstError As Integer = 14        ' in the array

    Private startTime As DateTime        ' the time of the first record
    Private records As Integer = FirstRecords        ' records in the log
    Private shownRecords As Integer        ' the ones the tree control shows
    Private Const AllLevels As Integer = 15, AllSources As Integer = 63
    Private levelFilter As Integer = AllLevels        ' a bit for every level and source shown
    Private sourceFilter As Integer = AllSources
    Private filtered As Boolean        ' some levels or sources are hidden
    Private searched As Integer        ' records the filter was applied to
    Private matches As List(Of Integer) = New List(Of Integer)()        ' the records it shows
    Private icons As Icon() = New Icon(3) {}        ' by level

    Private Shared Function Ole(ByVal color As Color) As UInteger
        Return CUInt(ColorTranslator.ToOle(color))
    End Function

    ' The records are made up when they are needed, always the same for the same number.
    ' An application would read them from a file or a database.
    Private Shared Function GetRecord(ByVal number As Integer) As LogRecord
        Dim entry As LogRecord = New LogRecord()
        Dim hash As Long = ((number + 1L) * 1597334677) And &H7FFFFFFF
        hash = ((hash Xor (hash >> 15)) * 812015929) And &H7FFFFFFF
        hash = hash Xor (hash >> 13)
        Dim permille As Integer = CInt((hash Mod 1000))
        Dim rest As Integer = CInt((hash \ 1000))
        If permille < 6 Then
            entry.Message = messages(FirstError + rest Mod (messages.Length - FirstError))
        ElseIf permille < 60 Then
            entry.Message = messages(FirstWarning + rest Mod (FirstError - FirstWarning))
        Else
            entry.Message = messages(rest Mod FirstWarning)
        End If
        entry.Number = 1000 + rest Mod 8999
        entry.Duration = If(permille < 60, 900 + rest Mod 4000, 2 + rest Mod 180)
        Return entry
    End Function

    Private Shared Function TextOf(ByVal entry As LogRecord) As String
        Return String.Format(entry.Message.Text, entry.Number)
    End Function

    Private Function TimeOf(ByVal number As Integer) As String
        Return startTime.AddMilliseconds(CDbl(number) * RecordTime).ToString("yyyy-MM-dd HH:mm:ss.fff")
    End Function

    Private Function RecordOfItem(ByVal index As Integer) As Integer
        Return If(filtered, matches(index), index)
    End Function

    ' Returns the item of a record or, if the filter hides it, of the first one shown after it.
    Private Function ItemOfRecord(ByVal number As Integer) As Integer
        Dim index As Integer = number
        If filtered Then
            index = matches.BinarySearch(number)
            If index < 0 Then
                index = -index - 1
            End If
        End If
        Return Math.Min(index, shownRecords - 1)
    End Function

    ' Filters the records that were added since the last call.
    Private Sub FilterRecords()
        If filtered Then
            While searched < records
                Dim message As LogMessage = GetRecord(searched).Message
                If (levelFilter And (1 << message.Level)) <> 0 AndAlso (sourceFilter And (1 << message.Source)) <> 0 Then
                    matches.Add(searched)
                End If
                searched += 1
            End While
            shownRecords = matches.Count
        Else
            shownRecords = records
        End If
    End Sub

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
        startTime = DateTime.Now.AddMilliseconds(-CDbl(FirstRecords) * RecordTime)
        InitTree()
        SetFilter(AllLevels, AllSources)
        axSftTree1.Items.RecalcHorizontalExtent()
        axSftTree1.Splitter.MakeOptimal()
        SelectItem(shownRecords - 1)
        ActiveControl = axSftTree1
        timer1.Start()
    End Sub

    Private Sub Form1_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        For i As Integer = LevelInfo To LevelError
            icons(i).Dispose()
        Next
    End Sub

    Private Sub InitTree()
        Dim titles As String() = {"Record", "Time", "Level", "Source", "Duration", "Message"}
        Dim widths As Integer() = {70, 140, 110, 110, 65, 340}

        ' the tree control doesn't store any items, it asks for the ones it displays with the VirtualItem event
        axSftTree1.VirtualMode = True

        ' pixel values, such as column widths, are for 96 DPI
        axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch
        axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto
        axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto

        For col As Short = 0 To ColCount - 1
            axSftTree1.get_Column(col).WidthPix = widths(col)
            axSftTree1.get_Header(col).Text = titles(col)
            axSftTree1.get_Header(col).RemainUp = True
        Next
        axSftTree1.get_Column(ColRecord).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Header(ColRecord).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Column(ColDuration).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Header(ColDuration).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Column(ColMessage).ToolTip = True
        axSftTree1.get_Header(ColLevel).Button = SftTreeHeaderButtonConstants.headerButtonSftTreeFilter
        axSftTree1.get_Header(ColSource).Button = SftTreeHeaderButtonConstants.headerButtonSftTreeFilter
        axSftTree1.RowHeaders.Appearance = SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeNone
        axSftTree1.Scrollbars = SftTreeScrollbarsConstants.scrollSftTreeBoth
        axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne
        axSftTree1.Headers.Reorderable = True
        axSftTree1.ColumnsObj.OpenEnded = True

        axSftTree1.ShowTruncated = True
        axSftTree1.Items.TreeLineStyle = SftTreeTreeLineStyleConstants.treeSftTreeNone
        axSftTree1.Items.GridStyle = SftTreeGridStyleConstants.gridSftTreeBoth
        axSftTree1.Items.SelectStyle = SftTreeSelectStyleConstants.selectSftTreeAll
        axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll
        axSftTree1.Items.CharSearchMode = SftTreeCharSearchModeConstants.searchSftTreeNone
        axSftTree1.Items.ScrollTips = True        ' the time while the scroll bar is dragged, see ToolTipVScroll
        axSftTree1.Items.CalcLimit = 100        ' items looked at for the best column width

        Dim size As Integer = axSftTree1.DPI * 16 \ 96        ' the icons are loaded in the size needed at the DPI of the screen
        icons(LevelInfo) = StockIcon.Load(StockIcon.Information, size)
        icons(LevelWarning) = StockIcon.Load(StockIcon.Warning, size)
        icons(LevelError) = StockIcon.Load(StockIcon.Error, size)
        axSftTree1.VirtualImageSizes(0, 0, size, size, 0, 0, 0, 0)
    End Sub

    ' The tree control needs an item it displays.
    Private Sub axSftTree1_VirtualItem(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_VirtualItemEvent) Handles axSftTree1.VirtualItem
        Dim number As Integer = RecordOfItem(e.rowIndex)
        Dim entry As LogRecord = GetRecord(number)
        Dim item As SftTreeItem = e.itemObject.Item

        item.Cell(ColRecord).Text = (number + 1).ToString("N0")
        item.Cell(ColTime).Text = TimeOf(number)
        item.Cell(ColLevel).Text = levelNames(entry.Message.Level)
        item.Cell(ColSource).Text = sourceNames(entry.Message.Source)
        item.Cell(ColDuration).Text = entry.Duration & " ms"
        item.Cell(ColMessage).Text = TextOf(entry)
        If entry.Message.Level >= LevelInfo Then
            item.Cell(ColLevel).Image.IconHandle = CInt(icons(entry.Message.Level).Handle)
        End If
        If entry.Message.Level = LevelError AndAlso Not axSftTree1.HighContrastActive Then
            Dim back As UInteger = Ole(If(axSftTree1.DarkModeActive, Color.FromArgb(78, 34, 34), Color.FromArgb(255, 230, 230)))
            For col As Short = 0 To ColCount - 1
                item.Cell(col).BackColor = back
            Next
        End If
    End Sub

    Private Sub ShowDetails()
        Dim index As Integer = axSftTree1.Items.Current
        Dim text As String = ""
        If index >= 0 AndAlso index < shownRecords Then
            Dim number As Integer = RecordOfItem(index)
            Dim entry As LogRecord = GetRecord(number)
            text = TextOf(entry) & (vbCrLf & vbCrLf) & String.Format("Record {0:N0}, {1}", number + 1, TimeOf(number)) & vbCrLf &
                String.Format("{0} from {1}, {2} ms", levelNames(entry.Message.Level), sourceNames(entry.Message.Source),
                entry.Duration)
        End If
        textDetails.Text = text
    End Sub

    Private Sub SelectItem(ByVal index As Integer)
        If index >= 0 Then
            axSftTree1.Items.Current = index
            axSftTree1.get_Item(index).Selected = True
            axSftTree1.get_Item(index).MakeVisible()
        End If
        ShowDetails()
    End Sub

    ' Tells the tree control how many items there are now. It forgets the selection, so the application selects an item again.
    Private Sub UpdateCount(ByVal number As Integer)
        axSftTree1.BulkUpdate = True
        axSftTree1.VirtualCount(shownRecords)
        SelectItem(ItemOfRecord(number))
        axSftTree1.BulkUpdate = False
        labelStatus.Text = If(filtered, String.Format("{0:N0} of {1:N0} records", shownRecords, records),
            String.Format("{0:N0} records", records))
    End Sub

    ' Scrolls back when a larger form has room for more records than there are below the first one displayed.
    Protected Overrides Sub OnResize(ByVal e As EventArgs)
        MyBase.OnResize(e)
        If shownRecords > 0 Then
            Dim top As Integer = Math.Max(0, shownRecords - axSftTree1.Items.ShownComplete)
            If axSftTree1.Items.TopIndex > top Then
                axSftTree1.Items.TopIndex = top
            End If
        End If
    End Sub

    ' Adds the records of the time that has passed, and shows the last one.
    Private Sub timer1_Tick(ByVal sender As Object, ByVal e As EventArgs) Handles timer1.Tick
        Dim count As Integer = CInt(((DateTime.Now - startTime).TotalMilliseconds \ RecordTime))
        If Not checkFollow.Checked OrElse count <= records Then
            Return
        End If
        records = count
        FilterRecords()
        UpdateCount(records)
    End Sub

    Private Sub axSftTree1_SelectionChange(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.SelectionChange
        checkFollow.Checked = False
        ShowDetails()
    End Sub

    Private Sub axSftTree1_ToolTipVScroll(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ToolTipVScrollEvent) Handles axSftTree1.ToolTipVScroll
        e.text = TimeOf(RecordOfItem(e.itemIndex))
    End Sub

    Private Sub axSftTree1_KeyDownEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_KeyDownEvent) Handles axSftTree1.KeyDownEvent
        If e.keyCode = CShort(Keys.F3) Then
            FindNext()
            e.keyCode = 0        ' handled
        End If
    End Sub

    Private Sub axSftTree1_ItemDblClick(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemDblClickEvent) Handles axSftTree1.ItemDblClick
        If e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeColumnRes) Then
            If e.colIndex >= 0 Then
                axSftTree1.get_Column(e.colIndex).MakeOptimal()
            Else
                axSftTree1.Splitter.MakeOptimal()
            End If
            axSftTree1.Items.RecalcHorizontalExtent()
        End If
    End Sub

    Private Sub axSftTree1_DarkModeChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_DarkModeChangeEvent) Handles axSftTree1.DarkModeChange
        axSftTree1.VirtualItemChanged(-1)        ' the colors of all items
    End Sub

    Private Sub axSftTree1_HighContrastChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_HighContrastChangeEvent) Handles axSftTree1.HighContrastChange
        axSftTree1.VirtualItemChanged(-1)
    End Sub

    Private Sub buttonFindNext_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonFindNext.Click
        FindNext()
    End Sub

    ' Selects the next record whose message contains the text, and continues with the first record after the last one.
    Private Sub FindNext()
        Dim find As String = textFind.Text
        If find.Length = 0 OrElse shownRecords = 0 Then
            textFind.Focus()
            Return
        End If
        checkFollow.Checked = False
        Cursor = Cursors.WaitCursor
        Dim start As Integer = Math.Max(0, axSftTree1.Items.Current), found As Integer = -1
        For i As Integer = 1 To shownRecords
            Dim index As Integer = (start + i) Mod shownRecords
            If TextOf(GetRecord(RecordOfItem(index))).IndexOf(find, StringComparison.OrdinalIgnoreCase) >= 0 Then
                found = index
                Exit For
            End If
        Next
        Cursor = Cursors.Default
        If found >= 0 Then
            SelectItem(found)
        Else
            textDetails.Text = "The text was not found in the records shown."
            axSftTree1.Announce(textDetails.Text, SftTreeAnnounceConstants.announceSftTreeWarning, True)
        End If
    End Sub

    Private Shared Function CountBits(ByVal bits As Integer) As Integer
        Dim count As Integer = 0
        While bits <> 0
            bits = bits And bits - 1
            count += 1
        End While
        Return count
    End Function

    ' Shows the levels and sources whose bits are set, all of them if none is.
    Private Sub SetFilter(ByVal levels As Integer, ByVal sources As Integer)
        Dim index As Integer = axSftTree1.Items.Current
        Dim number As Integer = If(index >= 0 AndAlso index < shownRecords, RecordOfItem(index), 0)

        levelFilter = If(levels <> 0, levels, AllLevels)
        sourceFilter = If(sources <> 0, sources, AllSources)
        filtered = levelFilter <> AllLevels OrElse sourceFilter <> AllSources
        matches.Clear()
        searched = 0
        FilterRecords()

        Dim level As String = "Level", source As String = "Source"
        If levelFilter <> AllLevels Then
            level = String.Format("Level ({0} of {1})", CountBits(levelFilter), levelNames.Length)
        End If
        If sourceFilter <> AllSources Then
            source = String.Format("Source ({0} of {1})", CountBits(sourceFilter), sourceNames.Length)
        End If
        axSftTree1.get_Header(ColLevel).Text = level
        axSftTree1.get_Header(ColSource).Text = source
        UpdateCount(number)
    End Sub

    Private Sub AddMenuItem(ByVal items As ToolStripItemCollection, ByVal text As String, ByVal command As Integer,
        ByVal check As Boolean)
        Dim item As ToolStripMenuItem = New ToolStripMenuItem(text)
        item.Checked = check
        item.Tag = command
        AddHandler item.Click, AddressOf menuItem_Click
        items.Add(item)
    End Sub

    Private Sub AddFilterItems(ByVal items As ToolStripItemCollection, ByVal names As String(), ByVal filter As Integer,
        ByVal command As Integer)
        For i As Integer = 0 To names.Length - 1
            AddMenuItem(items, names(i), command + i, (filter And (1 << i)) <> 0)
        Next
    End Sub

    Private Sub ShowMenu(ByVal menu As ContextMenuStrip, ByVal pt As Point)
        axSftTree1.CancelMode()
        menu.Show(axSftTree1, pt)
    End Sub

    ' The filter buttons in the headers of the Level and Source columns open a menu.
    Private Sub axSftTree1_ItemClick(ByVal sender As Object, ByVal e As _DSftTreeEvents_ItemClickEvent) Handles axSftTree1.ItemClick
        Dim left As Integer, top As Integer, width As Integer, height As Integer
        If e.areaType <> CShort(SftTreeAreaTypeConstants.constSftTreeColumnHeaderButton) Then
            Return
        End If
        Dim menu As ContextMenuStrip = New ContextMenuStrip()
        If e.colIndex = ColLevel Then
            AddFilterItems(menu.Items, levelNames, levelFilter, MenuLevel)
        Else
            AddFilterItems(menu.Items, sourceNames, sourceFilter, MenuSource)
        End If
        axSftTree1.get_Header(e.colIndex).GetButtonPositionPix(left, top, width, height)
        ShowMenu(menu, New Point(left, top + height))
    End Sub

    ' The context menu has the filters too, so they can be used without a mouse.
    Private Sub axSftTree1_ContextMenuEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ContextMenuEvent) Handles axSftTree1.ContextMenuEvent
        Dim pt As Point = New Point(0, 0)
        Dim left As Integer, top As Integer, width As Integer, height As Integer
        Dim span As Short
        Dim index As Integer = axSftTree1.Items.Current
        If e.x = -1 AndAlso e.y = -1 Then        ' Shift+F10
            If index >= 0 AndAlso index < shownRecords Then
                axSftTree1.get_Item(index).MakeVisible()
                If axSftTree1.get_Cell(index, ColTime).GetPositionPix(left, top, width, height, span) Then
                    pt = New Point(left, top + height)
                End If
            End If
        Else
            pt = axSftTree1.PointToClient(Cursor.Position)
            index = axSftTree1.Items.HitTestPix(pt.X, pt.Y)
            If index >= 0 AndAlso index < shownRecords Then
                checkFollow.Checked = False
                SelectItem(index)
            End If
            index = axSftTree1.Items.Current
        End If

        Dim menu As ContextMenuStrip = New ContextMenuStrip()
        If index >= 0 AndAlso index < shownRecords Then
            Dim message As LogMessage = GetRecord(RecordOfItem(index)).Message
            AddMenuItem(menu.Items, "Only """ & levelNames(message.Level) & """ &Records", MenuOnlyLevel, False)
            AddMenuItem(menu.Items, "Only Records &from """ & sourceNames(message.Source) & """", MenuOnlySource, False)
            menu.Items.Add(New ToolStripSeparator())
        End If
        Dim levels As ToolStripMenuItem = New ToolStripMenuItem("&Level"),
            sources As ToolStripMenuItem = New ToolStripMenuItem("&Source")
        AddFilterItems(levels.DropDownItems, levelNames, levelFilter, MenuLevel)
        AddFilterItems(sources.DropDownItems, sourceNames, sourceFilter, MenuSource)
        menu.Items.Add(levels)
        menu.Items.Add(sources)
        AddMenuItem(menu.Items, "Show &All Records", MenuShowAll, False)
        menu.Items(menu.Items.Count - 1).Enabled = filtered
        ShowMenu(menu, pt)
    End Sub

    Private Sub menuItem_Click(ByVal sender As Object, ByVal e As EventArgs)
        Dim command As Integer = CInt(CType(sender, ToolStripMenuItem).Tag)
        Dim index As Integer = axSftTree1.Items.Current
        If command = MenuShowAll Then
            SetFilter(AllLevels, AllSources)
        ElseIf command = MenuOnlyLevel Then
            SetFilter(1 << GetRecord(RecordOfItem(index)).Message.Level, sourceFilter)
        ElseIf command = MenuOnlySource Then
            SetFilter(levelFilter, 1 << GetRecord(RecordOfItem(index)).Message.Source)
        ElseIf command >= MenuSource Then
            SetFilter(levelFilter, sourceFilter Xor (1 << (command - MenuSource)))
        Else
            SetFilter(levelFilter Xor (1 << (command - MenuLevel)), sourceFilter)
        End If
    End Sub
End Class
