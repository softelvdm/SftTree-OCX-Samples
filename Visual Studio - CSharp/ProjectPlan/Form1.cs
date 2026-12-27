// SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

using Softelvdm.OLEConvert;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

using AxSftTreeLib80;
using SftTreeLib80;

namespace ProjectPlan
{
    public class Form1 : System.Windows.Forms.Form
    {
        private AxSftTreeLib80.AxSftTree axSftTree1;
        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Button buttonNew;
        private System.Windows.Forms.Button buttonDelete;
        private System.Windows.Forms.Button buttonExpandAll;
        private System.Windows.Forms.Button buttonCollapseAll;
        private System.Windows.Forms.Button buttonClose;
        private System.Windows.Forms.TextBox textValue;
        private System.Windows.Forms.ComboBox comboOwner;
        private System.Windows.Forms.DateTimePicker dateStart;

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
            this.labelHelp = new System.Windows.Forms.Label();
            this.labelStatus = new System.Windows.Forms.Label();
            this.buttonNew = new System.Windows.Forms.Button();
            this.buttonDelete = new System.Windows.Forms.Button();
            this.buttonExpandAll = new System.Windows.Forms.Button();
            this.buttonCollapseAll = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            this.textValue = new System.Windows.Forms.TextBox();
            this.comboOwner = new System.Windows.Forms.ComboBox();
            this.dateStart = new System.Windows.Forms.DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)(this.axSftTree1)).BeginInit();
            this.SuspendLayout();
            //
            // axSftTree1
            //
            this.axSftTree1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.axSftTree1.Location = new System.Drawing.Point(12, 12);
            this.axSftTree1.Name = "axSftTree1";
            this.axSftTree1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftTree1.OcxState")));
            this.axSftTree1.Size = new System.Drawing.Size(856, 452);
            this.axSftTree1.TabIndex = 0;
            this.axSftTree1.ItemClick += new AxSftTreeLib80._DSftTreeEvents_ItemClickEventHandler(this.axSftTree1_ItemClick);
            this.axSftTree1.ItemClickAgain += new AxSftTreeLib80._DSftTreeEvents_ItemClickAgainEventHandler(this.axSftTree1_ItemClickAgain);
            this.axSftTree1.ItemDblClick += new AxSftTreeLib80._DSftTreeEvents_ItemDblClickEventHandler(this.axSftTree1_ItemDblClick);
            this.axSftTree1.KeyDownEvent += new AxSftTreeLib80._DSftTreeEvents_KeyDownEventHandler(this.axSftTree1_KeyDownEvent);
            this.axSftTree1.AutoDragging += new AxSftTreeLib80._DSftTreeEvents_AutoDraggingEventHandler(this.axSftTree1_AutoDragging);
            this.axSftTree1.AutoEndDragging += new AxSftTreeLib80._DSftTreeEvents_AutoEndDraggingEventHandler(this.axSftTree1_AutoEndDragging);
            this.axSftTree1.EditAllowed += new AxSftTreeLib80._DSftTreeEvents_EditAllowedEventHandler(this.axSftTree1_EditAllowed);
            this.axSftTree1.EditInitializing += new AxSftTreeLib80._DSftTreeEvents_EditInitializingEventHandler(this.axSftTree1_EditInitializing);
            this.axSftTree1.EditNavigating += new AxSftTreeLib80._DSftTreeEvents_EditNavigatingEventHandler(this.axSftTree1_EditNavigating);
            this.axSftTree1.EditValidate += new AxSftTreeLib80._DSftTreeEvents_EditValidateEventHandler(this.axSftTree1_EditValidate);
            this.axSftTree1.EditEnding += new AxSftTreeLib80._DSftTreeEvents_EditEndingEventHandler(this.axSftTree1_EditEnding);
            this.axSftTree1.EditEnded += new AxSftTreeLib80._DSftTreeEvents_EditEndedEventHandler(this.axSftTree1_EditEnded);
            this.axSftTree1.DarkModeChange += new AxSftTreeLib80._DSftTreeEvents_DarkModeChangeEventHandler(this.axSftTree1_DarkModeChange);
            this.axSftTree1.HighContrastChange += new AxSftTreeLib80._DSftTreeEvents_HighContrastChangeEventHandler(this.axSftTree1_HighContrastChange);
            //
            // labelHelp
            //
            this.labelHelp.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHelp.Location = new System.Drawing.Point(12, 474);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(856, 40);
            this.labelHelp.TabIndex = 1;
            this.labelHelp.Text = "";
            //
            // labelStatus
            //
            this.labelStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.labelStatus.Location = new System.Drawing.Point(12, 528);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(384, 13);
            this.labelStatus.TabIndex = 2;
            this.labelStatus.Text = "";
            this.labelStatus.UseMnemonic = false;
            this.labelStatus.AutoEllipsis = true;
            //
            // buttonNew
            //
            this.buttonNew.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonNew.Location = new System.Drawing.Point(404, 522);
            this.buttonNew.Name = "buttonNew";
            this.buttonNew.Size = new System.Drawing.Size(88, 25);
            this.buttonNew.TabIndex = 3;
            this.buttonNew.Text = "&New Task";
            this.buttonNew.UseVisualStyleBackColor = true;
            this.buttonNew.Click += new System.EventHandler(this.buttonNew_Click);
            //
            // buttonDelete
            //
            this.buttonDelete.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonDelete.Location = new System.Drawing.Point(498, 522);
            this.buttonDelete.Name = "buttonDelete";
            this.buttonDelete.Size = new System.Drawing.Size(88, 25);
            this.buttonDelete.TabIndex = 4;
            this.buttonDelete.Text = "&Delete";
            this.buttonDelete.UseVisualStyleBackColor = true;
            this.buttonDelete.Click += new System.EventHandler(this.buttonDelete_Click);
            //
            // buttonExpandAll
            //
            this.buttonExpandAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonExpandAll.Location = new System.Drawing.Point(592, 522);
            this.buttonExpandAll.Name = "buttonExpandAll";
            this.buttonExpandAll.Size = new System.Drawing.Size(88, 25);
            this.buttonExpandAll.TabIndex = 5;
            this.buttonExpandAll.Text = "&Expand All";
            this.buttonExpandAll.UseVisualStyleBackColor = true;
            this.buttonExpandAll.Click += new System.EventHandler(this.buttonExpandAll_Click);
            //
            // buttonCollapseAll
            //
            this.buttonCollapseAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCollapseAll.Location = new System.Drawing.Point(686, 522);
            this.buttonCollapseAll.Name = "buttonCollapseAll";
            this.buttonCollapseAll.Size = new System.Drawing.Size(88, 25);
            this.buttonCollapseAll.TabIndex = 6;
            this.buttonCollapseAll.Text = "&Collapse All";
            this.buttonCollapseAll.UseVisualStyleBackColor = true;
            this.buttonCollapseAll.Click += new System.EventHandler(this.buttonCollapseAll_Click);
            //
            // buttonClose
            //
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.Location = new System.Drawing.Point(780, 522);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(88, 25);
            this.buttonClose.TabIndex = 7;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            //
            // textValue
            //
            this.textValue.Location = new System.Drawing.Point(20, 440);
            this.textValue.Name = "textValue";
            this.textValue.Size = new System.Drawing.Size(100, 20);
            this.textValue.TabIndex = 8;
            this.textValue.Visible = false;
            //
            // comboOwner
            //
            this.comboOwner.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboOwner.FormattingEnabled = true;
            this.comboOwner.Location = new System.Drawing.Point(130, 440);
            this.comboOwner.Name = "comboOwner";
            this.comboOwner.Size = new System.Drawing.Size(100, 21);
            this.comboOwner.TabIndex = 9;
            this.comboOwner.Visible = false;
            //
            // dateStart
            //
            this.dateStart.Location = new System.Drawing.Point(240, 440);
            this.dateStart.Name = "dateStart";
            this.dateStart.Size = new System.Drawing.Size(100, 20);
            this.dateStart.TabIndex = 10;
            this.dateStart.Visible = false;
            this.dateStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(880, 559);
            this.Controls.Add(this.axSftTree1);
            this.Controls.Add(this.labelHelp);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.buttonNew);
            this.Controls.Add(this.buttonDelete);
            this.Controls.Add(this.buttonExpandAll);
            this.Controls.Add(this.buttonCollapseAll);
            this.Controls.Add(this.buttonClose);
            this.Controls.Add(this.textValue);
            this.Controls.Add(this.comboOwner);
            this.Controls.Add(this.dateStart);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftTree/OCX - Project Plan";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.Form1_FormClosed);
            ((System.ComponentModel.ISupportInitialize)(this.axSftTree1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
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

        private const int ColTask = 0, ColOwner = 1, ColStart = 2, ColDays = 3, ColFinish = 4, ColDone = 5, ColCount = 6;
        private const int LevelProject = 0, LevelPhase = 1, LevelTask = 2;

        private class PlanItem {
            public int Level;
            public string Name, Owner;
            public DateTime Start;
            public int Days;                // from the start to the finish
            public int Work;                // days of work, the sum of the tasks for a phase or project
            public int Done;                // percent
            public PlanItem(int lvl, string title, string who, int offset = 0, int length = 1, int percent = 0) {
                Level = lvl;
                Name = title;
                Owner = who;
                Start = DateTime.Today.AddDays(offset);
                Days = length;
                Work = length;
                Done = percent;
            }
        }

        private static readonly PlanItem[] samplePlan = {
            new PlanItem(0, "Contoso Website", "Anna Berg"),
            new PlanItem(1, "Planning", "Anna Berg"),
            new PlanItem(2, "Collect requirements", "Anna Berg", -21, 8, 100),
            new PlanItem(2, "Interview customers", "Marco Silva", -17, 7, 100),
            new PlanItem(2, "Approve budget", "Joan Keller", -10, 3, 100),
            new PlanItem(1, "Design", "Priya Nair"),
            new PlanItem(2, "Page layouts", "Priya Nair", -8, 7, 80),
            new PlanItem(2, "Icons and photos", "Priya Nair", -1, 8, 20),
            new PlanItem(2, "Accessibility review", "Li Wei", 7, 5),
            new PlanItem(1, "Development", "Marco Silva"),
            new PlanItem(2, "Product catalog", "Marco Silva", -4, 14, 35),
            new PlanItem(2, "Shopping cart", "Li Wei", 10, 12),
            new PlanItem(2, "Payment service", "Li Wei", 20, 9),
            new PlanItem(1, "Launch", "Joan Keller"),
            new PlanItem(2, "Load test", "Marco Silva", 29, 4),
            new PlanItem(2, "Announcement", "Joan Keller", 31, 3),
            new PlanItem(2, "Go live", "Anna Berg", 34, 1),
            new PlanItem(0, "Office Move", "Joan Keller"),
            new PlanItem(1, "Preparation", "Joan Keller"),
            new PlanItem(2, "Compare quotes", "Joan Keller", -6, 5, 100),
            new PlanItem(2, "Sign contract", "Joan Keller", -1, 3, 50),
            new PlanItem(1, "Moving", "Anna Berg"),
            new PlanItem(2, "Pack", "Anna Berg", 15, 4),
            new PlanItem(2, "Move", "Marco Silva", 19, 2),
        };

        private static readonly string[] owners = { "Anna Berg", "Joan Keller", "Li Wei", "Marco Silva", "Priya Nair" };
        private static readonly Color[] ownerColors = {
            Color.FromArgb(40, 130, 220), Color.FromArgb(150, 90, 200), Color.FromArgb(30, 150, 140), Color.FromArgb(220, 120, 30),
            Color.FromArgb(205, 70, 120),
        };

        private List<PlanItem> plan = new List<PlanItem>();     // an item's Data property is the index of its entry
        private int editColumn = ColTask;                       // the column clicked last, F2 edits it
        private Control editor;                                 // the control that edits a cell
        private bool changed;                                   // the phases and projects need new values
        private uint defaultColor;                              // the control's own text color
        private Icon[] icons = new Icon[0];                     // expandable, expanded and leaf items
        private stdole.IFontDisp boldFont;                      // projects and phases

        private static uint Ole(Color color) { return (uint)ColorTranslator.ToOle(color); }

        private PlanItem DataOf(int index) { return plan[axSftTree1.get_Item(index).Data]; }

        private static DateTime FinishOf(PlanItem data) { return data.Start.AddDays(data.Days - 1); }

        // ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and sizes
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified) {
            base.ScaleControl(factor, specified);
            foreach (Control c in Controls)
                if (c is AxHost)
                    c.SetBounds((int)Math.Round(c.Left * factor.Width), (int)Math.Round(c.Top * factor.Height), (int)Math.Round(c.Width * factor.Width), (int)Math.Round(c.Height * factor.Height));
        }

        private void Form1_Load(object sender, EventArgs e) {
            InitTree();
            comboOwner.Items.AddRange(owners);
            plan.AddRange(samplePlan);
            axSftTree1.BulkUpdate = true;
            for (int i = 0; i < plan.Count; ++i) {
                int index = axSftTree1.Items.Add(plan[i].Name);
                axSftTree1.get_Item(index).Level = (short)plan[i].Level;
                axSftTree1.get_Item(index).Data = i;
            }
            axSftTree1.BulkUpdate = false;
            axSftTree1.RowHeaders.Appearance = SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeTextCnt1;
            axSftTree1.RowHeaders.MakeOptimal();
            UpdatePlan();
            SelectItem(0);
            labelHelp.Text = "Press F2, or click a cell of the selected item again, to change it. Tab, Shift+Tab, Up and Down go on to another cell, " +
                "Enter ends editing and Escape keeps the old value. Drag a task to another position or phase, press Insert to add a task and Delete " +
                "to remove an item. Phases and projects show the dates and the progress of their tasks.";
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e) {
            foreach (Icon icon in icons)
                icon.Dispose();
        }

        private void InitTree() {
            string[] titles = { "Task", "Owner", "Start", "Days", "Finish", "Done" };
            int[] widths = { 220, 120, 100, 55, 90, 110 };

            // pixel values, such as column widths, are for 96 DPI
            axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch;
            axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto;
            axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto;

            axSftTree1.ColumnsObj.Count = ColCount;
            for (short col = 0; col < ColCount; ++col) {
                axSftTree1.get_Column(col).WidthPix = widths[col];
                axSftTree1.get_Column(col).MinWidthPix = 40;
                axSftTree1.get_Header(col).Text = titles[col];
                if (col >= ColStart) {
                    axSftTree1.get_Column(col).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight;
                    axSftTree1.get_Header(col).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight;
                    axSftTree1.get_Footer(col).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight;
                }
            }
            axSftTree1.ColumnsObj.OpenEnded = false;
            axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne;
            axSftTree1.Footers.Appearance = axSftTree1.Headers.Appearance;

            // clicks on the expand/collapse buttons and the arrow keys expand and collapse the items
            axSftTree1.AutoRespond = true;
            axSftTree1.ButtonStyle = SftTreeButtonStyleConstants.buttonsSftTreeAll;
            axSftTree1.ButtonAppearance = SftTreeButtonAppearanceConstants.buttonsSftTreeAutoThemeVista;
            axSftTree1.ShowTruncated = true;
            axSftTree1.Items.TreeLineStyle = SftTreeTreeLineStyleConstants.treeSftTreeAutomatic0;
            axSftTree1.Items.GridStyle = SftTreeGridStyleConstants.gridSftTreeHorz;
            axSftTree1.Items.SelectStyle = SftTreeSelectStyleConstants.selectSftTreeAll;
            axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll;
            // items are dragged once the mouse moves with the button down, a line shows where they go
            axSftTree1.DragMethod = SftTreeDragMethodConstants.dragSftTreeAuto;
            axSftTree1.DragType = SftTreeDragTypeConstants.dragSftTreeBmpPixImm;
            axSftTree1.Items.DropHighlightStyle = SftTreeDropHighlightStyleConstants.dropSftTreeBetween;
            axSftTree1.Items.AutoExpandDragDrop = true;
            defaultColor = axSftTree1.get_Column(ColFinish).ForeColor;

            int size = ForDpi(16);
            icons = new Icon[] { StockIcon.Load(StockIcon.Folder, size), StockIcon.Load(StockIcon.FolderOpen, size), StockIcon.Load(StockIcon.Document, size) };
            SftPictureObject[] pictures = { axSftTree1.Items.ItemImageExpandable, axSftTree1.Items.ItemImageExpanded, axSftTree1.Items.ItemImageLeaf };
            for (int i = 0; i < 3; ++i) {
                pictures[i].IconHandle = (int)icons[i].Handle;
            }
            boldFont = OLECvt.ToIFontDisp(new Font(axSftTree1.Font, FontStyle.Bold));
        }

        // Pictures are loaded in the size needed at the DPI of the screen.
        private int ForDpi(int pixels) { return pixels * axSftTree1.DPI / 96; }

        private void SelectItem(int index) {
            axSftTree1.Items.Current = index;
            axSftTree1.get_Item(index).Selected = true;
            axSftTree1.get_Item(index).MakeVisible();
        }

        // Shows an entry of the plan in its item.
        private void ShowItem(int index) {
            PlanItem data = DataOf(index);
            SftTreeItem item = axSftTree1.get_Item(index);
            bool parent = item.DependentCount > 0;
            bool late = data.Done < 100 && FinishOf(data) < DateTime.Today;
            bool dark = axSftTree1.DarkModeActive;

            item.get_Cell(ColTask).Text = data.Name;
            SftTreeCell cell = item.get_Cell(ColOwner);
            cell.Text = data.Owner;
            cell.Image.Width = ForDpi(10);
            cell.Image.Height = ForDpi(10);
            uint sample = Ole(ownerColors[Array.IndexOf(owners, data.Owner)]);
            cell.Image.SetColorSample(sample, sample);
            item.get_Cell(ColStart).Text = data.Start.ToShortDateString();
            item.get_Cell(ColDays).Text = data.Days.ToString();

            // colors set by the application are used as given in dark mode too, so there is one for each mode
            cell = item.get_Cell(ColFinish);
            cell.Text = FinishOf(data).ToShortDateString();
            cell.ForeColor = defaultColor;
            if (late && !axSftTree1.HighContrastActive)
                cell.ForeColor = Ole(dark ? Color.FromArgb(255, 135, 125) : Color.FromArgb(190, 35, 35));
            cell = item.get_Cell(ColDone);
            cell.Text = data.Done + "%";
            cell.ProgressMax = 100;
            cell.ProgressValue = data.Done;
            if (parent)
                cell.ProgressColor = Ole(dark ? Color.FromArgb(28, 92, 44) : Color.FromArgb(195, 232, 203));
            else
                cell.ProgressColor = Ole(dark ? Color.FromArgb(24, 78, 130) : Color.FromArgb(185, 217, 249));
            cell.ProgressColorEnd = cell.ProgressColor;
            for (short col = 0; col < ColCount; ++col)
                item.get_Cell(col).Font = parent ? boldFont : null;
        }

        // Calculates phases and projects from their tasks, from the last item to the first, so dependents come before their parents.
        private void UpdatePlan() {
            int tasks = 0, work = 0, done = 0;
            DateTime finish = DateTime.Today;

            changed = false;
            axSftTree1.BulkUpdate = true;
            for (int index = axSftTree1.Items.Count - 1; index >= 0; --index) {
                PlanItem data = DataOf(index);
                int child = axSftTree1.get_Item(index).FirstDependent;
                if (child >= 0) {
                    DateTime first = DateTime.MaxValue, last = DateTime.MinValue;
                    int sum = 0;
                    data.Work = 0;
                    while (child >= 0) {
                        PlanItem task = DataOf(child);
                        if (task.Start < first)
                            first = task.Start;
                        if (FinishOf(task) > last)
                            last = FinishOf(task);
                        data.Work += task.Work;
                        sum += task.Work * task.Done;
                        child = axSftTree1.get_Item(child).NextSibling;
                    }
                    data.Start = first;
                    data.Days = (last - first).Days + 1;
                    data.Done = sum / data.Work;
                } else {
                    ++tasks;
                    data.Work = data.Days;
                    work += data.Work;
                    done += data.Work * data.Done;
                    if (FinishOf(data) > finish)
                        finish = FinishOf(data);
                }
                ShowItem(index);
            }
            axSftTree1.get_Footer(ColTask).Text = tasks + " tasks";
            axSftTree1.get_Footer(ColDays).Text = work.ToString();
            axSftTree1.get_Footer(ColFinish).Text = finish.ToShortDateString();
            axSftTree1.get_Footer(ColDone).Text = work > 0 ? done / work + "%" : "";
            axSftTree1.BulkUpdate = false;
        }

        // Adds a task after the current one, or at the end of the current phase or project.
        private void NewTask() {
            if (!axSftTree1.EndEdit(true))
                return;                         // the value that is being edited isn't valid
            int index = axSftTree1.Items.Current;
            int level = LevelProject;
            string owner = owners[0];
            if (index >= 0) {
                PlanItem data = DataOf(index);
                level = data.Level == LevelProject && axSftTree1.get_Item(index).DependentCount == 0 ? LevelPhase : LevelTask;
                owner = data.Owner;
                if (data.Level != LevelTask)
                    index += axSftTree1.get_Item(index).DependentAllCount;
            }
            plan.Add(new PlanItem(level, level == LevelProject ? "New project" : level == LevelPhase ? "New phase" : "New task", owner));
            axSftTree1.Items.Insert(index + 1, "");
            axSftTree1.get_Item(index + 1).Level = (short)level;
            axSftTree1.get_Item(index + 1).Data = plan.Count - 1;
            UpdatePlan();
            SelectItem(index + 1);
            EditCell(index + 1, ColTask);
        }

        private void DeleteItem() {
            axSftTree1.EndEdit(false);
            int index = axSftTree1.Items.Current;
            if (index < 0)
                return;
            axSftTree1.get_Item(index).DeleteDependents();
            axSftTree1.Items.Remove(index);
            UpdatePlan();
            if (axSftTree1.Items.Count > 0)
                SelectItem(Math.Min(index, axSftTree1.Items.Count - 1));
        }

        // Shows a message for a value that can't be used. Screen readers get it too.
        private void ShowMessage(string text) {
            labelStatus.Text = text;
            if (text.Length > 0)
                axSftTree1.Announce(text, SftTreeAnnounceConstants.announceSftTreeError, true);
        }

        private static int NumberOf(string text) {
            int number;
            return int.TryParse(text.Trim(' ', '%'), out number) ? number : -1;
        }

        private void EditCell(int index, int col) {
            if (index >= 0)
                axSftTree1.get_Cell(index, (short)col).Edit(0, null);
        }

        // Phases and projects get their dates and their progress from their tasks.
        private void axSftTree1_EditAllowed(object sender, _DSftTreeEvents_EditAllowedEvent e) {
            bool parent = axSftTree1.get_Item(e.itemIndex).DependentCount > 0;
            e.allowed = e.colIndex == ColTask || e.colIndex == ColOwner || (!parent && e.colIndex != ColFinish);
        }

        private void axSftTree1_EditInitializing(object sender, _DSftTreeEvents_EditInitializingEvent e) {
            if (changed)
                UpdatePlan();                   // after the cell that was edited before
            SelectItem(e.editIndex);
            editColumn = e.editCol;
            PlanItem data = DataOf(e.editIndex);
            switch (e.editCol) {
            case ColOwner:
                comboOwner.SelectedItem = data.Owner;
                editor = comboOwner;
                break;
            case ColStart:
                dateStart.Value = data.Start;
                editor = dateStart;
                break;
            default:
                textValue.Width = e.widthPix;
                if (e.editCol == ColTask)
                    textValue.Text = data.Name;
                else
                    textValue.Text = e.editCol == ColDays ? data.Days.ToString() : data.Done.ToString();
                textValue.SelectAll();
                editor = textValue;
                break;
            }
            // the control is centered on the cell
            e.topPix += (e.heightPix - editor.Height) / 2;
            e.heightPix = editor.Height;
            e.window = (int)editor.Handle;

            // the keys that EditNavigating handles, Escape always ends editing
            SftTreeCellEditInterceptStyleConstants key = SftTreeCellEditInterceptStyleConstants.cellEditInterceptSftTreeChar;
            axSftTree1.CellEditIntercept((int)Keys.Enter, key);
            axSftTree1.CellEditIntercept((int)Keys.Tab, key | SftTreeCellEditInterceptStyleConstants.cellEditInterceptSftTreeShiftChar);
            if (editor == textValue) {
                axSftTree1.CellEditIntercept((int)Keys.Up, key);
                axSftTree1.CellEditIntercept((int)Keys.Down, key);
            }
        }

        private void axSftTree1_EditNavigating(object sender, _DSftTreeEvents_EditNavigatingEvent e) {
            if (e.key == (int)Keys.Enter)
                axSftTree1.EndEdit(true);
            else
                axSftTree1.EditNavigate(e.key, e.shift);
        }

        private void axSftTree1_EditValidate(object sender, _DSftTreeEvents_EditValidateEvent e) {
            string message = "";
            int number = NumberOf(textValue.Text);
            if (e.editCol == ColTask && textValue.Text.Trim().Length == 0)
                message = "Enter a name for the task.";
            else if (e.editCol == ColDays && (number < 1 || number > 999))
                message = "Enter a number of days from 1 to 999.";
            else if (e.editCol == ColDone && (number < 0 || number > 100))
                message = "Enter a percentage from 0 to 100.";
            ShowMessage(message);
            e.inputValid = message.Length == 0;
        }

        private void axSftTree1_EditEnding(object sender, _DSftTreeEvents_EditEndingEvent e) {
            if (e.saveInput) {
                PlanItem data = DataOf(e.editIndex);
                switch (e.editCol) {
                case ColTask:
                    data.Name = textValue.Text.Trim();
                    break;
                case ColOwner:
                    data.Owner = comboOwner.Text;
                    break;
                case ColStart:
                    data.Start = dateStart.Value.Date;
                    break;
                case ColDays:
                    data.Days = NumberOf(textValue.Text);
                    break;
                case ColDone:
                    data.Done = NumberOf(textValue.Text);
                    break;
                }
                ShowItem(e.editIndex);
                changed = true;
            } else
                ShowMessage("");
            editor.Visible = false;
        }

        // This event does not occur when editing goes on with another cell.
        private void axSftTree1_EditEnded(object sender, _DSftTreeEvents_EditEndedEvent e) {
            if (changed)
                UpdatePlan();
        }

        private void axSftTree1_ItemClick(object sender, _DSftTreeEvents_ItemClickEvent e) {
            if (e.itemIndex >= 0 && e.colIndex >= 0)
                editColumn = e.colIndex;
        }

        private void axSftTree1_ItemClickAgain(object sender, _DSftTreeEvents_ItemClickAgainEvent e) {
            EditCell(e.itemIndex, e.colIndex);
        }

        private void axSftTree1_ItemDblClick(object sender, _DSftTreeEvents_ItemDblClickEvent e) {
            if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeColumnRes)
                axSftTree1.get_Column(e.colIndex).MakeOptimal();
        }

        private void axSftTree1_KeyDownEvent(object sender, _DSftTreeEvents_KeyDownEvent e) {
            if (e.keyCode == (short)Keys.F2)
                EditCell(axSftTree1.Items.Current, editColumn);
            else if (e.keyCode == (short)Keys.Insert)
                NewTask();
            else if (e.keyCode == (short)Keys.Delete)
                DeleteItem();
            else
                return;
            e.keyCode = 0;                      // handled
        }

        // A task is dropped in front of the item at this index. It stays a task, so it needs a phase or another task above it.
        private bool CanDrop(int index) {
            if (index <= 0 || DataOf(axSftTree1.Items.Current).Level != LevelTask)
                return false;
            return DataOf(index - 1).Level != LevelProject;
        }

        private void axSftTree1_AutoDragging(object sender, _DSftTreeEvents_AutoDraggingEvent e) {
            e.allowed = CanDrop(e.itemIndex);
        }

        private void axSftTree1_AutoEndDragging(object sender, _DSftTreeEvents_AutoEndDraggingEvent e) {
            int index = axSftTree1.Items.Current;
            if (!e.allowed || e.itemIndex == index || e.itemIndex == index + 1)
                return;
            axSftTree1.Items.Move(index, 1, e.itemIndex);
            UpdatePlan();
            SelectItem(e.itemIndex > index ? e.itemIndex - 1 : e.itemIndex);
        }

        // Windows switched between light and dark mode
        private void axSftTree1_DarkModeChange(object sender, _DSftTreeEvents_DarkModeChangeEvent e) {
            UpdatePlan();
        }

        private void axSftTree1_HighContrastChange(object sender, _DSftTreeEvents_HighContrastChangeEvent e) {
            UpdatePlan();
        }

        private void buttonNew_Click(object sender, EventArgs e) {
            axSftTree1.Focus();
            NewTask();
        }

        private void buttonDelete_Click(object sender, EventArgs e) {
            DeleteItem();
            axSftTree1.Focus();
        }

        private void buttonExpandAll_Click(object sender, EventArgs e) {
            axSftTree1.Items.Expand(false, true);
        }

        private void buttonCollapseAll_Click(object sender, EventArgs e) {
            axSftTree1.Items.Collapse(false);
        }

        private void buttonClose_Click(object sender, EventArgs e) {
            Close();
        }
    }
}
