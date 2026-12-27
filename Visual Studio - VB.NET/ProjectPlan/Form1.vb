' SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

Option Explicit On

Imports Softelvdm.OLEConvert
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
    Friend WithEvents axSftTree1 As AxSftTreeLib80.AxSftTree
    Friend WithEvents labelHelp As System.Windows.Forms.Label
    Friend WithEvents labelStatus As System.Windows.Forms.Label
    Friend WithEvents buttonNew As System.Windows.Forms.Button
    Friend WithEvents buttonDelete As System.Windows.Forms.Button
    Friend WithEvents buttonExpandAll As System.Windows.Forms.Button
    Friend WithEvents buttonCollapseAll As System.Windows.Forms.Button
    Friend WithEvents buttonClose As System.Windows.Forms.Button
    Friend WithEvents textValue As System.Windows.Forms.TextBox
    Friend WithEvents comboOwner As System.Windows.Forms.ComboBox
    Friend WithEvents dateStart As System.Windows.Forms.DateTimePicker
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.axSftTree1 = New AxSftTreeLib80.AxSftTree()
        Me.labelHelp = New System.Windows.Forms.Label()
        Me.labelStatus = New System.Windows.Forms.Label()
        Me.buttonNew = New System.Windows.Forms.Button()
        Me.buttonDelete = New System.Windows.Forms.Button()
        Me.buttonExpandAll = New System.Windows.Forms.Button()
        Me.buttonCollapseAll = New System.Windows.Forms.Button()
        Me.buttonClose = New System.Windows.Forms.Button()
        Me.textValue = New System.Windows.Forms.TextBox()
        Me.comboOwner = New System.Windows.Forms.ComboBox()
        Me.dateStart = New System.Windows.Forms.DateTimePicker()
        CType(Me.axSftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'axSftTree1
        '
        Me.axSftTree1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.axSftTree1.Location = New System.Drawing.Point(12, 12)
        Me.axSftTree1.Name = "axSftTree1"
        Me.axSftTree1.OcxState = CType(resources.GetObject("axSftTree1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftTree1.Size = New System.Drawing.Size(856, 452)
        Me.axSftTree1.TabIndex = 0
        '
        'labelHelp
        '
        Me.labelHelp.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelHelp.Location = New System.Drawing.Point(12, 474)
        Me.labelHelp.Name = "labelHelp"
        Me.labelHelp.Size = New System.Drawing.Size(856, 40)
        Me.labelHelp.TabIndex = 1
        Me.labelHelp.Text = ""
        '
        'labelStatus
        '
        Me.labelStatus.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelStatus.Location = New System.Drawing.Point(12, 528)
        Me.labelStatus.Name = "labelStatus"
        Me.labelStatus.Size = New System.Drawing.Size(384, 13)
        Me.labelStatus.TabIndex = 2
        Me.labelStatus.Text = ""
        Me.labelStatus.UseMnemonic = False
        Me.labelStatus.AutoEllipsis = True
        '
        'buttonNew
        '
        Me.buttonNew.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonNew.Location = New System.Drawing.Point(404, 522)
        Me.buttonNew.Name = "buttonNew"
        Me.buttonNew.Size = New System.Drawing.Size(88, 25)
        Me.buttonNew.TabIndex = 3
        Me.buttonNew.Text = "&New Task"
        Me.buttonNew.UseVisualStyleBackColor = True
        '
        'buttonDelete
        '
        Me.buttonDelete.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonDelete.Location = New System.Drawing.Point(498, 522)
        Me.buttonDelete.Name = "buttonDelete"
        Me.buttonDelete.Size = New System.Drawing.Size(88, 25)
        Me.buttonDelete.TabIndex = 4
        Me.buttonDelete.Text = "&Delete"
        Me.buttonDelete.UseVisualStyleBackColor = True
        '
        'buttonExpandAll
        '
        Me.buttonExpandAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonExpandAll.Location = New System.Drawing.Point(592, 522)
        Me.buttonExpandAll.Name = "buttonExpandAll"
        Me.buttonExpandAll.Size = New System.Drawing.Size(88, 25)
        Me.buttonExpandAll.TabIndex = 5
        Me.buttonExpandAll.Text = "&Expand All"
        Me.buttonExpandAll.UseVisualStyleBackColor = True
        '
        'buttonCollapseAll
        '
        Me.buttonCollapseAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonCollapseAll.Location = New System.Drawing.Point(686, 522)
        Me.buttonCollapseAll.Name = "buttonCollapseAll"
        Me.buttonCollapseAll.Size = New System.Drawing.Size(88, 25)
        Me.buttonCollapseAll.TabIndex = 6
        Me.buttonCollapseAll.Text = "&Collapse All"
        Me.buttonCollapseAll.UseVisualStyleBackColor = True
        '
        'buttonClose
        '
        Me.buttonClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.buttonClose.Location = New System.Drawing.Point(780, 522)
        Me.buttonClose.Name = "buttonClose"
        Me.buttonClose.Size = New System.Drawing.Size(88, 25)
        Me.buttonClose.TabIndex = 7
        Me.buttonClose.Text = "Close"
        Me.buttonClose.UseVisualStyleBackColor = True
        '
        'textValue
        '
        Me.textValue.Location = New System.Drawing.Point(20, 440)
        Me.textValue.Name = "textValue"
        Me.textValue.Size = New System.Drawing.Size(100, 20)
        Me.textValue.TabIndex = 8
        Me.textValue.Visible = False
        '
        'comboOwner
        '
        Me.comboOwner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboOwner.FormattingEnabled = True
        Me.comboOwner.Location = New System.Drawing.Point(130, 440)
        Me.comboOwner.Name = "comboOwner"
        Me.comboOwner.Size = New System.Drawing.Size(100, 21)
        Me.comboOwner.TabIndex = 9
        Me.comboOwner.Visible = False
        '
        'dateStart
        '
        Me.dateStart.Location = New System.Drawing.Point(240, 440)
        Me.dateStart.Name = "dateStart"
        Me.dateStart.Size = New System.Drawing.Size(100, 20)
        Me.dateStart.TabIndex = 10
        Me.dateStart.Visible = False
        Me.dateStart.Format = System.Windows.Forms.DateTimePickerFormat.Short
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.buttonClose
        Me.ClientSize = New System.Drawing.Size(880, 559)
        Me.Controls.Add(Me.axSftTree1)
        Me.Controls.Add(Me.labelHelp)
        Me.Controls.Add(Me.labelStatus)
        Me.Controls.Add(Me.buttonNew)
        Me.Controls.Add(Me.buttonDelete)
        Me.Controls.Add(Me.buttonExpandAll)
        Me.Controls.Add(Me.buttonCollapseAll)
        Me.Controls.Add(Me.buttonClose)
        Me.Controls.Add(Me.textValue)
        Me.Controls.Add(Me.comboOwner)
        Me.Controls.Add(Me.dateStart)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftTree/OCX - Project Plan"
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

    Private Const ColTask As Integer = 0, ColOwner As Integer = 1, ColStart As Integer = 2, ColDays As Integer = 3,
        ColFinish As Integer = 4, ColDone As Integer = 5, ColCount As Integer = 6
    Private Const LevelProject As Integer = 0, LevelPhase As Integer = 1, LevelTask As Integer = 2

    Private Class PlanItem
        Public Level As Integer
        Public Name As String, Owner As String
        Public Start As DateTime
        Public Days As Integer        ' from the start to the finish
        Public Work As Integer        ' days of work, the sum of the tasks for a phase or project
        Public Done As Integer        ' percent
        Public Sub New(ByVal lvl As Integer, ByVal title As String, ByVal who As String, Optional ByVal offset As Integer = 0,
            Optional ByVal length As Integer = 1, Optional ByVal percent As Integer = 0)
            Level = lvl
            Name = title
            Owner = who
            Start = DateTime.Today.AddDays(offset)
            Days = length
            Work = length
            Done = percent
        End Sub
    End Class

    Private Shared ReadOnly samplePlan As PlanItem() = {
        New PlanItem(0, "Contoso Website", "Anna Berg"),
        New PlanItem(1, "Planning", "Anna Berg"),
        New PlanItem(2, "Collect requirements", "Anna Berg", -21, 8, 100),
        New PlanItem(2, "Interview customers", "Marco Silva", -17, 7, 100),
        New PlanItem(2, "Approve budget", "Joan Keller", -10, 3, 100),
        New PlanItem(1, "Design", "Priya Nair"),
        New PlanItem(2, "Page layouts", "Priya Nair", -8, 7, 80),
        New PlanItem(2, "Icons and photos", "Priya Nair", -1, 8, 20),
        New PlanItem(2, "Accessibility review", "Li Wei", 7, 5),
        New PlanItem(1, "Development", "Marco Silva"),
        New PlanItem(2, "Product catalog", "Marco Silva", -4, 14, 35),
        New PlanItem(2, "Shopping cart", "Li Wei", 10, 12),
        New PlanItem(2, "Payment service", "Li Wei", 20, 9),
        New PlanItem(1, "Launch", "Joan Keller"),
        New PlanItem(2, "Load test", "Marco Silva", 29, 4),
        New PlanItem(2, "Announcement", "Joan Keller", 31, 3),
        New PlanItem(2, "Go live", "Anna Berg", 34, 1),
        New PlanItem(0, "Office Move", "Joan Keller"),
        New PlanItem(1, "Preparation", "Joan Keller"),
        New PlanItem(2, "Compare quotes", "Joan Keller", -6, 5, 100),
        New PlanItem(2, "Sign contract", "Joan Keller", -1, 3, 50),
        New PlanItem(1, "Moving", "Anna Berg"),
        New PlanItem(2, "Pack", "Anna Berg", 15, 4),
        New PlanItem(2, "Move", "Marco Silva", 19, 2)
    }

    Private Shared ReadOnly owners As String() = {"Anna Berg", "Joan Keller", "Li Wei", "Marco Silva", "Priya Nair"}
    Private Shared ReadOnly ownerColors As Color() = {
        Color.FromArgb(40, 130, 220), Color.FromArgb(150, 90, 200), Color.FromArgb(30, 150, 140), Color.FromArgb(220, 120, 30),
        Color.FromArgb(205, 70, 120)
    }

    Private plan As List(Of PlanItem) = New List(Of PlanItem)()        ' an item's Data property is the index of its entry
    Private editColumn As Integer = ColTask        ' the column clicked last, F2 edits it
    Private editor As Control        ' the control that edits a cell
    Private changed As Boolean        ' the phases and projects need new values
    Private defaultColor As UInteger        ' the control's own text color
    Private icons As Icon() = New Icon(-1) {}        ' expandable, expanded and leaf items
    Private boldFont As stdole.IFontDisp        ' projects and phases

    Private Shared Function Ole(ByVal color As Color) As UInteger
        Return CUInt(ColorTranslator.ToOle(color))
    End Function

    Private Function DataOf(ByVal index As Integer) As PlanItem
        Return plan(axSftTree1.get_Item(index).Data)
    End Function

    Private Shared Function FinishOf(ByVal data As PlanItem) As DateTime
        Return data.Start.AddDays(data.Days - 1)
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
        comboOwner.Items.AddRange(owners)
        plan.AddRange(samplePlan)
        axSftTree1.BulkUpdate = True
        For i As Integer = 0 To plan.Count - 1
            Dim index As Integer = axSftTree1.Items.Add(plan(i).Name)
            axSftTree1.get_Item(index).Level = CShort(plan(i).Level)
            axSftTree1.get_Item(index).Data = i
        Next
        axSftTree1.BulkUpdate = False
        axSftTree1.RowHeaders.Appearance = SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeTextCnt1
        axSftTree1.RowHeaders.MakeOptimal()
        UpdatePlan()
        SelectItem(0)
        labelHelp.Text = "Press F2, or click a cell of the selected item again, to change it. Tab, Shift+Tab, Up and Down go on to another cell, " & "Enter ends editing and Escape keeps the old value. Drag a task to another position or phase, press Insert to add a task and Delete " & "to remove an item. Phases and projects show the dates and the progress of their tasks."
    End Sub

    Private Sub Form1_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        For Each icon As Icon In icons
            icon.Dispose()
        Next
    End Sub

    Private Sub InitTree()
        Dim titles As String() = {"Task", "Owner", "Start", "Days", "Finish", "Done"}
        Dim widths As Integer() = {220, 120, 100, 55, 90, 110}

        ' pixel values, such as column widths, are for 96 DPI
        axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch
        axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto
        axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto

        axSftTree1.ColumnsObj.Count = ColCount
        For col As Short = 0 To ColCount - 1
            axSftTree1.get_Column(col).WidthPix = widths(col)
            axSftTree1.get_Column(col).MinWidthPix = 40
            axSftTree1.get_Header(col).Text = titles(col)
            If col >= ColStart Then
                axSftTree1.get_Column(col).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight
                axSftTree1.get_Header(col).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight
                axSftTree1.get_Footer(col).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight
            End If
        Next
        axSftTree1.ColumnsObj.OpenEnded = False
        axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne
        axSftTree1.Footers.Appearance = axSftTree1.Headers.Appearance

        ' clicks on the expand/collapse buttons and the arrow keys expand and collapse the items
        axSftTree1.AutoRespond = True
        axSftTree1.ButtonStyle = SftTreeButtonStyleConstants.buttonsSftTreeAll
        axSftTree1.ButtonAppearance = SftTreeButtonAppearanceConstants.buttonsSftTreeAutoThemeVista
        axSftTree1.ShowTruncated = True
        axSftTree1.Items.TreeLineStyle = SftTreeTreeLineStyleConstants.treeSftTreeAutomatic0
        axSftTree1.Items.GridStyle = SftTreeGridStyleConstants.gridSftTreeHorz
        axSftTree1.Items.SelectStyle = SftTreeSelectStyleConstants.selectSftTreeAll
        axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll
        ' items are dragged once the mouse moves with the button down, a line shows where they go
        axSftTree1.DragMethod = SftTreeDragMethodConstants.dragSftTreeAuto
        axSftTree1.DragType = SftTreeDragTypeConstants.dragSftTreeBmpPixImm
        axSftTree1.Items.DropHighlightStyle = SftTreeDropHighlightStyleConstants.dropSftTreeBetween
        axSftTree1.Items.AutoExpandDragDrop = True
        defaultColor = axSftTree1.get_Column(ColFinish).ForeColor

        Dim size As Integer = ForDpi(16)
        icons = New Icon() {StockIcon.Load(StockIcon.Folder, size), StockIcon.Load(StockIcon.FolderOpen, size),
            StockIcon.Load(StockIcon.Document, size)}
        Dim pictures As SftPictureObject() = {axSftTree1.Items.ItemImageExpandable, axSftTree1.Items.ItemImageExpanded,
            axSftTree1.Items.ItemImageLeaf}
        For i As Integer = 0 To 2
            pictures(i).IconHandle = CInt(icons(i).Handle)
        Next
        boldFont = OLECvt.ToIFontDisp(New Font(axSftTree1.Font, FontStyle.Bold))
    End Sub

    ' Pictures are loaded in the size needed at the DPI of the screen.
    Private Function ForDpi(ByVal pixels As Integer) As Integer
        Return pixels * axSftTree1.DPI \ 96
    End Function

    Private Sub SelectItem(ByVal index As Integer)
        axSftTree1.Items.Current = index
        axSftTree1.get_Item(index).Selected = True
        axSftTree1.get_Item(index).MakeVisible()
    End Sub

    ' Shows an entry of the plan in its item.
    Private Sub ShowItem(ByVal index As Integer)
        Dim data As PlanItem = DataOf(index)
        Dim item As SftTreeItem = axSftTree1.get_Item(index)
        Dim parent As Boolean = item.DependentCount > 0
        Dim late As Boolean = data.Done < 100 AndAlso FinishOf(data) < DateTime.Today
        Dim dark As Boolean = axSftTree1.DarkModeActive

        item.Cell(ColTask).Text = data.Name
        Dim cell As SftTreeCell = item.Cell(ColOwner)
        cell.Text = data.Owner
        cell.Image.Width = ForDpi(10)
        cell.Image.Height = ForDpi(10)
        Dim sample As UInteger = Ole(ownerColors(Array.IndexOf(owners, data.Owner)))
        cell.Image.SetColorSample(sample, sample)
        item.Cell(ColStart).Text = data.Start.ToShortDateString()
        item.Cell(ColDays).Text = data.Days.ToString()

        ' colors set by the application are used as given in dark mode too, so there is one for each mode
        cell = item.Cell(ColFinish)
        cell.Text = FinishOf(data).ToShortDateString()
        cell.ForeColor = defaultColor
        If late AndAlso Not axSftTree1.HighContrastActive Then
            cell.ForeColor = Ole(If(dark, Color.FromArgb(255, 135, 125), Color.FromArgb(190, 35, 35)))
        End If
        cell = item.Cell(ColDone)
        cell.Text = data.Done & "%"
        cell.ProgressMax = 100
        cell.ProgressValue = data.Done
        If parent Then
            cell.ProgressColor = Ole(If(dark, Color.FromArgb(28, 92, 44), Color.FromArgb(195, 232, 203)))
        Else
            cell.ProgressColor = Ole(If(dark, Color.FromArgb(24, 78, 130), Color.FromArgb(185, 217, 249)))
        End If
        cell.ProgressColorEnd = cell.ProgressColor
        For col As Short = 0 To ColCount - 1
            item.Cell(col).Font = If(parent, boldFont, Nothing)
        Next
    End Sub

    ' Calculates phases and projects from their tasks, from the last item to the first, so dependents come before their parents.
    Private Sub UpdatePlan()
        Dim tasks As Integer = 0, work As Integer = 0, done As Integer = 0
        Dim finish As DateTime = DateTime.Today

        changed = False
        axSftTree1.BulkUpdate = True
        For index As Integer = axSftTree1.Items.Count - 1 To 0 Step -1
            Dim data As PlanItem = DataOf(index)
            Dim child As Integer = axSftTree1.get_Item(index).FirstDependent
            If child >= 0 Then
                Dim first As DateTime = DateTime.MaxValue, last As DateTime = DateTime.MinValue
                Dim sum As Integer = 0
                data.Work = 0
                While child >= 0
                    Dim task As PlanItem = DataOf(child)
                    If task.Start < first Then
                        first = task.Start
                    End If
                    If FinishOf(task) > last Then
                        last = FinishOf(task)
                    End If
                    data.Work += task.Work
                    sum += task.Work * task.Done
                    child = axSftTree1.get_Item(child).NextSibling
                End While
                data.Start = first
                data.Days = (last - first).Days + 1
                data.Done = sum \ data.Work
            Else
                tasks += 1
                data.Work = data.Days
                work += data.Work
                done += data.Work * data.Done
                If FinishOf(data) > finish Then
                    finish = FinishOf(data)
                End If
            End If
            ShowItem(index)
        Next
        axSftTree1.get_Footer(ColTask).Text = tasks & " tasks"
        axSftTree1.get_Footer(ColDays).Text = work.ToString()
        axSftTree1.get_Footer(ColFinish).Text = finish.ToShortDateString()
        axSftTree1.get_Footer(ColDone).Text = If(work > 0, done \ work & "%", "")
        axSftTree1.BulkUpdate = False
    End Sub

    ' Adds a task after the current one, or at the end of the current phase or project.
    Private Sub NewTask()
        If Not axSftTree1.EndEdit(True) Then
            Return        ' the value that is being edited isn't valid
        End If
        Dim index As Integer = axSftTree1.Items.Current
        Dim level As Integer = LevelProject
        Dim owner As String = owners(0)
        If index >= 0 Then
            Dim data As PlanItem = DataOf(index)
            level = If(data.Level = LevelProject AndAlso axSftTree1.get_Item(index).DependentCount = 0, LevelPhase, LevelTask)
            owner = data.Owner
            If data.Level <> LevelTask Then
                index += axSftTree1.get_Item(index).DependentAllCount
            End If
        End If
        plan.Add(New PlanItem(level, If(level = LevelProject, "New project", If(level = LevelPhase, "New phase", "New task")), owner))
        axSftTree1.Items.Insert(index + 1, "")
        axSftTree1.get_Item(index + 1).Level = CShort(level)
        axSftTree1.get_Item(index + 1).Data = plan.Count - 1
        UpdatePlan()
        SelectItem(index + 1)
        EditCell(index + 1, ColTask)
    End Sub

    Private Sub DeleteItem()
        axSftTree1.EndEdit(False)
        Dim index As Integer = axSftTree1.Items.Current
        If index < 0 Then
            Return
        End If
        axSftTree1.get_Item(index).DeleteDependents()
        axSftTree1.Items.Remove(index)
        UpdatePlan()
        If axSftTree1.Items.Count > 0 Then
            SelectItem(Math.Min(index, axSftTree1.Items.Count - 1))
        End If
    End Sub

    ' Shows a message for a value that can't be used. Screen readers get it too.
    Private Sub ShowMessage(ByVal text As String)
        labelStatus.Text = text
        If text.Length > 0 Then
            axSftTree1.Announce(text, SftTreeAnnounceConstants.announceSftTreeError, True)
        End If
    End Sub

    Private Shared Function NumberOf(ByVal text As String) As Integer
        Dim number As Integer
        Return If(Integer.TryParse(text.Trim(" "c, "%"c), number), number, -1)
    End Function

    Private Sub EditCell(ByVal index As Integer, ByVal col As Integer)
        If index >= 0 Then
            axSftTree1.get_Cell(index, CShort(col)).Edit(0, Nothing)
        End If
    End Sub

    ' Phases and projects get their dates and their progress from their tasks.
    Private Sub axSftTree1_EditAllowed(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_EditAllowedEvent) Handles axSftTree1.EditAllowed
        Dim parent As Boolean = axSftTree1.get_Item(e.itemIndex).DependentCount > 0
        e.allowed = e.colIndex = ColTask OrElse e.colIndex = ColOwner OrElse (Not parent AndAlso e.colIndex <> ColFinish)
    End Sub

    Private Sub axSftTree1_EditInitializing(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_EditInitializingEvent) Handles axSftTree1.EditInitializing
        If changed Then
            UpdatePlan()        ' after the cell that was edited before
        End If
        SelectItem(e.editIndex)
        editColumn = e.editCol
        Dim data As PlanItem = DataOf(e.editIndex)
        Select Case e.editCol
            Case ColOwner
                comboOwner.SelectedItem = data.Owner
                editor = comboOwner
            Case ColStart
                dateStart.Value = data.Start
                editor = dateStart
            Case Else
                textValue.Width = e.widthPix
                If e.editCol = ColTask Then
                    textValue.Text = data.Name
                Else
                    textValue.Text = If(e.editCol = ColDays, data.Days.ToString(), data.Done.ToString())
                End If
                textValue.SelectAll()
                editor = textValue
        End Select
        ' the control is centered on the cell
        e.topPix += (e.heightPix - editor.Height) \ 2
        e.heightPix = editor.Height
        e.window = CInt(editor.Handle)

        ' the keys that EditNavigating handles, Escape always ends editing
        Dim key As SftTreeCellEditInterceptStyleConstants = SftTreeCellEditInterceptStyleConstants.cellEditInterceptSftTreeChar
        axSftTree1.CellEditIntercept(CInt(Keys.Enter), key)
        axSftTree1.CellEditIntercept(CInt(Keys.Tab), key Or SftTreeCellEditInterceptStyleConstants.cellEditInterceptSftTreeShiftChar)
        If editor Is textValue Then
            axSftTree1.CellEditIntercept(CInt(Keys.Up), key)
            axSftTree1.CellEditIntercept(CInt(Keys.Down), key)
        End If
    End Sub

    Private Sub axSftTree1_EditNavigating(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_EditNavigatingEvent) Handles axSftTree1.EditNavigating
        If e.key = CInt(Keys.Enter) Then
            axSftTree1.EndEdit(True)
        Else
            axSftTree1.EditNavigate(e.key, e.shift)
        End If
    End Sub

    Private Sub axSftTree1_EditValidate(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_EditValidateEvent) Handles axSftTree1.EditValidate
        Dim message As String = ""
        Dim number As Integer = NumberOf(textValue.Text)
        If e.editCol = ColTask AndAlso textValue.Text.Trim().Length = 0 Then
            message = "Enter a name for the task."
        ElseIf e.editCol = ColDays AndAlso (number < 1 OrElse number > 999) Then
            message = "Enter a number of days from 1 to 999."
        ElseIf e.editCol = ColDone AndAlso (number < 0 OrElse number > 100) Then
            message = "Enter a percentage from 0 to 100."
        End If
        ShowMessage(message)
        e.inputValid = message.Length = 0
    End Sub

    Private Sub axSftTree1_EditEnding(ByVal sender As Object, ByVal e As _DSftTreeEvents_EditEndingEvent) Handles axSftTree1.EditEnding
        If e.saveInput Then
            Dim data As PlanItem = DataOf(e.editIndex)
            Select Case e.editCol
                Case ColTask
                    data.Name = textValue.Text.Trim()
                Case ColOwner
                    data.Owner = comboOwner.Text
                Case ColStart
                    data.Start = dateStart.Value.Date
                Case ColDays
                    data.Days = NumberOf(textValue.Text)
                Case ColDone
                    data.Done = NumberOf(textValue.Text)
            End Select
            ShowItem(e.editIndex)
            changed = True
        Else
            ShowMessage("")
        End If
        editor.Visible = False
    End Sub

    ' This event does not occur when editing goes on with another cell.
    Private Sub axSftTree1_EditEnded(ByVal sender As Object, ByVal e As _DSftTreeEvents_EditEndedEvent) Handles axSftTree1.EditEnded
        If changed Then
            UpdatePlan()
        End If
    End Sub

    Private Sub axSftTree1_ItemClick(ByVal sender As Object, ByVal e As _DSftTreeEvents_ItemClickEvent) Handles axSftTree1.ItemClick
        If e.itemIndex >= 0 AndAlso e.colIndex >= 0 Then
            editColumn = e.colIndex
        End If
    End Sub

    Private Sub axSftTree1_ItemClickAgain(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemClickAgainEvent) Handles axSftTree1.ItemClickAgain
        EditCell(e.itemIndex, e.colIndex)
    End Sub

    Private Sub axSftTree1_ItemDblClick(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemDblClickEvent) Handles axSftTree1.ItemDblClick
        If e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeColumnRes) Then
            axSftTree1.get_Column(e.colIndex).MakeOptimal()
        End If
    End Sub

    Private Sub axSftTree1_KeyDownEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_KeyDownEvent) Handles axSftTree1.KeyDownEvent
        If e.keyCode = CShort(Keys.F2) Then
            EditCell(axSftTree1.Items.Current, editColumn)
        ElseIf e.keyCode = CShort(Keys.Insert) Then
            NewTask()
        ElseIf e.keyCode = CShort(Keys.Delete) Then
            DeleteItem()
        Else
            Return
        End If
        e.keyCode = 0        ' handled
    End Sub

    ' A task is dropped in front of the item at this index. It stays a task, so it needs a phase or another task above it.
    Private Function CanDrop(ByVal index As Integer) As Boolean
        If index <= 0 OrElse DataOf(axSftTree1.Items.Current).Level <> LevelTask Then
            Return False
        End If
        Return DataOf(index - 1).Level <> LevelProject
    End Function

    Private Sub axSftTree1_AutoDragging(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_AutoDraggingEvent) Handles axSftTree1.AutoDragging
        e.allowed = CanDrop(e.itemIndex)
    End Sub

    Private Sub axSftTree1_AutoEndDragging(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_AutoEndDraggingEvent) Handles axSftTree1.AutoEndDragging
        Dim index As Integer = axSftTree1.Items.Current
        If Not e.allowed OrElse e.itemIndex = index OrElse e.itemIndex = index + 1 Then
            Return
        End If
        axSftTree1.Items.Move(index, 1, e.itemIndex)
        UpdatePlan()
        SelectItem(If(e.itemIndex > index, e.itemIndex - 1, e.itemIndex))
    End Sub

    ' Windows switched between light and dark mode
    Private Sub axSftTree1_DarkModeChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_DarkModeChangeEvent) Handles axSftTree1.DarkModeChange
        UpdatePlan()
    End Sub

    Private Sub axSftTree1_HighContrastChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_HighContrastChangeEvent) Handles axSftTree1.HighContrastChange
        UpdatePlan()
    End Sub

    Private Sub buttonNew_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonNew.Click
        axSftTree1.Focus()
        NewTask()
    End Sub

    Private Sub buttonDelete_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonDelete.Click
        DeleteItem()
        axSftTree1.Focus()
    End Sub

    Private Sub buttonExpandAll_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonExpandAll.Click
        axSftTree1.Items.Expand(False, True)
    End Sub

    Private Sub buttonCollapseAll_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonCollapseAll.Click
        axSftTree1.Items.Collapse(False)
    End Sub

    Private Sub buttonClose_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonClose.Click
        Close()
    End Sub
End Class
