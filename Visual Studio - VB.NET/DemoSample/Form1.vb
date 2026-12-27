' SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

Option Explicit On

Imports Softelvdm.OLEConvert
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
    Friend WithEvents labelSelection As System.Windows.Forms.Label
    Friend WithEvents labelHelp As System.Windows.Forms.Label
    Friend WithEvents labelDarkMode As System.Windows.Forms.Label
    Friend WithEvents comboDarkMode As System.Windows.Forms.ComboBox
    Friend WithEvents labelHighContrast As System.Windows.Forms.Label
    Friend WithEvents comboHighContrast As System.Windows.Forms.ComboBox
    Friend WithEvents labelTreeLines As System.Windows.Forms.Label
    Friend WithEvents comboTreeLines As System.Windows.Forms.ComboBox
    Friend WithEvents labelButtons As System.Windows.Forms.Label
    Friend WithEvents comboButtons As System.Windows.Forms.ComboBox
    Friend WithEvents labelGrid As System.Windows.Forms.Label
    Friend WithEvents comboGrid As System.Windows.Forms.ComboBox
    Friend WithEvents labelSelectStyle As System.Windows.Forms.Label
    Friend WithEvents comboSelectStyle As System.Windows.Forms.ComboBox
    Friend WithEvents labelNoFocus As System.Windows.Forms.Label
    Friend WithEvents comboNoFocus As System.Windows.Forms.ComboBox
    Friend WithEvents labelHighlight As System.Windows.Forms.Label
    Friend WithEvents comboHighlight As System.Windows.Forms.ComboBox
    Friend WithEvents labelRowHeaders As System.Windows.Forms.Label
    Friend WithEvents comboRowHeaders As System.Windows.Forms.ComboBox
    Friend WithEvents checkHeaders As System.Windows.Forms.CheckBox
    Friend WithEvents checkFooters As System.Windows.Forms.CheckBox
    Friend WithEvents checkPictures As System.Windows.Forms.CheckBox
    Friend WithEvents checkCheckBoxes As System.Windows.Forms.CheckBox
    Friend WithEvents checkStatusColors As System.Windows.Forms.CheckBox
    Friend WithEvents checkProgress As System.Windows.Forms.CheckBox
    Friend WithEvents checkAlternate As System.Windows.Forms.CheckBox
    Friend WithEvents checkBoldParents As System.Windows.Forms.CheckBox
    Friend WithEvents checkReorder As System.Windows.Forms.CheckBox
    Friend WithEvents checkSort As System.Windows.Forms.CheckBox
    Friend WithEvents checkToolTips As System.Windows.Forms.CheckBox
    Friend WithEvents checkThemes As System.Windows.Forms.CheckBox
    Friend WithEvents buttonExpandAll As System.Windows.Forms.Button
    Friend WithEvents buttonCollapseAll As System.Windows.Forms.Button
    Friend WithEvents buttonFitColumns As System.Windows.Forms.Button
    Friend WithEvents buttonClose As System.Windows.Forms.Button
    Friend WithEvents groupOptions As System.Windows.Forms.GroupBox
    <System.Diagnostics.DebuggerStepThrough()> Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.axSftTree1 = New AxSftTreeLib80.AxSftTree()
        Me.labelSelection = New System.Windows.Forms.Label()
        Me.labelHelp = New System.Windows.Forms.Label()
        Me.labelDarkMode = New System.Windows.Forms.Label()
        Me.comboDarkMode = New System.Windows.Forms.ComboBox()
        Me.labelHighContrast = New System.Windows.Forms.Label()
        Me.comboHighContrast = New System.Windows.Forms.ComboBox()
        Me.labelTreeLines = New System.Windows.Forms.Label()
        Me.comboTreeLines = New System.Windows.Forms.ComboBox()
        Me.labelButtons = New System.Windows.Forms.Label()
        Me.comboButtons = New System.Windows.Forms.ComboBox()
        Me.labelGrid = New System.Windows.Forms.Label()
        Me.comboGrid = New System.Windows.Forms.ComboBox()
        Me.labelSelectStyle = New System.Windows.Forms.Label()
        Me.comboSelectStyle = New System.Windows.Forms.ComboBox()
        Me.labelNoFocus = New System.Windows.Forms.Label()
        Me.comboNoFocus = New System.Windows.Forms.ComboBox()
        Me.labelHighlight = New System.Windows.Forms.Label()
        Me.comboHighlight = New System.Windows.Forms.ComboBox()
        Me.labelRowHeaders = New System.Windows.Forms.Label()
        Me.comboRowHeaders = New System.Windows.Forms.ComboBox()
        Me.checkHeaders = New System.Windows.Forms.CheckBox()
        Me.checkFooters = New System.Windows.Forms.CheckBox()
        Me.checkPictures = New System.Windows.Forms.CheckBox()
        Me.checkCheckBoxes = New System.Windows.Forms.CheckBox()
        Me.checkStatusColors = New System.Windows.Forms.CheckBox()
        Me.checkProgress = New System.Windows.Forms.CheckBox()
        Me.checkAlternate = New System.Windows.Forms.CheckBox()
        Me.checkBoldParents = New System.Windows.Forms.CheckBox()
        Me.checkReorder = New System.Windows.Forms.CheckBox()
        Me.checkSort = New System.Windows.Forms.CheckBox()
        Me.checkToolTips = New System.Windows.Forms.CheckBox()
        Me.checkThemes = New System.Windows.Forms.CheckBox()
        Me.buttonExpandAll = New System.Windows.Forms.Button()
        Me.buttonCollapseAll = New System.Windows.Forms.Button()
        Me.buttonFitColumns = New System.Windows.Forms.Button()
        Me.buttonClose = New System.Windows.Forms.Button()
        Me.groupOptions = New System.Windows.Forms.GroupBox()
        CType(Me.axSftTree1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'axSftTree1
        '
        Me.axSftTree1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.axSftTree1.Location = New System.Drawing.Point(12, 12)
        Me.axSftTree1.Name = "axSftTree1"
        Me.axSftTree1.OcxState = CType(resources.GetObject("axSftTree1.OcxState"), System.Windows.Forms.AxHost.State)
        Me.axSftTree1.Size = New System.Drawing.Size(560, 456)
        Me.axSftTree1.TabIndex = 0
        '
        'labelSelection
        '
        Me.labelSelection.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelSelection.Location = New System.Drawing.Point(12, 476)
        Me.labelSelection.Name = "labelSelection"
        Me.labelSelection.Size = New System.Drawing.Size(560, 13)
        Me.labelSelection.TabIndex = 1
        Me.labelSelection.Text = ""
        Me.labelSelection.UseMnemonic = False
        Me.labelSelection.AutoEllipsis = True
        '
        'labelHelp
        '
        Me.labelHelp.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelHelp.Location = New System.Drawing.Point(12, 498)
        Me.labelHelp.Name = "labelHelp"
        Me.labelHelp.Size = New System.Drawing.Size(560, 44)
        Me.labelHelp.TabIndex = 2
        Me.labelHelp.Text = ""
        '
        'labelDarkMode
        '
        Me.labelDarkMode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelDarkMode.Location = New System.Drawing.Point(600, 29)
        Me.labelDarkMode.Name = "labelDarkMode"
        Me.labelDarkMode.Size = New System.Drawing.Size(104, 13)
        Me.labelDarkMode.TabIndex = 3
        Me.labelDarkMode.Text = "Dar&k mode:"
        '
        'comboDarkMode
        '
        Me.comboDarkMode.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboDarkMode.FormattingEnabled = True
        Me.comboDarkMode.Location = New System.Drawing.Point(708, 26)
        Me.comboDarkMode.Name = "comboDarkMode"
        Me.comboDarkMode.Size = New System.Drawing.Size(184, 21)
        Me.comboDarkMode.TabIndex = 4
        '
        'labelHighContrast
        '
        Me.labelHighContrast.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelHighContrast.Location = New System.Drawing.Point(600, 55)
        Me.labelHighContrast.Name = "labelHighContrast"
        Me.labelHighContrast.Size = New System.Drawing.Size(104, 13)
        Me.labelHighContrast.TabIndex = 5
        Me.labelHighContrast.Text = "Hi&gh contrast:"
        '
        'comboHighContrast
        '
        Me.comboHighContrast.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboHighContrast.FormattingEnabled = True
        Me.comboHighContrast.Location = New System.Drawing.Point(708, 52)
        Me.comboHighContrast.Name = "comboHighContrast"
        Me.comboHighContrast.Size = New System.Drawing.Size(184, 21)
        Me.comboHighContrast.TabIndex = 6
        '
        'labelTreeLines
        '
        Me.labelTreeLines.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelTreeLines.Location = New System.Drawing.Point(600, 81)
        Me.labelTreeLines.Name = "labelTreeLines"
        Me.labelTreeLines.Size = New System.Drawing.Size(104, 13)
        Me.labelTreeLines.TabIndex = 7
        Me.labelTreeLines.Text = "&Tree lines:"
        '
        'comboTreeLines
        '
        Me.comboTreeLines.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comboTreeLines.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboTreeLines.FormattingEnabled = True
        Me.comboTreeLines.Location = New System.Drawing.Point(708, 78)
        Me.comboTreeLines.Name = "comboTreeLines"
        Me.comboTreeLines.Size = New System.Drawing.Size(184, 21)
        Me.comboTreeLines.TabIndex = 8
        '
        'labelButtons
        '
        Me.labelButtons.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelButtons.Location = New System.Drawing.Point(600, 107)
        Me.labelButtons.Name = "labelButtons"
        Me.labelButtons.Size = New System.Drawing.Size(104, 13)
        Me.labelButtons.TabIndex = 9
        Me.labelButtons.Text = "&Buttons:"
        '
        'comboButtons
        '
        Me.comboButtons.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comboButtons.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboButtons.FormattingEnabled = True
        Me.comboButtons.Location = New System.Drawing.Point(708, 104)
        Me.comboButtons.Name = "comboButtons"
        Me.comboButtons.Size = New System.Drawing.Size(184, 21)
        Me.comboButtons.TabIndex = 10
        '
        'labelGrid
        '
        Me.labelGrid.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelGrid.Location = New System.Drawing.Point(600, 133)
        Me.labelGrid.Name = "labelGrid"
        Me.labelGrid.Size = New System.Drawing.Size(104, 13)
        Me.labelGrid.TabIndex = 11
        Me.labelGrid.Text = "Grid &lines:"
        '
        'comboGrid
        '
        Me.comboGrid.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comboGrid.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboGrid.FormattingEnabled = True
        Me.comboGrid.Location = New System.Drawing.Point(708, 130)
        Me.comboGrid.Name = "comboGrid"
        Me.comboGrid.Size = New System.Drawing.Size(184, 21)
        Me.comboGrid.TabIndex = 12
        '
        'labelSelectStyle
        '
        Me.labelSelectStyle.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelSelectStyle.Location = New System.Drawing.Point(600, 159)
        Me.labelSelectStyle.Name = "labelSelectStyle"
        Me.labelSelectStyle.Size = New System.Drawing.Size(104, 13)
        Me.labelSelectStyle.TabIndex = 13
        Me.labelSelectStyle.Text = "&Selection:"
        '
        'comboSelectStyle
        '
        Me.comboSelectStyle.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comboSelectStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboSelectStyle.FormattingEnabled = True
        Me.comboSelectStyle.Location = New System.Drawing.Point(708, 156)
        Me.comboSelectStyle.Name = "comboSelectStyle"
        Me.comboSelectStyle.Size = New System.Drawing.Size(184, 21)
        Me.comboSelectStyle.TabIndex = 14
        '
        'labelNoFocus
        '
        Me.labelNoFocus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelNoFocus.Location = New System.Drawing.Point(600, 185)
        Me.labelNoFocus.Name = "labelNoFocus"
        Me.labelNoFocus.Size = New System.Drawing.Size(104, 13)
        Me.labelNoFocus.TabIndex = 15
        Me.labelNoFocus.Text = "Wit&hout focus:"
        '
        'comboNoFocus
        '
        Me.comboNoFocus.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comboNoFocus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboNoFocus.FormattingEnabled = True
        Me.comboNoFocus.Location = New System.Drawing.Point(708, 182)
        Me.comboNoFocus.Name = "comboNoFocus"
        Me.comboNoFocus.Size = New System.Drawing.Size(184, 21)
        Me.comboNoFocus.TabIndex = 16
        '
        'labelHighlight
        '
        Me.labelHighlight.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelHighlight.Location = New System.Drawing.Point(600, 211)
        Me.labelHighlight.Name = "labelHighlight"
        Me.labelHighlight.Size = New System.Drawing.Size(104, 13)
        Me.labelHighlight.TabIndex = 17
        Me.labelHighlight.Text = "&Mouse highlight:"
        '
        'comboHighlight
        '
        Me.comboHighlight.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comboHighlight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboHighlight.FormattingEnabled = True
        Me.comboHighlight.Location = New System.Drawing.Point(708, 208)
        Me.comboHighlight.Name = "comboHighlight"
        Me.comboHighlight.Size = New System.Drawing.Size(184, 21)
        Me.comboHighlight.TabIndex = 18
        '
        'labelRowHeaders
        '
        Me.labelRowHeaders.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.labelRowHeaders.Location = New System.Drawing.Point(600, 237)
        Me.labelRowHeaders.Name = "labelRowHeaders"
        Me.labelRowHeaders.Size = New System.Drawing.Size(104, 13)
        Me.labelRowHeaders.TabIndex = 19
        Me.labelRowHeaders.Text = "&Row headers:"
        '
        'comboRowHeaders
        '
        Me.comboRowHeaders.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.comboRowHeaders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.comboRowHeaders.FormattingEnabled = True
        Me.comboRowHeaders.Location = New System.Drawing.Point(708, 234)
        Me.comboRowHeaders.Name = "comboRowHeaders"
        Me.comboRowHeaders.Size = New System.Drawing.Size(184, 21)
        Me.comboRowHeaders.TabIndex = 20
        '
        'checkHeaders
        '
        Me.checkHeaders.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkHeaders.Location = New System.Drawing.Point(600, 264)
        Me.checkHeaders.Name = "checkHeaders"
        Me.checkHeaders.Size = New System.Drawing.Size(148, 17)
        Me.checkHeaders.TabIndex = 21
        Me.checkHeaders.Text = "Column headers"
        Me.checkHeaders.UseVisualStyleBackColor = True
        '
        'checkFooters
        '
        Me.checkFooters.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkFooters.Location = New System.Drawing.Point(600, 287)
        Me.checkFooters.Name = "checkFooters"
        Me.checkFooters.Size = New System.Drawing.Size(148, 17)
        Me.checkFooters.TabIndex = 22
        Me.checkFooters.Text = "Column footers"
        Me.checkFooters.UseVisualStyleBackColor = True
        '
        'checkPictures
        '
        Me.checkPictures.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkPictures.Location = New System.Drawing.Point(600, 310)
        Me.checkPictures.Name = "checkPictures"
        Me.checkPictures.Size = New System.Drawing.Size(148, 17)
        Me.checkPictures.TabIndex = 23
        Me.checkPictures.Text = "&Pictures"
        Me.checkPictures.UseVisualStyleBackColor = True
        '
        'checkCheckBoxes
        '
        Me.checkCheckBoxes.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkCheckBoxes.Location = New System.Drawing.Point(600, 333)
        Me.checkCheckBoxes.Name = "checkCheckBoxes"
        Me.checkCheckBoxes.Size = New System.Drawing.Size(148, 17)
        Me.checkCheckBoxes.TabIndex = 24
        Me.checkCheckBoxes.Text = "Check bo&xes"
        Me.checkCheckBoxes.UseVisualStyleBackColor = True
        '
        'checkStatusColors
        '
        Me.checkStatusColors.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkStatusColors.Location = New System.Drawing.Point(600, 356)
        Me.checkStatusColors.Name = "checkStatusColors"
        Me.checkStatusColors.Size = New System.Drawing.Size(148, 17)
        Me.checkStatusColors.TabIndex = 25
        Me.checkStatusColors.Text = "Status colors"
        Me.checkStatusColors.UseVisualStyleBackColor = True
        '
        'checkProgress
        '
        Me.checkProgress.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkProgress.Location = New System.Drawing.Point(600, 379)
        Me.checkProgress.Name = "checkProgress"
        Me.checkProgress.Size = New System.Drawing.Size(148, 17)
        Me.checkProgress.TabIndex = 26
        Me.checkProgress.Text = "Progress bars"
        Me.checkProgress.UseVisualStyleBackColor = True
        '
        'checkAlternate
        '
        Me.checkAlternate.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkAlternate.Location = New System.Drawing.Point(752, 264)
        Me.checkAlternate.Name = "checkAlternate"
        Me.checkAlternate.Size = New System.Drawing.Size(142, 17)
        Me.checkAlternate.TabIndex = 27
        Me.checkAlternate.Text = "&Alternate row color"
        Me.checkAlternate.UseVisualStyleBackColor = True
        '
        'checkBoldParents
        '
        Me.checkBoldParents.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkBoldParents.Location = New System.Drawing.Point(752, 287)
        Me.checkBoldParents.Name = "checkBoldParents"
        Me.checkBoldParents.Size = New System.Drawing.Size(142, 17)
        Me.checkBoldParents.TabIndex = 28
        Me.checkBoldParents.Text = "Bold parent items"
        Me.checkBoldParents.UseVisualStyleBackColor = True
        '
        'checkReorder
        '
        Me.checkReorder.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkReorder.Location = New System.Drawing.Point(752, 310)
        Me.checkReorder.Name = "checkReorder"
        Me.checkReorder.Size = New System.Drawing.Size(142, 17)
        Me.checkReorder.TabIndex = 29
        Me.checkReorder.Text = "Reorder columns"
        Me.checkReorder.UseVisualStyleBackColor = True
        '
        'checkSort
        '
        Me.checkSort.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkSort.Location = New System.Drawing.Point(752, 333)
        Me.checkSort.Name = "checkSort"
        Me.checkSort.Size = New System.Drawing.Size(142, 17)
        Me.checkSort.TabIndex = 30
        Me.checkSort.Text = "Sort by column"
        Me.checkSort.UseVisualStyleBackColor = True
        '
        'checkToolTips
        '
        Me.checkToolTips.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkToolTips.Location = New System.Drawing.Point(752, 356)
        Me.checkToolTips.Name = "checkToolTips"
        Me.checkToolTips.Size = New System.Drawing.Size(142, 17)
        Me.checkToolTips.TabIndex = 31
        Me.checkToolTips.Text = "Tooltips"
        Me.checkToolTips.UseVisualStyleBackColor = True
        '
        'checkThemes
        '
        Me.checkThemes.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.checkThemes.Location = New System.Drawing.Point(752, 379)
        Me.checkThemes.Name = "checkThemes"
        Me.checkThemes.Size = New System.Drawing.Size(142, 17)
        Me.checkThemes.TabIndex = 32
        Me.checkThemes.Text = "&Use themes"
        Me.checkThemes.UseVisualStyleBackColor = True
        '
        'buttonExpandAll
        '
        Me.buttonExpandAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonExpandAll.Location = New System.Drawing.Point(600, 410)
        Me.buttonExpandAll.Name = "buttonExpandAll"
        Me.buttonExpandAll.Size = New System.Drawing.Size(92, 25)
        Me.buttonExpandAll.TabIndex = 33
        Me.buttonExpandAll.Text = "&Expand All"
        Me.buttonExpandAll.UseVisualStyleBackColor = True
        '
        'buttonCollapseAll
        '
        Me.buttonCollapseAll.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonCollapseAll.Location = New System.Drawing.Point(700, 410)
        Me.buttonCollapseAll.Name = "buttonCollapseAll"
        Me.buttonCollapseAll.Size = New System.Drawing.Size(92, 25)
        Me.buttonCollapseAll.TabIndex = 34
        Me.buttonCollapseAll.Text = "&Collapse All"
        Me.buttonCollapseAll.UseVisualStyleBackColor = True
        '
        'buttonFitColumns
        '
        Me.buttonFitColumns.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonFitColumns.Location = New System.Drawing.Point(800, 410)
        Me.buttonFitColumns.Name = "buttonFitColumns"
        Me.buttonFitColumns.Size = New System.Drawing.Size(92, 25)
        Me.buttonFitColumns.TabIndex = 35
        Me.buttonFitColumns.Text = "&Fit Columns"
        Me.buttonFitColumns.UseVisualStyleBackColor = True
        '
        'buttonClose
        '
        Me.buttonClose.Anchor = CType((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.buttonClose.Location = New System.Drawing.Point(810, 517)
        Me.buttonClose.Name = "buttonClose"
        Me.buttonClose.Size = New System.Drawing.Size(82, 25)
        Me.buttonClose.TabIndex = 36
        Me.buttonClose.Text = "Close"
        Me.buttonClose.UseVisualStyleBackColor = True
        '
        'groupOptions
        '
        Me.groupOptions.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.groupOptions.Location = New System.Drawing.Point(588, 6)
        Me.groupOptions.Name = "groupOptions"
        Me.groupOptions.Size = New System.Drawing.Size(316, 440)
        Me.groupOptions.TabIndex = 37
        Me.groupOptions.TabStop = False
        Me.groupOptions.Text = "Options"
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6!, 13!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.buttonClose
        Me.ClientSize = New System.Drawing.Size(916, 554)
        Me.Controls.Add(Me.axSftTree1)
        Me.Controls.Add(Me.labelSelection)
        Me.Controls.Add(Me.labelHelp)
        Me.Controls.Add(Me.labelDarkMode)
        Me.Controls.Add(Me.comboDarkMode)
        Me.Controls.Add(Me.labelHighContrast)
        Me.Controls.Add(Me.comboHighContrast)
        Me.Controls.Add(Me.labelTreeLines)
        Me.Controls.Add(Me.comboTreeLines)
        Me.Controls.Add(Me.labelButtons)
        Me.Controls.Add(Me.comboButtons)
        Me.Controls.Add(Me.labelGrid)
        Me.Controls.Add(Me.comboGrid)
        Me.Controls.Add(Me.labelSelectStyle)
        Me.Controls.Add(Me.comboSelectStyle)
        Me.Controls.Add(Me.labelNoFocus)
        Me.Controls.Add(Me.comboNoFocus)
        Me.Controls.Add(Me.labelHighlight)
        Me.Controls.Add(Me.comboHighlight)
        Me.Controls.Add(Me.labelRowHeaders)
        Me.Controls.Add(Me.comboRowHeaders)
        Me.Controls.Add(Me.checkHeaders)
        Me.Controls.Add(Me.checkFooters)
        Me.Controls.Add(Me.checkPictures)
        Me.Controls.Add(Me.checkCheckBoxes)
        Me.Controls.Add(Me.checkStatusColors)
        Me.Controls.Add(Me.checkProgress)
        Me.Controls.Add(Me.checkAlternate)
        Me.Controls.Add(Me.checkBoldParents)
        Me.Controls.Add(Me.checkReorder)
        Me.Controls.Add(Me.checkSort)
        Me.Controls.Add(Me.checkToolTips)
        Me.Controls.Add(Me.checkThemes)
        Me.Controls.Add(Me.buttonExpandAll)
        Me.Controls.Add(Me.buttonCollapseAll)
        Me.Controls.Add(Me.buttonFitColumns)
        Me.Controls.Add(Me.buttonClose)
        Me.Controls.Add(Me.groupOptions)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "SftTree/OCX - Demo Sample"
        CType(Me.axSftTree1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

#End Region

    <STAThread()> Shared Sub Main()
        Application.EnableVisualStyles()
        Application.Run(New Form1())
    End Sub

    '--locate-marker--

    Private Const ColTask As Integer = 0, ColOwner As Integer = 1, ColDue As Integer = 2, ColStatus As Integer = 3,
        ColProgress As Integer = 4, ColCount As Integer = 5

    Private Class Task
        Public Level As Integer
        Public Name As String, Owner As String
        Public Due As Integer        ' days from today; parent items show the latest date of their tasks
        Public Progress As Integer        ' percent; parent items show the average of their tasks
        Public Sub New(ByVal lvl As Integer, ByVal title As String, ByVal who As String, Optional ByVal days As Integer = 0,
            Optional ByVal percent As Integer = 0)
            Level = lvl
            Name = title
            Owner = who
            Due = days
            Progress = percent
        End Sub
    End Class

    Private Shared ReadOnly plan As Task() = {
        New Task(0, "Contoso Website", "Anna Berg"),
        New Task(1, "Planning", "Anna Berg"),
        New Task(2, "Collect requirements", "Anna Berg", -41, 100),
        New Task(2, "Interview customers", "Marco Silva", -34, 100),
        New Task(2, "Approve budget", "Joan Keller", -30, 100),
        New Task(1, "Design", "Priya Nair"),
        New Task(2, "Page layouts", "Priya Nair", -12, 100),
        New Task(2, "Icons and photos", "Priya Nair", -3, 70),
        New Task(2, "Accessibility review", "Tom Becker", 6, 25),
        New Task(1, "Development", "Marco Silva"),
        New Task(2, "Product catalog", "Marco Silva", 9, 60),
        New Task(2, "Shopping cart", "Li Wei", 16, 35),
        New Task(2, "Payment service", "Li Wei", 23, 0),
        New Task(0, "Fabrikam Annual Report", "Joan Keller"),
        New Task(1, "Financial statements", "Joan Keller"),
        New Task(2, "Income statement", "Joan Keller", -5, 100),
        New Task(2, "Balance sheet", "Joan Keller", -2, 85),
        New Task(2, "Notes and disclosures", "Omar Haddad", 4, 40),
        New Task(1, "Letter to shareholders", "Omar Haddad", 8, 10),
        New Task(1, "Print and distribute", "Tom Becker", 28, 0),
        New Task(0, "Northwind Warehouse Move", "Tom Becker"),
        New Task(1, "Inventory", "Li Wei"),
        New Task(2, "Count stock", "Li Wei", -8, 100),
        New Task(2, "Label shelves", "Omar Haddad", 2, 50),
        New Task(1, "Moving company", "Tom Becker"),
        New Task(2, "Compare quotes", "Tom Becker", -15, 100),
        New Task(2, "Sign contract", "Tom Becker", -1, 0),
        New Task(1, "Moving day", "Tom Becker", 35, 0)
    }

    Private Shared ReadOnly statusNames As String() = {"Not started", "In progress", "Late", "Done"}
    Private Shared ReadOnly statusColors As Color() = {
        Color.FromArgb(138, 138, 138), Color.FromArgb(40, 130, 220), Color.FromArgb(215, 65, 65), Color.FromArgb(50, 150, 70)
    }
    ' the progress bars are dimmed, so the text on them stays readable
    Private Shared ReadOnly barColors As Color() = {
        Color.FromArgb(225, 225, 225), Color.FromArgb(185, 217, 249), Color.FromArgb(250, 205, 205), Color.FromArgb(195, 232, 203)
    }
    Private Shared ReadOnly barColorsDark As Color() = {
        Color.FromArgb(70, 70, 70), Color.FromArgb(24, 78, 130), Color.FromArgb(125, 40, 40), Color.FromArgb(28, 92, 44)
    }

    Private Shared ReadOnly treeLineStyles As SftTreeTreeLineStyleConstants() = {
        SftTreeTreeLineStyleConstants.treeSftTreeAutomatic0, SftTreeTreeLineStyleConstants.treeSftTreeNone,
        SftTreeTreeLineStyleConstants.treeSftTreeShown, SftTreeTreeLineStyleConstants.treeSftTreeDotted,
        SftTreeTreeLineStyleConstants.treeSftTreeDotted0
    }
    Private Shared ReadOnly buttonLooks As SftTreeButtonAppearanceConstants() = {
        SftTreeButtonAppearanceConstants.buttonsSftTreeAutoThemeVista, SftTreeButtonAppearanceConstants.buttonsSftTreeAutoTheme,
        SftTreeButtonAppearanceConstants.buttonsSftTreeSimple, SftTreeButtonAppearanceConstants.buttonsSftTreeClassicSmall,
        SftTreeButtonAppearanceConstants.buttonsSftTreeClassicLarge
    }
    Private Shared ReadOnly gridStyles As SftTreeGridStyleConstants() = {
        SftTreeGridStyleConstants.gridSftTreeNone, SftTreeGridStyleConstants.gridSftTreeHorz,
        SftTreeGridStyleConstants.gridSftTreeVert,
        SftTreeGridStyleConstants.gridSftTreeBoth, SftTreeGridStyleConstants.gridSftTreeHorzDot,
        SftTreeGridStyleConstants.gridSftTreeBothDot
    }
    Private Shared ReadOnly selectStyles As SftTreeSelectStyleConstants() = {
        SftTreeSelectStyleConstants.selectSftTreeAll, SftTreeSelectStyleConstants.selectSftTreeCell1,
        SftTreeSelectStyleConstants.selectSftTreeText, SftTreeSelectStyleConstants.selectSftTreeCell1Full
    }
    Private Shared ReadOnly rowHeaderLooks As SftTreeRowHeaderAppearanceConstants() = {
        SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeNone, SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeTextCnt1,
        SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeButtonCnt1
    }

    Private initialized As Boolean
    Private defaultOddColor As UInteger        ' the control's own color for odd rows
    Private icons As Icon() = New Icon(-1) {}        ' expandable, expanded and leaf items
    Private boldFont As stdole.IFontDisp        ' parent items

    Private Shared Function Ole(ByVal color As Color) As UInteger
        Return CUInt(ColorTranslator.ToOle(color))
    End Function

    Private Function TaskOf(ByVal index As Integer) As Task
        Return plan(axSftTree1.get_Item(index).Data)
    End Function

    Private Shared Function StatusOf(ByVal task As Task) As Integer
        If task.Progress >= 100 Then
            Return 3
        End If
        If task.Due < 0 Then
            Return 2
        End If
        Return If(task.Progress > 0, 1, 0)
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
        InitOptions()
        UpdateItems()
        axSftTree1.Items.Current = 0
        axSftTree1.get_Item(0).Selected = True
        ShowSelection()
    End Sub

    Private Sub Form1_FormClosed(ByVal sender As Object, ByVal e As FormClosedEventArgs) Handles MyBase.FormClosed
        For Each icon As Icon In icons
            icon.Dispose()
        Next
    End Sub

    Private Sub InitTree()
        Dim titles As String() = {"Task", "Owner", "Due", "Status", "Progress"}
        Dim widths As Integer() = {130, 82, 78, 90, 70}

        ' pixel values, such as column widths, are for 96 DPI
        axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch
        axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto
        axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto

        axSftTree1.ColumnsObj.Count = ColCount
        For col As Short = 0 To ColCount - 1
            axSftTree1.get_Column(col).WidthPix = widths(col)
            axSftTree1.get_Column(col).MinWidthPix = 30
            axSftTree1.get_Header(col).Text = titles(col)
        Next
        axSftTree1.get_Column(ColProgress).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Header(ColProgress).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.get_Footer(ColProgress).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight
        axSftTree1.ColumnsObj.OpenEnded = False
        axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne

        ' clicks on the expand/collapse buttons and the arrow keys expand and collapse the items
        axSftTree1.AutoRespond = True
        axSftTree1.ButtonStyle = SftTreeButtonStyleConstants.buttonsSftTreeAll
        axSftTree1.MouseOverTransitionEffect = SftTreeMouseOverTransitionEffectConstants.transitionSftTreeNone
        axSftTree1.ShowTruncated = True
        axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll
        axSftTree1.Items.CharSearchMode = SftTreeCharSearchModeConstants.searchSftTreeAllChars2
        ' keys for what the mouse does on headers, check boxes and tooltips
        axSftTree1.CommandKeys = CInt(SftTreeCommandKeyConstants.keySftTreeAll)
        defaultOddColor = axSftTree1.Items.BackColorOdd
        LoadResources()

        axSftTree1.BulkUpdate = True
        For i As Integer = 0 To plan.Length - 1
            Dim task As Task = plan(i)
            Dim index As Integer = axSftTree1.Items.Add(task.Name)
            Dim item As SftTreeItem = axSftTree1.get_Item(index)
            item.Level = CShort(task.Level)
            item.Data = i
            item.Cell(ColOwner).Text = task.Owner
        Next
        axSftTree1.BulkUpdate = False
    End Sub

    Private Sub InitOptions()
        comboDarkMode.Items.AddRange(New Object() {"Off", "On", "Auto"})
        comboDarkMode.SelectedIndex = CInt(axSftTree1.DarkMode)
        comboHighContrast.Items.AddRange(New Object() {"Off", "On", "Auto"})
        comboHighContrast.SelectedIndex = CInt(axSftTree1.HighContrastMode)
        comboTreeLines.Items.AddRange(New Object() {"Automatic", "None", "Solid", "Dotted", "Dotted, all levels"})
        comboTreeLines.SelectedIndex = 0
        comboButtons.Items.AddRange(New Object() {"Windows Explorer", "Windows theme", "Simple", "Standard", "Large", "None"})
        comboButtons.SelectedIndex = 0
        comboGrid.Items.AddRange(New Object() {"None", "Horizontal", "Vertical", "Both", "Horizontal, dotted", "Both, dotted"})
        comboGrid.SelectedIndex = 1
        comboSelectStyle.Items.AddRange(New Object() {"Entire item", "First cell", "Text only", "First cell, full width"})
        comboSelectStyle.SelectedIndex = 0
        comboNoFocus.Items.AddRange(New Object() {"Selection", "Frame", "Nothing"})
        comboNoFocus.SelectedIndex = 0
        comboHighlight.Items.AddRange(New Object() {"None", "First column", "All columns"})
        comboHighlight.SelectedIndex = 2
        comboRowHeaders.Items.AddRange(New Object() {"None", "Numbers", "Numbers, buttons"})
        comboRowHeaders.SelectedIndex = 0
        For Each c As Control In Controls
            If TypeOf c Is CheckBox Then
                CType(c, CheckBox).Checked = c IsNot checkAlternate
            End If
        Next

        initialized = True
        For Each c As Control In Controls
            If TypeOf c Is ComboBox OrElse TypeOf c Is CheckBox Then
                ApplyOption(c)
            End If
        Next
        labelHelp.Text = "Click a column header to sort by it, and drag headers to move or resize columns. A click on a check box or " &
            "the Space key marks a task, or all tasks of a parent item, as done. Double-click the edge of a header to fit its column."
    End Sub

    ' Pictures are loaded in the size needed at the DPI of the screen.
    Private Function ForDpi(ByVal pixels As Integer) As Integer
        Return pixels * axSftTree1.DPI \ 96
    End Function

    Private Sub LoadResources()
        Dim size As Integer = ForDpi(16)
        icons = New Icon() {StockIcon.Load(StockIcon.Folder, size), StockIcon.Load(StockIcon.FolderOpen, size),
            StockIcon.Load(StockIcon.Document, size)}
        boldFont = OLECvt.ToIFontDisp(New Font(axSftTree1.Font, FontStyle.Bold))
    End Sub

    Private Sub ShowPictures(ByVal show As Boolean)
        Dim items As SftTreeItems = axSftTree1.Items
        Dim pictures As SftPictureObject() = {items.ItemImageExpandable, items.ItemImageExpanded, items.ItemImageLeaf}
        For i As Integer = 0 To 2
            pictures(i).Clear()
            If show Then
                pictures(i).IconHandle = CInt(icons(i).Handle)
            End If
        Next
    End Sub

    ' Shows a task's data in its item.
    Private Sub ShowTask(ByVal index As Integer)
        Dim task As Task = TaskOf(index)
        Dim item As SftTreeItem = axSftTree1.get_Item(index)
        Dim parent As Boolean = item.DependentCount > 0
        Dim status As Integer = StatusOf(task)

        ' sorting uses the cells' Data property where the order of the texts isn't the right one
        Dim cell As SftTreeCell = item.Cell(ColDue)
        cell.Text = DateTime.Today.AddDays(task.Due).ToShortDateString()
        cell.Data = task.Due

        cell = item.Cell(ColStatus)
        cell.Text = statusNames(status)
        cell.Data = status
        If checkStatusColors.Checked Then
            cell.Image.Width = ForDpi(9)
            cell.Image.Height = ForDpi(9)
            cell.Image.SetColorSample(Ole(statusColors(status)), Ole(statusColors(status)))
        Else
            cell.Image.Clear()
        End If

        cell = item.Cell(ColProgress)
        cell.Text = task.Progress & "%"
        cell.Data = task.Progress
        cell.ProgressMax = If(checkProgress.Checked, 100, 0)
        cell.ProgressValue = task.Progress
        cell.ProgressColor = Ole(If(axSftTree1.DarkModeActive, barColorsDark(status), barColors(status)))
        cell.ProgressColorEnd = cell.ProgressColor

        For col As Short = 0 To ColCount - 1
            item.Cell(col).Font = If(parent AndAlso checkBoldParents.Checked, boldFont, Nothing)
        Next

        If Not checkCheckBoxes.Checked Then
            item.LabelImage.Clear()
        Else
            item.LabelImage.Width = ForDpi(14)
            item.LabelImage.Height = ForDpi(14)
            If task.Progress >= 100 Then
                item.LabelImage.Appearance = SftPictureImageConstants.sftImageCheckboxYes
            ElseIf parent AndAlso task.Progress > 0 Then
                item.LabelImage.Appearance = SftPictureImageConstants.sftImageCheckboxUnknown
            Else
                item.LabelImage.Appearance = SftPictureImageConstants.sftImageCheckboxNo
            End If
        End If
    End Sub

    ' Calculates the parent items from their tasks, from the last item to the first, so children come before their parents.
    Private Sub UpdateItems()
        Dim tasks As Integer = 0, done As Integer = 0, total As Integer = 0

        axSftTree1.BulkUpdate = True
        For index As Integer = axSftTree1.Items.Count - 1 To 0 Step -1
            Dim task As Task = TaskOf(index)
            Dim child As Integer = axSftTree1.get_Item(index).FirstDependent
            If child >= 0 Then
                Dim count As Integer = 0, progress As Integer = 0, due As Integer = Integer.MinValue
                While child >= 0
                    progress += TaskOf(child).Progress
                    due = Math.Max(due, TaskOf(child).Due)
                    count += 1
                    child = axSftTree1.get_Item(child).NextSibling
                End While
                task.Progress = progress \ count
                task.Due = due
            Else
                tasks += 1
                total += task.Progress
                If task.Progress >= 100 Then
                    done += 1
                End If
            End If
            ShowTask(index)
        Next
        axSftTree1.get_Footer(ColTask).Text = tasks & " tasks"
        axSftTree1.get_Footer(ColStatus).Text = done & " done"
        axSftTree1.get_Footer(ColProgress).Text = total \ tasks & "%"
        axSftTree1.BulkUpdate = False
    End Sub

    ' A check box marks a task, or all tasks of a parent item, as done or not started.
    Private Sub ToggleDone(ByVal index As Integer)
        If index < 0 Then
            Return
        End If
        Dim progress As Integer = If(TaskOf(index).Progress >= 100, 0, 100)
        Dim last As Integer = index + axSftTree1.get_Item(index).DependentAllCount
        For i As Integer = index To last
            TaskOf(i).Progress = progress
        Next
        UpdateItems()
        ShowSelection()
    End Sub

    Private Sub ShowSelection()
        Dim index As Integer = axSftTree1.Items.Current
        If index < 0 Then
            labelSelection.Text = "Selected: (none)"
            Return
        End If
        Dim task As Task = TaskOf(index)
        labelSelection.Text = "Selected: " & task.Name & ", " & task.Owner & ", due " &
            DateTime.Today.AddDays(task.Due).ToShortDateString() & ", " & statusNames(StatusOf(task)) & ", " & task.Progress & "%"
    End Sub

    ' SortDependents sorts one level, so it is called for every parent item.
    Private Sub SortTasks(ByVal parent As Integer, ByVal col As Short, ByVal order As SftTreeSortTypeConstants)
        axSftTree1.Items.SortDependents(parent, col, order)
        Dim child As Integer = If(parent < 0, 0, axSftTree1.get_Item(parent).FirstDependent)
        While child >= 0
            If axSftTree1.get_Item(child).DependentCount > 0 Then
                SortTasks(child, col, order)
            End If
            child = axSftTree1.get_Item(child).NextSibling
        End While
    End Sub

    ' The control has updated the sort indicators when it reports the click.
    Private Sub SortByColumn()
        Dim col As Short = axSftTree1.Headers.SortedColumn
        If col < 0 Then
            Return
        End If
        Dim ascending As Boolean = axSftTree1.get_Header(col).SortIndicator = SftTreeSortIndicatorConstants.sortIndicatorSftTreeAscending
        Dim order As SftTreeSortTypeConstants
        If col >= ColDue Then
            order = If(ascending, SftTreeSortTypeConstants.sortSftTreeAscCellItemData,
                SftTreeSortTypeConstants.sortSftTreeDscCellItemData)
        Else
            order = If(ascending, SftTreeSortTypeConstants.sortSftTreeAscending, SftTreeSortTypeConstants.sortSftTreeDescending)
        End If

        ' sorting drops the selection, so the same task is selected again afterwards
        Dim current As Integer = axSftTree1.Items.Current
        Dim id As Integer = If(current >= 0, axSftTree1.get_Item(current).ID, 0)
        axSftTree1.BulkUpdate = True
        SortTasks(-1, col, order)
        axSftTree1.BulkUpdate = False
        If current >= 0 Then
            current = axSftTree1.Items.ItemIndex(id)
            axSftTree1.Items.Current = current
            axSftTree1.get_Item(current).Selected = True
            axSftTree1.get_Item(current).MakeVisible()
        End If
    End Sub

    Private Sub Option_Changed(ByVal sender As Object, ByVal e As EventArgs) Handles comboDarkMode.SelectedIndexChanged,
        comboHighContrast.SelectedIndexChanged, comboTreeLines.SelectedIndexChanged, comboButtons.SelectedIndexChanged,
        comboGrid.SelectedIndexChanged, comboSelectStyle.SelectedIndexChanged, comboNoFocus.SelectedIndexChanged,
        comboHighlight.SelectedIndexChanged, comboRowHeaders.SelectedIndexChanged, checkHeaders.CheckedChanged,
        checkFooters.CheckedChanged, checkPictures.CheckedChanged, checkCheckBoxes.CheckedChanged, checkStatusColors.CheckedChanged,
        checkProgress.CheckedChanged, checkAlternate.CheckedChanged, checkBoldParents.CheckedChanged, checkReorder.CheckedChanged,
        checkSort.CheckedChanged, checkToolTips.CheckedChanged, checkThemes.CheckedChanged
        If initialized Then
            ApplyOption(sender)
        End If
    End Sub

    ' Colors set by the application are used as given in dark mode too, so there is one for each mode.
    Private Sub UpdateColors()
        Dim color As Color = If(axSftTree1.DarkModeActive, Color.FromArgb(41, 41, 41), Color.FromArgb(244, 247, 250))
        axSftTree1.Items.BackColorOdd = If(checkAlternate.Checked, Ole(color), defaultOddColor)
        UpdateItems()
    End Sub

    Private Sub ApplyOption(ByVal [option] As Object)
        Dim items As SftTreeItems = axSftTree1.Items
        If [option] Is comboDarkMode Then
            axSftTree1.DarkMode = CType(comboDarkMode.SelectedIndex, SftTreeDarkModeConstants)
            UpdateColors()
        ElseIf [option] Is comboHighContrast Then
            axSftTree1.HighContrastMode = CType(comboHighContrast.SelectedIndex, SftTreeHighContrastConstants)
            UpdateColors()
        ElseIf [option] Is comboTreeLines Then
            items.TreeLineStyle = treeLineStyles(comboTreeLines.SelectedIndex)
        ElseIf [option] Is comboButtons Then
            Dim show As Boolean = comboButtons.SelectedIndex < buttonLooks.Length
            axSftTree1.ButtonStyle = If(show, SftTreeButtonStyleConstants.buttonsSftTreeAll,
                SftTreeButtonStyleConstants.buttonsSftTreeNone)
            If show Then
                axSftTree1.ButtonAppearance = buttonLooks(comboButtons.SelectedIndex)
            End If
        ElseIf [option] Is comboGrid Then
            items.GridStyle = gridStyles(comboGrid.SelectedIndex)
        ElseIf [option] Is comboSelectStyle Then
            items.SelectStyle = selectStyles(comboSelectStyle.SelectedIndex)
        ElseIf [option] Is comboNoFocus Then
            items.NoFocusStyle = CType(comboNoFocus.SelectedIndex, SftTreeNoFocusStyleConstants)
        ElseIf [option] Is comboHighlight Then
            items.FlybyHighlightStyle = CType(comboHighlight.SelectedIndex, SftTreeFlybyHighlightStyleConstants)
        ElseIf [option] Is comboRowHeaders Then
            axSftTree1.RowHeaders.Appearance = rowHeaderLooks(comboRowHeaders.SelectedIndex)
            axSftTree1.RowHeaders.MakeOptimal()
            items.RecalcHorizontalExtent()
        ElseIf [option] Is checkHeaders Then
            axSftTree1.Headers.Appearance = If(checkHeaders.Checked, SftTreeHeaderAppearanceConstants.headerSftTreeButton,
                SftTreeHeaderAppearanceConstants.headerSftTreeNone)
        ElseIf [option] Is checkFooters Then
            axSftTree1.Footers.Appearance = If(checkFooters.Checked, SftTreeHeaderAppearanceConstants.headerSftTreeButton,
                SftTreeHeaderAppearanceConstants.headerSftTreeNone)
        ElseIf [option] Is checkPictures Then
            ShowPictures(checkPictures.Checked)
        ElseIf [option] Is checkAlternate Then
            UpdateColors()
        ElseIf [option] Is checkReorder Then
            axSftTree1.Headers.Reorderable = checkReorder.Checked
        ElseIf [option] Is checkSort Then
            axSftTree1.Headers.ClearSortIndicators()
            axSftTree1.Headers.SortIndicators = If(checkSort.Checked,
                SftTreeHeaderSortIndicatorsConstants.headerSortIndicatorsSftTreeAuto,
                SftTreeHeaderSortIndicatorsConstants.headerSortIndicatorsSftTreeNone)
        ElseIf [option] Is checkToolTips Then
            For col As Short = 0 To ColCount - 1
                axSftTree1.get_Column(col).ToolTip = checkToolTips.Checked
            Next
            items.ScrollTips = checkToolTips.Checked
        ElseIf [option] Is checkThemes Then
            axSftTree1.UseThemes = checkThemes.Checked
        Else
            UpdateItems()        ' the options for the contents of the items
        End If
    End Sub

    Private Sub buttonExpandAll_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonExpandAll.Click
        axSftTree1.Items.Expand(False, True)
    End Sub

    Private Sub buttonCollapseAll_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonCollapseAll.Click
        axSftTree1.Items.Collapse(False)
    End Sub

    Private Sub buttonFitColumns_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonFitColumns.Click
        axSftTree1.ColumnsObj.MakeOptimal()
        axSftTree1.RowHeaders.MakeOptimal()
        axSftTree1.Items.RecalcHorizontalExtent()
    End Sub

    Private Sub buttonClose_Click(ByVal sender As Object, ByVal e As EventArgs) Handles buttonClose.Click
        Close()
    End Sub

    Private Sub axSftTree1_SelectionChange(ByVal sender As Object, ByVal e As EventArgs) Handles axSftTree1.SelectionChange
        ShowSelection()
    End Sub

    Private Sub axSftTree1_ItemClick(ByVal sender As Object, ByVal e As _DSftTreeEvents_ItemClickEvent) Handles axSftTree1.ItemClick
        If e.button <> CShort(SftTreeButtonConstants.constSftTreeLeftButton) Then
            Return
        End If
        Select Case CType(e.areaType, SftTreeAreaTypeConstants)
            Case SftTreeAreaTypeConstants.constSftTreeLabel
                ToggleDone(e.itemIndex)
            Case SftTreeAreaTypeConstants.constSftTreeColumnHeader
                If checkSort.Checked Then
                    SortByColumn()
                End If
        End Select
    End Sub

    ' The second click of a double-click is reported as ItemDblClick instead of ItemClick.
    Private Sub axSftTree1_ItemDblClick(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_ItemDblClickEvent) Handles axSftTree1.ItemDblClick
        If e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeColumnRes) Then
            axSftTree1.get_Column(e.colIndex).MakeOptimal()
            axSftTree1.Items.RecalcHorizontalExtent()
        ElseIf e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeLabel) Then
            ToggleDone(e.itemIndex)
        ElseIf e.areaType = CShort(SftTreeAreaTypeConstants.constSftTreeColumnHeader) AndAlso checkSort.Checked Then
            SortByColumn()
        End If
    End Sub

    Private Sub axSftTree1_KeyPressEvent(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_KeyPressEvent) Handles axSftTree1.KeyPressEvent
        If e.keyAscii = CShort(Keys.Space) AndAlso checkCheckBoxes.Checked Then
            ToggleDone(axSftTree1.Items.Current)
            e.keyAscii = 0        ' handled
        End If
    End Sub

    ' Windows switched between light and dark mode
    Private Sub axSftTree1_DarkModeChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_DarkModeChangeEvent) Handles axSftTree1.DarkModeChange
        If initialized Then
            UpdateColors()
        End If
    End Sub

    Private Sub axSftTree1_HighContrastChange(ByVal sender As Object,
        ByVal e As _DSftTreeEvents_HighContrastChangeEvent) Handles axSftTree1.HighContrastChange
        If initialized Then
            UpdateColors()
        End If
    End Sub
End Class
