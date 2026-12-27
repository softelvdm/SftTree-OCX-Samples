// SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

using Softelvdm.OLEConvert;
using System;
using System.Drawing;
using System.Windows.Forms;

using AxSftTreeLib80;
using SftTreeLib80;

namespace DemoSample
{
    public class Form1 : System.Windows.Forms.Form
    {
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

        public Form1()
        {
            InitializeComponent();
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

        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.Run(new Form1());
        }
        //--locate-marker--

        private const int ColTask = 0, ColOwner = 1, ColDue = 2, ColStatus = 3, ColProgress = 4, ColCount = 5;

        private class Task {
            public int Level;
            public string Name, Owner;
            public int Due;                 // days from today; parent items show the latest date of their tasks
            public int Progress;            // percent; parent items show the average of their tasks
            public Task(int lvl, string title, string who, int days = 0, int percent = 0) {
                Level = lvl;
                Name = title;
                Owner = who;
                Due = days;
                Progress = percent;
            }
        }

        private static readonly Task[] plan = {
            new Task(0, "Contoso Website", "Anna Berg"),
            new Task(1, "Planning", "Anna Berg"),
            new Task(2, "Collect requirements", "Anna Berg", -41, 100),
            new Task(2, "Interview customers", "Marco Silva", -34, 100),
            new Task(2, "Approve budget", "Joan Keller", -30, 100),
            new Task(1, "Design", "Priya Nair"),
            new Task(2, "Page layouts", "Priya Nair", -12, 100),
            new Task(2, "Icons and photos", "Priya Nair", -3, 70),
            new Task(2, "Accessibility review", "Tom Becker", 6, 25),
            new Task(1, "Development", "Marco Silva"),
            new Task(2, "Product catalog", "Marco Silva", 9, 60),
            new Task(2, "Shopping cart", "Li Wei", 16, 35),
            new Task(2, "Payment service", "Li Wei", 23, 0),
            new Task(0, "Fabrikam Annual Report", "Joan Keller"),
            new Task(1, "Financial statements", "Joan Keller"),
            new Task(2, "Income statement", "Joan Keller", -5, 100),
            new Task(2, "Balance sheet", "Joan Keller", -2, 85),
            new Task(2, "Notes and disclosures", "Omar Haddad", 4, 40),
            new Task(1, "Letter to shareholders", "Omar Haddad", 8, 10),
            new Task(1, "Print and distribute", "Tom Becker", 28, 0),
            new Task(0, "Northwind Warehouse Move", "Tom Becker"),
            new Task(1, "Inventory", "Li Wei"),
            new Task(2, "Count stock", "Li Wei", -8, 100),
            new Task(2, "Label shelves", "Omar Haddad", 2, 50),
            new Task(1, "Moving company", "Tom Becker"),
            new Task(2, "Compare quotes", "Tom Becker", -15, 100),
            new Task(2, "Sign contract", "Tom Becker", -1, 0),
            new Task(1, "Moving day", "Tom Becker", 35, 0),
        };

        private static readonly string[] statusNames = { "Not started", "In progress", "Late", "Done" };
        private static readonly Color[] statusColors = {
            Color.FromArgb(138, 138, 138), Color.FromArgb(40, 130, 220), Color.FromArgb(215, 65, 65), Color.FromArgb(50, 150, 70),
        };
        // the progress bars are dimmed, so the text on them stays readable
        private static readonly Color[] barColors = {
            Color.FromArgb(225, 225, 225), Color.FromArgb(185, 217, 249), Color.FromArgb(250, 205, 205), Color.FromArgb(195, 232, 203),
        };
        private static readonly Color[] barColorsDark = {
            Color.FromArgb(70, 70, 70), Color.FromArgb(24, 78, 130), Color.FromArgb(125, 40, 40), Color.FromArgb(28, 92, 44),
        };

        private static readonly SftTreeTreeLineStyleConstants[] treeLineStyles = {
            SftTreeTreeLineStyleConstants.treeSftTreeAutomatic0, SftTreeTreeLineStyleConstants.treeSftTreeNone,
            SftTreeTreeLineStyleConstants.treeSftTreeShown, SftTreeTreeLineStyleConstants.treeSftTreeDotted,
            SftTreeTreeLineStyleConstants.treeSftTreeDotted0,
        };
        private static readonly SftTreeButtonAppearanceConstants[] buttonLooks = {
            SftTreeButtonAppearanceConstants.buttonsSftTreeAutoThemeVista, SftTreeButtonAppearanceConstants.buttonsSftTreeAutoTheme,
            SftTreeButtonAppearanceConstants.buttonsSftTreeSimple, SftTreeButtonAppearanceConstants.buttonsSftTreeClassicSmall,
            SftTreeButtonAppearanceConstants.buttonsSftTreeClassicLarge,
        };
        private static readonly SftTreeGridStyleConstants[] gridStyles = {
            SftTreeGridStyleConstants.gridSftTreeNone, SftTreeGridStyleConstants.gridSftTreeHorz, SftTreeGridStyleConstants.gridSftTreeVert,
            SftTreeGridStyleConstants.gridSftTreeBoth, SftTreeGridStyleConstants.gridSftTreeHorzDot, SftTreeGridStyleConstants.gridSftTreeBothDot,
        };
        private static readonly SftTreeSelectStyleConstants[] selectStyles = {
            SftTreeSelectStyleConstants.selectSftTreeAll, SftTreeSelectStyleConstants.selectSftTreeCell1,
            SftTreeSelectStyleConstants.selectSftTreeText, SftTreeSelectStyleConstants.selectSftTreeCell1Full,
        };
        private static readonly SftTreeRowHeaderAppearanceConstants[] rowHeaderLooks = {
            SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeNone, SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeTextCnt1,
            SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeButtonCnt1,
        };

        private bool initialized;
        private uint defaultOddColor;                       // the control's own color for odd rows
        private Icon[] icons = new Icon[0];                 // expandable, expanded and leaf items
        private stdole.IFontDisp boldFont;                  // parent items

        private static uint Ole(Color color) { return (uint)ColorTranslator.ToOle(color); }

        private Task TaskOf(int index) { return plan[axSftTree1.get_Item(index).Data]; }

        private static int StatusOf(Task task) {
            if (task.Progress >= 100)
                return 3;
            if (task.Due < 0)
                return 2;
            return task.Progress > 0 ? 1 : 0;
        }

        // ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and sizes
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified) {
            base.ScaleControl(factor, specified);
            foreach (Control c in Controls)
                if (c is AxHost)
                    c.SetBounds((int)Math.Round(c.Left * factor.Width), (int)Math.Round(c.Top * factor.Height), (int)Math.Round(c.Width * factor.Width), (int)Math.Round(c.Height * factor.Height));
        }

        private void Form1_Load(object sender, EventArgs e) {
            InitTree();
            InitOptions();
            UpdateItems();
            axSftTree1.Items.Current = 0;
            axSftTree1.get_Item(0).Selected = true;
            ShowSelection();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e) {
            foreach (Icon icon in icons)
                icon.Dispose();
        }

        private void InitTree() {
            string[] titles = { "Task", "Owner", "Due", "Status", "Progress" };
            int[] widths = { 130, 82, 78, 90, 70 };

            // pixel values, such as column widths, are for 96 DPI
            axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch;
            axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto;
            axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto;

            axSftTree1.ColumnsObj.Count = ColCount;
            for (short col = 0; col < ColCount; ++col) {
                axSftTree1.get_Column(col).WidthPix = widths[col];
                axSftTree1.get_Column(col).MinWidthPix = 30;
                axSftTree1.get_Header(col).Text = titles[col];
            }
            axSftTree1.get_Column(ColProgress).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Header(ColProgress).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Footer(ColProgress).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.ColumnsObj.OpenEnded = false;
            axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne;

            // clicks on the expand/collapse buttons and the arrow keys expand and collapse the items
            axSftTree1.AutoRespond = true;
            axSftTree1.ButtonStyle = SftTreeButtonStyleConstants.buttonsSftTreeAll;
            axSftTree1.MouseOverTransitionEffect = SftTreeMouseOverTransitionEffectConstants.transitionSftTreeNone;
            axSftTree1.ShowTruncated = true;
            axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll;
            axSftTree1.Items.CharSearchMode = SftTreeCharSearchModeConstants.searchSftTreeAllChars2;
            // keys for what the mouse does on headers, check boxes and tooltips
            axSftTree1.CommandKeys = (int)SftTreeCommandKeyConstants.keySftTreeAll;
            defaultOddColor = axSftTree1.Items.BackColorOdd;
            LoadResources();

            axSftTree1.BulkUpdate = true;
            for (int i = 0; i < plan.Length; ++i) {
                Task task = plan[i];
                int index = axSftTree1.Items.Add(task.Name);
                SftTreeItem item = axSftTree1.get_Item(index);
                item.Level = (short)task.Level;
                item.Data = i;
                item.get_Cell(ColOwner).Text = task.Owner;
            }
            axSftTree1.BulkUpdate = false;
        }

        private void InitOptions() {
            comboDarkMode.Items.AddRange(new object[] { "Off", "On", "Auto" });
            comboDarkMode.SelectedIndex = (int)axSftTree1.DarkMode;
            comboHighContrast.Items.AddRange(new object[] { "Off", "On", "Auto" });
            comboHighContrast.SelectedIndex = (int)axSftTree1.HighContrastMode;
            comboTreeLines.Items.AddRange(new object[] { "Automatic", "None", "Solid", "Dotted", "Dotted, all levels" });
            comboTreeLines.SelectedIndex = 0;
            comboButtons.Items.AddRange(new object[] { "Windows Explorer", "Windows theme", "Simple", "Standard", "Large", "None" });
            comboButtons.SelectedIndex = 0;
            comboGrid.Items.AddRange(new object[] { "None", "Horizontal", "Vertical", "Both", "Horizontal, dotted", "Both, dotted" });
            comboGrid.SelectedIndex = 1;
            comboSelectStyle.Items.AddRange(new object[] { "Entire item", "First cell", "Text only", "First cell, full width" });
            comboSelectStyle.SelectedIndex = 0;
            comboNoFocus.Items.AddRange(new object[] { "Selection", "Frame", "Nothing" });
            comboNoFocus.SelectedIndex = 0;
            comboHighlight.Items.AddRange(new object[] { "None", "First column", "All columns" });
            comboHighlight.SelectedIndex = 2;
            comboRowHeaders.Items.AddRange(new object[] { "None", "Numbers", "Numbers, buttons" });
            comboRowHeaders.SelectedIndex = 0;
            foreach (Control c in Controls)
                if (c is CheckBox)
                    ((CheckBox)c).Checked = c != checkAlternate;

            initialized = true;
            foreach (Control c in Controls)
                if (c is ComboBox || c is CheckBox)
                    ApplyOption(c);
            labelHelp.Text = "Click a column header to sort by it, and drag headers to move or resize columns. A click on a check box or " +
                "the Space key marks a task, or all tasks of a parent item, as done. Double-click the edge of a header to fit its column.";
        }

        // Pictures are loaded in the size needed at the DPI of the screen.
        private int ForDpi(int pixels) { return pixels * axSftTree1.DPI / 96; }

        private void LoadResources() {
            int size = ForDpi(16);
            icons = new Icon[] { StockIcon.Load(StockIcon.Folder, size), StockIcon.Load(StockIcon.FolderOpen, size), StockIcon.Load(StockIcon.Document, size) };
            boldFont = OLECvt.ToIFontDisp(new Font(axSftTree1.Font, FontStyle.Bold));
        }

        private void ShowPictures(bool show) {
            SftTreeItems items = axSftTree1.Items;
            SftPictureObject[] pictures = { items.ItemImageExpandable, items.ItemImageExpanded, items.ItemImageLeaf };
            for (int i = 0; i < 3; ++i) {
                pictures[i].Clear();
                if (show)
                    pictures[i].IconHandle = (int)icons[i].Handle;
            }
        }

        // Shows a task's data in its item.
        private void ShowTask(int index) {
            Task task = TaskOf(index);
            SftTreeItem item = axSftTree1.get_Item(index);
            bool parent = item.DependentCount > 0;
            int status = StatusOf(task);

            // sorting uses the cells' Data property where the order of the texts isn't the right one
            SftTreeCell cell = item.get_Cell(ColDue);
            cell.Text = DateTime.Today.AddDays(task.Due).ToShortDateString();
            cell.Data = task.Due;

            cell = item.get_Cell(ColStatus);
            cell.Text = statusNames[status];
            cell.Data = status;
            if (checkStatusColors.Checked) {
                cell.Image.Width = ForDpi(9);
                cell.Image.Height = ForDpi(9);
                cell.Image.SetColorSample(Ole(statusColors[status]), Ole(statusColors[status]));
            } else
                cell.Image.Clear();

            cell = item.get_Cell(ColProgress);
            cell.Text = task.Progress + "%";
            cell.Data = task.Progress;
            cell.ProgressMax = checkProgress.Checked ? 100 : 0;
            cell.ProgressValue = task.Progress;
            cell.ProgressColor = Ole(axSftTree1.DarkModeActive ? barColorsDark[status] : barColors[status]);
            cell.ProgressColorEnd = cell.ProgressColor;

            for (short col = 0; col < ColCount; ++col)
                item.get_Cell(col).Font = parent && checkBoldParents.Checked ? boldFont : null;

            if (!checkCheckBoxes.Checked)
                item.LabelImage.Clear();
            else {
                item.LabelImage.Width = ForDpi(14);
                item.LabelImage.Height = ForDpi(14);
                if (task.Progress >= 100)
                    item.LabelImage.Appearance = SftPictureImageConstants.sftImageCheckboxYes;
                else if (parent && task.Progress > 0)
                    item.LabelImage.Appearance = SftPictureImageConstants.sftImageCheckboxUnknown;
                else
                    item.LabelImage.Appearance = SftPictureImageConstants.sftImageCheckboxNo;
            }
        }

        // Calculates the parent items from their tasks, from the last item to the first, so children come before their parents.
        private void UpdateItems() {
            int tasks = 0, done = 0, total = 0;

            axSftTree1.BulkUpdate = true;
            for (int index = axSftTree1.Items.Count - 1; index >= 0; --index) {
                Task task = TaskOf(index);
                int child = axSftTree1.get_Item(index).FirstDependent;
                if (child >= 0) {
                    int count = 0, progress = 0, due = int.MinValue;
                    while (child >= 0) {
                        progress += TaskOf(child).Progress;
                        due = Math.Max(due, TaskOf(child).Due);
                        ++count;
                        child = axSftTree1.get_Item(child).NextSibling;
                    }
                    task.Progress = progress / count;
                    task.Due = due;
                } else {
                    ++tasks;
                    total += task.Progress;
                    if (task.Progress >= 100)
                        ++done;
                }
                ShowTask(index);
            }
            axSftTree1.get_Footer(ColTask).Text = tasks + " tasks";
            axSftTree1.get_Footer(ColStatus).Text = done + " done";
            axSftTree1.get_Footer(ColProgress).Text = total / tasks + "%";
            axSftTree1.BulkUpdate = false;
        }

        // A check box marks a task, or all tasks of a parent item, as done or not started.
        private void ToggleDone(int index) {
            if (index < 0)
                return;
            int progress = TaskOf(index).Progress >= 100 ? 0 : 100;
            int last = index + axSftTree1.get_Item(index).DependentAllCount;
            for (int i = index; i <= last; ++i)
                TaskOf(i).Progress = progress;
            UpdateItems();
            ShowSelection();
        }

        private void ShowSelection() {
            int index = axSftTree1.Items.Current;
            if (index < 0) {
                labelSelection.Text = "Selected: (none)";
                return;
            }
            Task task = TaskOf(index);
            labelSelection.Text = "Selected: " + task.Name + ", " + task.Owner + ", due " + DateTime.Today.AddDays(task.Due).ToShortDateString() + ", " +
                statusNames[StatusOf(task)] + ", " + task.Progress + "%";
        }

        // SortDependents sorts one level, so it is called for every parent item.
        private void SortTasks(int parent, short col, SftTreeSortTypeConstants order) {
            axSftTree1.Items.SortDependents(parent, col, order);
            int child = parent < 0 ? 0 : axSftTree1.get_Item(parent).FirstDependent;
            while (child >= 0) {
                if (axSftTree1.get_Item(child).DependentCount > 0)
                    SortTasks(child, col, order);
                child = axSftTree1.get_Item(child).NextSibling;
            }
        }

        // The control has updated the sort indicators when it reports the click.
        private void SortByColumn() {
            short col = axSftTree1.Headers.SortedColumn;
            if (col < 0)
                return;
            bool ascending = axSftTree1.get_Header(col).SortIndicator == SftTreeSortIndicatorConstants.sortIndicatorSftTreeAscending;
            SftTreeSortTypeConstants order;
            if (col >= ColDue)
                order = ascending ? SftTreeSortTypeConstants.sortSftTreeAscCellItemData : SftTreeSortTypeConstants.sortSftTreeDscCellItemData;
            else
                order = ascending ? SftTreeSortTypeConstants.sortSftTreeAscending : SftTreeSortTypeConstants.sortSftTreeDescending;

            // sorting drops the selection, so the same task is selected again afterwards
            int current = axSftTree1.Items.Current;
            int id = current >= 0 ? axSftTree1.get_Item(current).ID : 0;
            axSftTree1.BulkUpdate = true;
            SortTasks(-1, col, order);
            axSftTree1.BulkUpdate = false;
            if (current >= 0) {
                current = axSftTree1.Items.get_ItemIndex(id);
                axSftTree1.Items.Current = current;
                axSftTree1.get_Item(current).Selected = true;
                axSftTree1.get_Item(current).MakeVisible();
            }
        }

        private void Option_Changed(object sender, EventArgs e) {
            if (initialized)
                ApplyOption(sender);
        }

        // Colors set by the application are used as given in dark mode too, so there is one for each mode.
        private void UpdateColors() {
            Color color = axSftTree1.DarkModeActive ? Color.FromArgb(41, 41, 41) : Color.FromArgb(244, 247, 250);
            axSftTree1.Items.BackColorOdd = checkAlternate.Checked ? Ole(color) : defaultOddColor;
            UpdateItems();
        }

        private void ApplyOption(object option) {
            SftTreeItems items = axSftTree1.Items;
            if (option == comboDarkMode) {
                axSftTree1.DarkMode = (SftTreeDarkModeConstants)comboDarkMode.SelectedIndex;
                UpdateColors();
            } else if (option == comboHighContrast) {
                axSftTree1.HighContrastMode = (SftTreeHighContrastConstants)comboHighContrast.SelectedIndex;
                UpdateColors();
            } else if (option == comboTreeLines) {
                items.TreeLineStyle = treeLineStyles[comboTreeLines.SelectedIndex];
            } else if (option == comboButtons) {
                bool show = comboButtons.SelectedIndex < buttonLooks.Length;
                axSftTree1.ButtonStyle = show ? SftTreeButtonStyleConstants.buttonsSftTreeAll : SftTreeButtonStyleConstants.buttonsSftTreeNone;
                if (show)
                    axSftTree1.ButtonAppearance = buttonLooks[comboButtons.SelectedIndex];
            } else if (option == comboGrid) {
                items.GridStyle = gridStyles[comboGrid.SelectedIndex];
            } else if (option == comboSelectStyle) {
                items.SelectStyle = selectStyles[comboSelectStyle.SelectedIndex];
            } else if (option == comboNoFocus) {
                items.NoFocusStyle = (SftTreeNoFocusStyleConstants)comboNoFocus.SelectedIndex;
            } else if (option == comboHighlight) {
                items.FlybyHighlightStyle = (SftTreeFlybyHighlightStyleConstants)comboHighlight.SelectedIndex;
            } else if (option == comboRowHeaders) {
                axSftTree1.RowHeaders.Appearance = rowHeaderLooks[comboRowHeaders.SelectedIndex];
                axSftTree1.RowHeaders.MakeOptimal();
                items.RecalcHorizontalExtent();
            } else if (option == checkHeaders) {
                axSftTree1.Headers.Appearance = checkHeaders.Checked ? SftTreeHeaderAppearanceConstants.headerSftTreeButton : SftTreeHeaderAppearanceConstants.headerSftTreeNone;
            } else if (option == checkFooters) {
                axSftTree1.Footers.Appearance = checkFooters.Checked ? SftTreeHeaderAppearanceConstants.headerSftTreeButton : SftTreeHeaderAppearanceConstants.headerSftTreeNone;
            } else if (option == checkPictures) {
                ShowPictures(checkPictures.Checked);
            } else if (option == checkAlternate) {
                UpdateColors();
            } else if (option == checkReorder) {
                axSftTree1.Headers.Reorderable = checkReorder.Checked;
            } else if (option == checkSort) {
                axSftTree1.Headers.ClearSortIndicators();
                axSftTree1.Headers.SortIndicators = checkSort.Checked ? SftTreeHeaderSortIndicatorsConstants.headerSortIndicatorsSftTreeAuto :
                    SftTreeHeaderSortIndicatorsConstants.headerSortIndicatorsSftTreeNone;
            } else if (option == checkToolTips) {
                for (short col = 0; col < ColCount; ++col)
                    axSftTree1.get_Column(col).ToolTip = checkToolTips.Checked;
                items.ScrollTips = checkToolTips.Checked;
            } else if (option == checkThemes) {
                axSftTree1.UseThemes = checkThemes.Checked;
            } else {
                UpdateItems();                  // the options for the contents of the items
            }
        }

        private void buttonExpandAll_Click(object sender, EventArgs e) {
            axSftTree1.Items.Expand(false, true);
        }

        private void buttonCollapseAll_Click(object sender, EventArgs e) {
            axSftTree1.Items.Collapse(false);
        }

        private void buttonFitColumns_Click(object sender, EventArgs e) {
            axSftTree1.ColumnsObj.MakeOptimal();
            axSftTree1.RowHeaders.MakeOptimal();
            axSftTree1.Items.RecalcHorizontalExtent();
        }

        private void buttonClose_Click(object sender, EventArgs e) {
            Close();
        }

        private void axSftTree1_SelectionChange(object sender, EventArgs e) {
            ShowSelection();
        }

        private void axSftTree1_ItemClick(object sender, _DSftTreeEvents_ItemClickEvent e) {
            if (e.button != (short)SftTreeButtonConstants.constSftTreeLeftButton)
                return;
            switch ((SftTreeAreaTypeConstants)e.areaType) {
            case SftTreeAreaTypeConstants.constSftTreeLabel:
                ToggleDone(e.itemIndex);
                break;
            case SftTreeAreaTypeConstants.constSftTreeColumnHeader:
                if (checkSort.Checked)
                    SortByColumn();
                break;
            }
        }

        // The second click of a double-click is reported as ItemDblClick instead of ItemClick.
        private void axSftTree1_ItemDblClick(object sender, _DSftTreeEvents_ItemDblClickEvent e) {
            if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeColumnRes) {
                axSftTree1.get_Column(e.colIndex).MakeOptimal();
                axSftTree1.Items.RecalcHorizontalExtent();
            } else if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeLabel)
                ToggleDone(e.itemIndex);
            else if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeColumnHeader && checkSort.Checked)
                SortByColumn();
        }

        private void axSftTree1_KeyPressEvent(object sender, _DSftTreeEvents_KeyPressEvent e) {
            if (e.keyAscii == (short)Keys.Space && checkCheckBoxes.Checked) {
                ToggleDone(axSftTree1.Items.Current);
                e.keyAscii = 0;                 // handled
            }
        }

        // Windows switched between light and dark mode
        private void axSftTree1_DarkModeChange(object sender, _DSftTreeEvents_DarkModeChangeEvent e) {
            if (initialized)
                UpdateColors();
        }

        private void axSftTree1_HighContrastChange(object sender, _DSftTreeEvents_HighContrastChangeEvent e) {
            if (initialized)
                UpdateColors();
        }
    }
}
