namespace DemoSample
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.axSftTree1 = new AxSftTreeLib80.AxSftTree();
            this.labelSelection = new System.Windows.Forms.Label();
            this.labelHelp = new System.Windows.Forms.Label();
            this.labelDarkMode = new System.Windows.Forms.Label();
            this.comboDarkMode = new System.Windows.Forms.ComboBox();
            this.labelHighContrast = new System.Windows.Forms.Label();
            this.comboHighContrast = new System.Windows.Forms.ComboBox();
            this.labelTreeLines = new System.Windows.Forms.Label();
            this.comboTreeLines = new System.Windows.Forms.ComboBox();
            this.labelButtons = new System.Windows.Forms.Label();
            this.comboButtons = new System.Windows.Forms.ComboBox();
            this.labelGrid = new System.Windows.Forms.Label();
            this.comboGrid = new System.Windows.Forms.ComboBox();
            this.labelSelectStyle = new System.Windows.Forms.Label();
            this.comboSelectStyle = new System.Windows.Forms.ComboBox();
            this.labelNoFocus = new System.Windows.Forms.Label();
            this.comboNoFocus = new System.Windows.Forms.ComboBox();
            this.labelHighlight = new System.Windows.Forms.Label();
            this.comboHighlight = new System.Windows.Forms.ComboBox();
            this.labelRowHeaders = new System.Windows.Forms.Label();
            this.comboRowHeaders = new System.Windows.Forms.ComboBox();
            this.checkHeaders = new System.Windows.Forms.CheckBox();
            this.checkFooters = new System.Windows.Forms.CheckBox();
            this.checkPictures = new System.Windows.Forms.CheckBox();
            this.checkCheckBoxes = new System.Windows.Forms.CheckBox();
            this.checkStatusColors = new System.Windows.Forms.CheckBox();
            this.checkProgress = new System.Windows.Forms.CheckBox();
            this.checkAlternate = new System.Windows.Forms.CheckBox();
            this.checkBoldParents = new System.Windows.Forms.CheckBox();
            this.checkReorder = new System.Windows.Forms.CheckBox();
            this.checkSort = new System.Windows.Forms.CheckBox();
            this.checkToolTips = new System.Windows.Forms.CheckBox();
            this.checkThemes = new System.Windows.Forms.CheckBox();
            this.buttonExpandAll = new System.Windows.Forms.Button();
            this.buttonCollapseAll = new System.Windows.Forms.Button();
            this.buttonFitColumns = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.groupOptions = new System.Windows.Forms.GroupBox();
            ((System.ComponentModel.ISupportInitialize)(this.axSftTree1)).BeginInit();
            this.SuspendLayout();
            //
            // axSftTree1
            //
            this.axSftTree1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.axSftTree1.Location = new System.Drawing.Point(12, 12);
            this.axSftTree1.Name = "axSftTree1";
            this.axSftTree1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftTree1.OcxState")));
            this.axSftTree1.Size = new System.Drawing.Size(560, 456);
            this.axSftTree1.TabIndex = 0;
            this.axSftTree1.SelectionChange += new System.EventHandler(this.axSftTree1_SelectionChange);
            this.axSftTree1.ItemClick += new AxSftTreeLib80._DSftTreeEvents_ItemClickEventHandler(this.axSftTree1_ItemClick);
            this.axSftTree1.ItemDblClick += new AxSftTreeLib80._DSftTreeEvents_ItemDblClickEventHandler(this.axSftTree1_ItemDblClick);
            this.axSftTree1.KeyPressEvent += new AxSftTreeLib80._DSftTreeEvents_KeyPressEventHandler(this.axSftTree1_KeyPressEvent);
            this.axSftTree1.DarkModeChange += new AxSftTreeLib80._DSftTreeEvents_DarkModeChangeEventHandler(this.axSftTree1_DarkModeChange);
            this.axSftTree1.HighContrastChange += new AxSftTreeLib80._DSftTreeEvents_HighContrastChangeEventHandler(this.axSftTree1_HighContrastChange);
            //
            // labelSelection
            //
            this.labelSelection.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSelection.Location = new System.Drawing.Point(12, 476);
            this.labelSelection.Name = "labelSelection";
            this.labelSelection.Size = new System.Drawing.Size(560, 13);
            this.labelSelection.TabIndex = 1;
            this.labelSelection.Text = "";
            this.labelSelection.UseMnemonic = false;
            this.labelSelection.AutoEllipsis = true;
            //
            // labelHelp
            //
            this.labelHelp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHelp.Location = new System.Drawing.Point(12, 498);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(560, 44);
            this.labelHelp.TabIndex = 2;
            this.labelHelp.Text = "";
            //
            // labelDarkMode
            //
            this.labelDarkMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelDarkMode.Location = new System.Drawing.Point(600, 29);
            this.labelDarkMode.Name = "labelDarkMode";
            this.labelDarkMode.Size = new System.Drawing.Size(104, 13);
            this.labelDarkMode.TabIndex = 3;
            this.labelDarkMode.Text = "Dar&k mode:";
            //
            // comboDarkMode
            //
            this.comboDarkMode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboDarkMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboDarkMode.FormattingEnabled = true;
            this.comboDarkMode.Location = new System.Drawing.Point(708, 26);
            this.comboDarkMode.Name = "comboDarkMode";
            this.comboDarkMode.Size = new System.Drawing.Size(184, 21);
            this.comboDarkMode.TabIndex = 4;
            this.comboDarkMode.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelHighContrast
            //
            this.labelHighContrast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHighContrast.Location = new System.Drawing.Point(600, 55);
            this.labelHighContrast.Name = "labelHighContrast";
            this.labelHighContrast.Size = new System.Drawing.Size(104, 13);
            this.labelHighContrast.TabIndex = 5;
            this.labelHighContrast.Text = "Hi&gh contrast:";
            //
            // comboHighContrast
            //
            this.comboHighContrast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboHighContrast.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHighContrast.FormattingEnabled = true;
            this.comboHighContrast.Location = new System.Drawing.Point(708, 52);
            this.comboHighContrast.Name = "comboHighContrast";
            this.comboHighContrast.Size = new System.Drawing.Size(184, 21);
            this.comboHighContrast.TabIndex = 6;
            this.comboHighContrast.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelTreeLines
            //
            this.labelTreeLines.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelTreeLines.Location = new System.Drawing.Point(600, 81);
            this.labelTreeLines.Name = "labelTreeLines";
            this.labelTreeLines.Size = new System.Drawing.Size(104, 13);
            this.labelTreeLines.TabIndex = 7;
            this.labelTreeLines.Text = "&Tree lines:";
            //
            // comboTreeLines
            //
            this.comboTreeLines.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboTreeLines.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboTreeLines.FormattingEnabled = true;
            this.comboTreeLines.Location = new System.Drawing.Point(708, 78);
            this.comboTreeLines.Name = "comboTreeLines";
            this.comboTreeLines.Size = new System.Drawing.Size(184, 21);
            this.comboTreeLines.TabIndex = 8;
            this.comboTreeLines.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelButtons
            //
            this.labelButtons.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelButtons.Location = new System.Drawing.Point(600, 107);
            this.labelButtons.Name = "labelButtons";
            this.labelButtons.Size = new System.Drawing.Size(104, 13);
            this.labelButtons.TabIndex = 9;
            this.labelButtons.Text = "&Buttons:";
            //
            // comboButtons
            //
            this.comboButtons.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboButtons.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboButtons.FormattingEnabled = true;
            this.comboButtons.Location = new System.Drawing.Point(708, 104);
            this.comboButtons.Name = "comboButtons";
            this.comboButtons.Size = new System.Drawing.Size(184, 21);
            this.comboButtons.TabIndex = 10;
            this.comboButtons.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelGrid
            //
            this.labelGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelGrid.Location = new System.Drawing.Point(600, 133);
            this.labelGrid.Name = "labelGrid";
            this.labelGrid.Size = new System.Drawing.Size(104, 13);
            this.labelGrid.TabIndex = 11;
            this.labelGrid.Text = "Grid &lines:";
            //
            // comboGrid
            //
            this.comboGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboGrid.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboGrid.FormattingEnabled = true;
            this.comboGrid.Location = new System.Drawing.Point(708, 130);
            this.comboGrid.Name = "comboGrid";
            this.comboGrid.Size = new System.Drawing.Size(184, 21);
            this.comboGrid.TabIndex = 12;
            this.comboGrid.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelSelectStyle
            //
            this.labelSelectStyle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelSelectStyle.Location = new System.Drawing.Point(600, 159);
            this.labelSelectStyle.Name = "labelSelectStyle";
            this.labelSelectStyle.Size = new System.Drawing.Size(104, 13);
            this.labelSelectStyle.TabIndex = 13;
            this.labelSelectStyle.Text = "&Selection:";
            //
            // comboSelectStyle
            //
            this.comboSelectStyle.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboSelectStyle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboSelectStyle.FormattingEnabled = true;
            this.comboSelectStyle.Location = new System.Drawing.Point(708, 156);
            this.comboSelectStyle.Name = "comboSelectStyle";
            this.comboSelectStyle.Size = new System.Drawing.Size(184, 21);
            this.comboSelectStyle.TabIndex = 14;
            this.comboSelectStyle.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelNoFocus
            //
            this.labelNoFocus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelNoFocus.Location = new System.Drawing.Point(600, 185);
            this.labelNoFocus.Name = "labelNoFocus";
            this.labelNoFocus.Size = new System.Drawing.Size(104, 13);
            this.labelNoFocus.TabIndex = 15;
            this.labelNoFocus.Text = "Wit&hout focus:";
            //
            // comboNoFocus
            //
            this.comboNoFocus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboNoFocus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboNoFocus.FormattingEnabled = true;
            this.comboNoFocus.Location = new System.Drawing.Point(708, 182);
            this.comboNoFocus.Name = "comboNoFocus";
            this.comboNoFocus.Size = new System.Drawing.Size(184, 21);
            this.comboNoFocus.TabIndex = 16;
            this.comboNoFocus.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelHighlight
            //
            this.labelHighlight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHighlight.Location = new System.Drawing.Point(600, 211);
            this.labelHighlight.Name = "labelHighlight";
            this.labelHighlight.Size = new System.Drawing.Size(104, 13);
            this.labelHighlight.TabIndex = 17;
            this.labelHighlight.Text = "&Mouse highlight:";
            //
            // comboHighlight
            //
            this.comboHighlight.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboHighlight.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboHighlight.FormattingEnabled = true;
            this.comboHighlight.Location = new System.Drawing.Point(708, 208);
            this.comboHighlight.Name = "comboHighlight";
            this.comboHighlight.Size = new System.Drawing.Size(184, 21);
            this.comboHighlight.TabIndex = 18;
            this.comboHighlight.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // labelRowHeaders
            //
            this.labelRowHeaders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelRowHeaders.Location = new System.Drawing.Point(600, 237);
            this.labelRowHeaders.Name = "labelRowHeaders";
            this.labelRowHeaders.Size = new System.Drawing.Size(104, 13);
            this.labelRowHeaders.TabIndex = 19;
            this.labelRowHeaders.Text = "&Row headers:";
            //
            // comboRowHeaders
            //
            this.comboRowHeaders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboRowHeaders.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboRowHeaders.FormattingEnabled = true;
            this.comboRowHeaders.Location = new System.Drawing.Point(708, 234);
            this.comboRowHeaders.Name = "comboRowHeaders";
            this.comboRowHeaders.Size = new System.Drawing.Size(184, 21);
            this.comboRowHeaders.TabIndex = 20;
            this.comboRowHeaders.SelectedIndexChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkHeaders
            //
            this.checkHeaders.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkHeaders.Location = new System.Drawing.Point(600, 264);
            this.checkHeaders.Name = "checkHeaders";
            this.checkHeaders.Size = new System.Drawing.Size(148, 17);
            this.checkHeaders.TabIndex = 21;
            this.checkHeaders.Text = "Column headers";
            this.checkHeaders.UseVisualStyleBackColor = true;
            this.checkHeaders.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkFooters
            //
            this.checkFooters.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkFooters.Location = new System.Drawing.Point(600, 287);
            this.checkFooters.Name = "checkFooters";
            this.checkFooters.Size = new System.Drawing.Size(148, 17);
            this.checkFooters.TabIndex = 22;
            this.checkFooters.Text = "Column footers";
            this.checkFooters.UseVisualStyleBackColor = true;
            this.checkFooters.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkPictures
            //
            this.checkPictures.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkPictures.Location = new System.Drawing.Point(600, 310);
            this.checkPictures.Name = "checkPictures";
            this.checkPictures.Size = new System.Drawing.Size(148, 17);
            this.checkPictures.TabIndex = 23;
            this.checkPictures.Text = "&Pictures";
            this.checkPictures.UseVisualStyleBackColor = true;
            this.checkPictures.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkCheckBoxes
            //
            this.checkCheckBoxes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkCheckBoxes.Location = new System.Drawing.Point(600, 333);
            this.checkCheckBoxes.Name = "checkCheckBoxes";
            this.checkCheckBoxes.Size = new System.Drawing.Size(148, 17);
            this.checkCheckBoxes.TabIndex = 24;
            this.checkCheckBoxes.Text = "Check bo&xes";
            this.checkCheckBoxes.UseVisualStyleBackColor = true;
            this.checkCheckBoxes.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkStatusColors
            //
            this.checkStatusColors.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkStatusColors.Location = new System.Drawing.Point(600, 356);
            this.checkStatusColors.Name = "checkStatusColors";
            this.checkStatusColors.Size = new System.Drawing.Size(148, 17);
            this.checkStatusColors.TabIndex = 25;
            this.checkStatusColors.Text = "Status colors";
            this.checkStatusColors.UseVisualStyleBackColor = true;
            this.checkStatusColors.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkProgress
            //
            this.checkProgress.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkProgress.Location = new System.Drawing.Point(600, 379);
            this.checkProgress.Name = "checkProgress";
            this.checkProgress.Size = new System.Drawing.Size(148, 17);
            this.checkProgress.TabIndex = 26;
            this.checkProgress.Text = "Progress bars";
            this.checkProgress.UseVisualStyleBackColor = true;
            this.checkProgress.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkAlternate
            //
            this.checkAlternate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkAlternate.Location = new System.Drawing.Point(752, 264);
            this.checkAlternate.Name = "checkAlternate";
            this.checkAlternate.Size = new System.Drawing.Size(142, 17);
            this.checkAlternate.TabIndex = 27;
            this.checkAlternate.Text = "&Alternate row color";
            this.checkAlternate.UseVisualStyleBackColor = true;
            this.checkAlternate.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkBoldParents
            //
            this.checkBoldParents.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkBoldParents.Location = new System.Drawing.Point(752, 287);
            this.checkBoldParents.Name = "checkBoldParents";
            this.checkBoldParents.Size = new System.Drawing.Size(142, 17);
            this.checkBoldParents.TabIndex = 28;
            this.checkBoldParents.Text = "Bold parent items";
            this.checkBoldParents.UseVisualStyleBackColor = true;
            this.checkBoldParents.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkReorder
            //
            this.checkReorder.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkReorder.Location = new System.Drawing.Point(752, 310);
            this.checkReorder.Name = "checkReorder";
            this.checkReorder.Size = new System.Drawing.Size(142, 17);
            this.checkReorder.TabIndex = 29;
            this.checkReorder.Text = "Reorder columns";
            this.checkReorder.UseVisualStyleBackColor = true;
            this.checkReorder.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkSort
            //
            this.checkSort.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkSort.Location = new System.Drawing.Point(752, 333);
            this.checkSort.Name = "checkSort";
            this.checkSort.Size = new System.Drawing.Size(142, 17);
            this.checkSort.TabIndex = 30;
            this.checkSort.Text = "Sort by column";
            this.checkSort.UseVisualStyleBackColor = true;
            this.checkSort.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkToolTips
            //
            this.checkToolTips.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkToolTips.Location = new System.Drawing.Point(752, 356);
            this.checkToolTips.Name = "checkToolTips";
            this.checkToolTips.Size = new System.Drawing.Size(142, 17);
            this.checkToolTips.TabIndex = 31;
            this.checkToolTips.Text = "Tooltips";
            this.checkToolTips.UseVisualStyleBackColor = true;
            this.checkToolTips.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // checkThemes
            //
            this.checkThemes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkThemes.Location = new System.Drawing.Point(752, 379);
            this.checkThemes.Name = "checkThemes";
            this.checkThemes.Size = new System.Drawing.Size(142, 17);
            this.checkThemes.TabIndex = 32;
            this.checkThemes.Text = "&Use themes";
            this.checkThemes.UseVisualStyleBackColor = true;
            this.checkThemes.CheckedChanged += new System.EventHandler(this.Option_Changed);
            //
            // buttonExpandAll
            //
            this.buttonExpandAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonExpandAll.Location = new System.Drawing.Point(600, 410);
            this.buttonExpandAll.Name = "buttonExpandAll";
            this.buttonExpandAll.Size = new System.Drawing.Size(92, 25);
            this.buttonExpandAll.TabIndex = 33;
            this.buttonExpandAll.Text = "&Expand All";
            this.buttonExpandAll.UseVisualStyleBackColor = true;
            this.buttonExpandAll.Click += new System.EventHandler(this.buttonExpandAll_Click);
            //
            // buttonCollapseAll
            //
            this.buttonCollapseAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCollapseAll.Location = new System.Drawing.Point(700, 410);
            this.buttonCollapseAll.Name = "buttonCollapseAll";
            this.buttonCollapseAll.Size = new System.Drawing.Size(92, 25);
            this.buttonCollapseAll.TabIndex = 34;
            this.buttonCollapseAll.Text = "&Collapse All";
            this.buttonCollapseAll.UseVisualStyleBackColor = true;
            this.buttonCollapseAll.Click += new System.EventHandler(this.buttonCollapseAll_Click);
            //
            // buttonFitColumns
            //
            this.buttonFitColumns.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonFitColumns.Location = new System.Drawing.Point(800, 410);
            this.buttonFitColumns.Name = "buttonFitColumns";
            this.buttonFitColumns.Size = new System.Drawing.Size(92, 25);
            this.buttonFitColumns.TabIndex = 35;
            this.buttonFitColumns.Text = "&Fit Columns";
            this.buttonFitColumns.UseVisualStyleBackColor = true;
            this.buttonFitColumns.Click += new System.EventHandler(this.buttonFitColumns_Click);
            //
            // buttonClose
            //
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.Location = new System.Drawing.Point(810, 517);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(82, 25);
            this.buttonClose.TabIndex = 36;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            //
            // groupOptions
            //
            this.groupOptions.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.groupOptions.Location = new System.Drawing.Point(588, 6);
            this.groupOptions.Name = "groupOptions";
            this.groupOptions.Size = new System.Drawing.Size(316, 440);
            this.groupOptions.TabIndex = 37;
            this.groupOptions.TabStop = false;
            this.groupOptions.Text = "Options";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(916, 554);
            this.Controls.Add(this.axSftTree1);
            this.Controls.Add(this.labelSelection);
            this.Controls.Add(this.labelHelp);
            this.Controls.Add(this.labelDarkMode);
            this.Controls.Add(this.comboDarkMode);
            this.Controls.Add(this.labelHighContrast);
            this.Controls.Add(this.comboHighContrast);
            this.Controls.Add(this.labelTreeLines);
            this.Controls.Add(this.comboTreeLines);
            this.Controls.Add(this.labelButtons);
            this.Controls.Add(this.comboButtons);
            this.Controls.Add(this.labelGrid);
            this.Controls.Add(this.comboGrid);
            this.Controls.Add(this.labelSelectStyle);
            this.Controls.Add(this.comboSelectStyle);
            this.Controls.Add(this.labelNoFocus);
            this.Controls.Add(this.comboNoFocus);
            this.Controls.Add(this.labelHighlight);
            this.Controls.Add(this.comboHighlight);
            this.Controls.Add(this.labelRowHeaders);
            this.Controls.Add(this.comboRowHeaders);
            this.Controls.Add(this.checkHeaders);
            this.Controls.Add(this.checkFooters);
            this.Controls.Add(this.checkPictures);
            this.Controls.Add(this.checkCheckBoxes);
            this.Controls.Add(this.checkStatusColors);
            this.Controls.Add(this.checkProgress);
            this.Controls.Add(this.checkAlternate);
            this.Controls.Add(this.checkBoldParents);
            this.Controls.Add(this.checkReorder);
            this.Controls.Add(this.checkSort);
            this.Controls.Add(this.checkToolTips);
            this.Controls.Add(this.checkThemes);
            this.Controls.Add(this.buttonExpandAll);
            this.Controls.Add(this.buttonCollapseAll);
            this.Controls.Add(this.buttonFitColumns);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.groupOptions);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftTree/OCX - Demo Sample";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.axSftTree1)).EndInit();
            this.ResumeLayout(false);
        }
        #endregion

        private AxSftTreeLib80.AxSftTree axSftTree1;
        private System.Windows.Forms.Label labelSelection;
        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.Label labelDarkMode;
        private System.Windows.Forms.ComboBox comboDarkMode;
        private System.Windows.Forms.Label labelHighContrast;
        private System.Windows.Forms.ComboBox comboHighContrast;
        private System.Windows.Forms.Label labelTreeLines;
        private System.Windows.Forms.ComboBox comboTreeLines;
        private System.Windows.Forms.Label labelButtons;
        private System.Windows.Forms.ComboBox comboButtons;
        private System.Windows.Forms.Label labelGrid;
        private System.Windows.Forms.ComboBox comboGrid;
        private System.Windows.Forms.Label labelSelectStyle;
        private System.Windows.Forms.ComboBox comboSelectStyle;
        private System.Windows.Forms.Label labelNoFocus;
        private System.Windows.Forms.ComboBox comboNoFocus;
        private System.Windows.Forms.Label labelHighlight;
        private System.Windows.Forms.ComboBox comboHighlight;
        private System.Windows.Forms.Label labelRowHeaders;
        private System.Windows.Forms.ComboBox comboRowHeaders;
        private System.Windows.Forms.CheckBox checkHeaders;
        private System.Windows.Forms.CheckBox checkFooters;
        private System.Windows.Forms.CheckBox checkPictures;
        private System.Windows.Forms.CheckBox checkCheckBoxes;
        private System.Windows.Forms.CheckBox checkStatusColors;
        private System.Windows.Forms.CheckBox checkProgress;
        private System.Windows.Forms.CheckBox checkAlternate;
        private System.Windows.Forms.CheckBox checkBoldParents;
        private System.Windows.Forms.CheckBox checkReorder;
        private System.Windows.Forms.CheckBox checkSort;
        private System.Windows.Forms.CheckBox checkToolTips;
        private System.Windows.Forms.CheckBox checkThemes;
        private System.Windows.Forms.Button buttonExpandAll;
        private System.Windows.Forms.Button buttonCollapseAll;
        private System.Windows.Forms.Button buttonFitColumns;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.GroupBox groupOptions;
    }
}
