// SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

using System;
using System.Drawing;
using System.Windows.Forms;

using AxSftTreeLib80;
using SftTreeLib80;

namespace EventViewer
{
    public class Form1 : System.Windows.Forms.Form
    {
        private AxSftTreeLib80.AxSftTree axSftTree1;
        private System.Windows.Forms.TextBox textName;
        private System.Windows.Forms.Label labelHelp;
        private System.Windows.Forms.CheckBox checkMouseMove;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.ListView listEvents;
        private System.Windows.Forms.ColumnHeader columnEvent;
        private System.Windows.Forms.ColumnHeader columnData;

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
            this.textName = new System.Windows.Forms.TextBox();
            this.labelHelp = new System.Windows.Forms.Label();
            this.checkMouseMove = new System.Windows.Forms.CheckBox();
            this.buttonClear = new System.Windows.Forms.Button();
            this.listEvents = new System.Windows.Forms.ListView();
            this.columnEvent = new System.Windows.Forms.ColumnHeader();
            this.columnData = new System.Windows.Forms.ColumnHeader();
            ((System.ComponentModel.ISupportInitialize)(this.axSftTree1)).BeginInit();
            this.SuspendLayout();
            //
            // axSftTree1
            //
            this.axSftTree1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.axSftTree1.Location = new System.Drawing.Point(12, 12);
            this.axSftTree1.Name = "axSftTree1";
            this.axSftTree1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftTree1.OcxState")));
            this.axSftTree1.Size = new System.Drawing.Size(530, 236);
            this.axSftTree1.TabIndex = 0;
            this.axSftTree1.FocusIn += new System.EventHandler(this.axSftTree1_FocusIn);
            this.axSftTree1.FocusOut += new System.EventHandler(this.axSftTree1_FocusOut);
            this.axSftTree1.CaretChange += new AxSftTreeLib80._DSftTreeEvents_CaretChangeEventHandler(this.axSftTree1_CaretChange);
            this.axSftTree1.SelectionChange += new System.EventHandler(this.axSftTree1_SelectionChange);
            this.axSftTree1.TopChange += new AxSftTreeLib80._DSftTreeEvents_TopChangeEventHandler(this.axSftTree1_TopChange);
            this.axSftTree1.OffsetChange += new AxSftTreeLib80._DSftTreeEvents_OffsetChangeEventHandler(this.axSftTree1_OffsetChange);
            this.axSftTree1.ItemClick += new AxSftTreeLib80._DSftTreeEvents_ItemClickEventHandler(this.axSftTree1_ItemClick);
            this.axSftTree1.ItemDblClick += new AxSftTreeLib80._DSftTreeEvents_ItemDblClickEventHandler(this.axSftTree1_ItemDblClick);
            this.axSftTree1.ItemClickAgain += new AxSftTreeLib80._DSftTreeEvents_ItemClickAgainEventHandler(this.axSftTree1_ItemClickAgain);
            this.axSftTree1.ItemExpanded += new AxSftTreeLib80._DSftTreeEvents_ItemExpandedEventHandler(this.axSftTree1_ItemExpanded);
            this.axSftTree1.ItemCollapsed += new AxSftTreeLib80._DSftTreeEvents_ItemCollapsedEventHandler(this.axSftTree1_ItemCollapsed);
            this.axSftTree1.FlybyHighlightEvent += new AxSftTreeLib80._DSftTreeEvents_FlybyHighlightEventHandler(this.axSftTree1_FlybyHighlightEvent);
            this.axSftTree1.EditAllowed += new AxSftTreeLib80._DSftTreeEvents_EditAllowedEventHandler(this.axSftTree1_EditAllowed);
            this.axSftTree1.EditInitializing += new AxSftTreeLib80._DSftTreeEvents_EditInitializingEventHandler(this.axSftTree1_EditInitializing);
            this.axSftTree1.EditInitialized += new AxSftTreeLib80._DSftTreeEvents_EditInitializedEventHandler(this.axSftTree1_EditInitialized);
            this.axSftTree1.EditNavigating += new AxSftTreeLib80._DSftTreeEvents_EditNavigatingEventHandler(this.axSftTree1_EditNavigating);
            this.axSftTree1.EditValidate += new AxSftTreeLib80._DSftTreeEvents_EditValidateEventHandler(this.axSftTree1_EditValidate);
            this.axSftTree1.EditEnding += new AxSftTreeLib80._DSftTreeEvents_EditEndingEventHandler(this.axSftTree1_EditEnding);
            this.axSftTree1.EditEnded += new AxSftTreeLib80._DSftTreeEvents_EditEndedEventHandler(this.axSftTree1_EditEnded);
            this.axSftTree1.AutoDragging += new AxSftTreeLib80._DSftTreeEvents_AutoDraggingEventHandler(this.axSftTree1_AutoDragging);
            this.axSftTree1.AutoEndDragging += new AxSftTreeLib80._DSftTreeEvents_AutoEndDraggingEventHandler(this.axSftTree1_AutoEndDragging);
            this.axSftTree1.AutoCancelDragging += new System.EventHandler(this.axSftTree1_AutoCancelDragging);
            this.axSftTree1.ColumnSizeStarted += new System.EventHandler(this.axSftTree1_ColumnSizeStarted);
            this.axSftTree1.ColumnSize += new System.EventHandler(this.axSftTree1_ColumnSize);
            this.axSftTree1.ColumnSizeEnded += new System.EventHandler(this.axSftTree1_ColumnSizeEnded);
            this.axSftTree1.ColumnsReordered += new System.EventHandler(this.axSftTree1_ColumnsReordered);
            this.axSftTree1.KeyDownEvent += new AxSftTreeLib80._DSftTreeEvents_KeyDownEventHandler(this.axSftTree1_KeyDownEvent);
            this.axSftTree1.KeyPressEvent += new AxSftTreeLib80._DSftTreeEvents_KeyPressEventHandler(this.axSftTree1_KeyPressEvent);
            this.axSftTree1.KeyUpEvent += new AxSftTreeLib80._DSftTreeEvents_KeyUpEventHandler(this.axSftTree1_KeyUpEvent);
            this.axSftTree1.MouseDownEvent += new AxSftTreeLib80._DSftTreeEvents_MouseDownEventHandler(this.axSftTree1_MouseDownEvent);
            this.axSftTree1.MouseUpEvent += new AxSftTreeLib80._DSftTreeEvents_MouseUpEventHandler(this.axSftTree1_MouseUpEvent);
            this.axSftTree1.MouseMoveEvent += new AxSftTreeLib80._DSftTreeEvents_MouseMoveEventHandler(this.axSftTree1_MouseMoveEvent);
            this.axSftTree1.MouseEnterControl += new System.EventHandler(this.axSftTree1_MouseEnterControl);
            this.axSftTree1.MouseLeaveControl += new System.EventHandler(this.axSftTree1_MouseLeaveControl);
            this.axSftTree1.ContextMenuEvent += new AxSftTreeLib80._DSftTreeEvents_ContextMenuEventHandler(this.axSftTree1_ContextMenuEvent);
            this.axSftTree1.ToolTipCell += new AxSftTreeLib80._DSftTreeEvents_ToolTipCellEventHandler(this.axSftTree1_ToolTipCell);
            this.axSftTree1.ToolTipVScroll += new AxSftTreeLib80._DSftTreeEvents_ToolTipVScrollEventHandler(this.axSftTree1_ToolTipVScroll);
            this.axSftTree1.DarkModeChange += new AxSftTreeLib80._DSftTreeEvents_DarkModeChangeEventHandler(this.axSftTree1_DarkModeChange);
            this.axSftTree1.HighContrastChange += new AxSftTreeLib80._DSftTreeEvents_HighContrastChangeEventHandler(this.axSftTree1_HighContrastChange);
            this.axSftTree1.DPIChanged += new AxSftTreeLib80._DSftTreeEvents_DPIChangedEventHandler(this.axSftTree1_DPIChanged);
            //
            // textName
            //
            this.textName.Location = new System.Drawing.Point(558, 223);
            this.textName.Name = "textName";
            this.textName.Size = new System.Drawing.Size(100, 20);
            this.textName.TabIndex = 1;
            this.textName.Visible = false;
            //
            // labelHelp
            //
            this.labelHelp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelHelp.Location = new System.Drawing.Point(558, 12);
            this.labelHelp.Name = "labelHelp";
            this.labelHelp.Size = new System.Drawing.Size(230, 180);
            this.labelHelp.TabIndex = 2;
            this.labelHelp.Text = "";
            //
            // checkMouseMove
            //
            this.checkMouseMove.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkMouseMove.Location = new System.Drawing.Point(558, 198);
            this.checkMouseMove.Name = "checkMouseMove";
            this.checkMouseMove.Size = new System.Drawing.Size(200, 17);
            this.checkMouseMove.TabIndex = 3;
            this.checkMouseMove.Text = "Log &mouse movement";
            this.checkMouseMove.UseVisualStyleBackColor = true;
            //
            // buttonClear
            //
            this.buttonClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClear.Location = new System.Drawing.Point(558, 223);
            this.buttonClear.Name = "buttonClear";
            this.buttonClear.Size = new System.Drawing.Size(92, 25);
            this.buttonClear.TabIndex = 4;
            this.buttonClear.Text = "&Clear Events";
            this.buttonClear.UseVisualStyleBackColor = true;
            this.buttonClear.Click += new System.EventHandler(this.buttonClear_Click);
            //
            // listEvents
            //
            this.listEvents.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.listEvents.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {this.columnEvent, this.columnData});
            this.listEvents.FullRowSelect = true;
            this.listEvents.HideSelection = false;
            this.listEvents.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.listEvents.Location = new System.Drawing.Point(12, 260);
            this.listEvents.Name = "listEvents";
            this.listEvents.Size = new System.Drawing.Size(776, 300);
            this.listEvents.TabIndex = 5;
            this.listEvents.UseCompatibleStateImageBehavior = false;
            this.listEvents.View = System.Windows.Forms.View.Details;
            this.listEvents.Resize += new System.EventHandler(this.listEvents_Resize);
            //
            // columnEvent
            //
            this.columnEvent.Text = "Event";
            this.columnEvent.Width = 340;
            //
            // columnData
            //
            this.columnData.Text = "Event Data";
            this.columnData.Width = 415;
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 572);
            this.Controls.Add(this.axSftTree1);
            this.Controls.Add(this.textName);
            this.Controls.Add(this.labelHelp);
            this.Controls.Add(this.checkMouseMove);
            this.Controls.Add(this.buttonClear);
            this.Controls.Add(this.listEvents);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftTree/OCX - Event Viewer";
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

        private const int ColName = 0, ColModified = 1, ColSize = 2, ColShared = 3, ColCount = 4;
        private const int KindFile = 0, KindFolder = 1, KindLocked = 2;     // saved in the items' Data property

        private class Document {
            public int Level, Kind;
            public string Name, Modified, Size;
            public bool Shared;
            public Document(int lvl, int type, string title, string date, string length = "", bool share = false) {
                Level = lvl;
                Kind = type;
                Name = title;
                Modified = date;
                Size = length;
                Shared = share;
            }
        }

        private static readonly Document[] documents = {
            new Document(0, KindFolder, "Contracts", "Nov 30, 2026"),
            new Document(1, KindFile, "Contoso Services Agreement.docx", "Nov 30, 2026", "84 KB", true),
            new Document(1, KindFile, "Fabrikam License.pdf", "Jun 12, 2026", "212 KB"),
            new Document(0, KindFolder, "Invoices", "Dec 18, 2026"),
            new Document(1, KindFolder, "November", "Dec 1, 2026"),
            new Document(2, KindFile, "Invoice 10233.pdf", "Nov 9, 2026", "61 KB"),
            new Document(2, KindFile, "Invoice 10234.pdf", "Nov 24, 2026", "58 KB"),
            new Document(1, KindFolder, "December", "Dec 18, 2026"),
            new Document(2, KindFile, "Invoice 10235.pdf", "Dec 18, 2026", "63 KB", true),
            new Document(0, KindLocked, "Personnel (locked)", "Oct 5, 2026"),
            new Document(0, KindFolder, "Reports", "Dec 15, 2026"),
            new Document(1, KindFile, "Annual Report.docx", "Dec 15, 2026", "1,240 KB", true),
            new Document(1, KindFile, "Quarterly Results.xlsx", "Oct 14, 2026", "97 KB"),
        };

        private string lastEvent = "";              // the last event logged, so repeated events are collapsed
        private bool lastEventRepeated;
        private Icon[] icons = new Icon[3];         // one for each kind of item

        // ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and sizes
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified) {
            base.ScaleControl(factor, specified);
            foreach (Control c in Controls)
                if (c is AxHost)
                    c.SetBounds((int)Math.Round(c.Left * factor.Width), (int)Math.Round(c.Top * factor.Height), (int)Math.Round(c.Width * factor.Width), (int)Math.Round(c.Height * factor.Height));
        }

        private void Form1_Load(object sender, EventArgs e) {
            textName.MaxLength = 100;
            InitTree();
            SizeColumns();
            labelHelp.Text = "The tree control's events are listed below with their arguments.\n\n" +
                "- Expand and collapse folders.\n" +
                "- Drag files and folders into another folder. The locked folder refuses them.\n" +
                "- Press F2, or click the name of the selected item again, to change it. The characters \\ / : * ? are refused.\n" +
                "- Click a check box or press Space to share a file.\n" +
                "- Resize and reorder the columns.";
            ClearEvents();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e) {
            foreach (Icon icon in icons)
                icon.Dispose();
        }

        private void InitTree() {
            string[] titles = { "Name", "Modified", "Size", "Shared" };
            int[] widths = { 200, 90, 70, 60 };

            // pixel values, such as column widths, are for 96 DPI
            axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch;
            axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto;
            axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto;

            axSftTree1.ColumnsObj.Count = ColCount;
            for (short col = 0; col < ColCount; ++col) {
                axSftTree1.get_Column(col).WidthPix = widths[col];
                axSftTree1.get_Header(col).Text = titles[col];
            }
            axSftTree1.get_Column(ColSize).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Header(ColSize).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Column(ColShared).CellHAlign = SftTreeHAlignConstants.halignSftTreeCenter;
            axSftTree1.get_Header(ColShared).TextHAlign = SftTreeHAlignConstants.halignSftTreeCenter;
            axSftTree1.ColumnsObj.OpenEnded = false;
            axSftTree1.Headers.Reorderable = true;
            axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne;

            // clicks on the expand/collapse buttons and the arrow keys expand and collapse the items
            axSftTree1.AutoRespond = true;
            axSftTree1.ButtonStyle = SftTreeButtonStyleConstants.buttonsSftTreeAll;
            axSftTree1.ShowTruncated = true;
            axSftTree1.ButtonAppearance = SftTreeButtonAppearanceConstants.buttonsSftTreeAutoThemeVista;
            axSftTree1.Items.TreeLineStyle = SftTreeTreeLineStyleConstants.treeSftTreeAutomatic0;
            axSftTree1.Items.GridStyle = SftTreeGridStyleConstants.gridSftTreeHorz;
            axSftTree1.Items.SelectStyle = SftTreeSelectStyleConstants.selectSftTreeAll;
            axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll;
            axSftTree1.Items.FlybyHighlightStyle = SftTreeFlybyHighlightStyleConstants.flybySftTreeAllColumns;
            // items are dragged once the mouse moves with the button down
            axSftTree1.DragMethod = SftTreeDragMethodConstants.dragSftTreeAuto;
            axSftTree1.DragType = SftTreeDragTypeConstants.dragSftTreeBmpPixImm;
            axSftTree1.Items.DropHighlightStyle = SftTreeDropHighlightStyleConstants.dropSftTreeOnTop;
            axSftTree1.Items.AutoExpandDragDrop = true;
            // keys for what the mouse does on headers and check boxes
            axSftTree1.CommandKeys = (int)SftTreeCommandKeyConstants.keySftTreeAll;

            axSftTree1.BulkUpdate = true;
            foreach (Document document in documents) {
                int index = axSftTree1.Items.Add(document.Name);
                SftTreeItem item = axSftTree1.get_Item(index);
                item.Level = (short)document.Level;
                item.Data = document.Kind;
                item.get_Cell(ColModified).Text = document.Modified;
                item.get_Cell(ColSize).Text = document.Size;
                if (document.Kind == KindFile) {
                    SftPictureObject check = item.get_Cell(ColShared).Image;
                    check.Width = ForDpi(14);
                    check.Height = ForDpi(14);
                    check.Appearance = document.Shared ? SftPictureImageConstants.sftImageCheckboxYes : SftPictureImageConstants.sftImageCheckboxNo;
                }
            }
            SetItemIcons();
            axSftTree1.BulkUpdate = false;
            axSftTree1.Items.Current = 0;
            axSftTree1.get_Item(0).Selected = true;
        }

        // Pictures are loaded in the size needed at the DPI of the screen.
        private int ForDpi(int pixels) { return pixels * axSftTree1.DPI / 96; }

        private void SetItemIcons() {
            int[] ids = { StockIcon.Document, StockIcon.Folder, StockIcon.Lock };
            for (int i = 0; i < ids.Length; ++i)
                icons[i] = StockIcon.Load(ids[i], ForDpi(16));
            // an item's own picture is only shown if there are pictures for all items
            SetIcon(axSftTree1.Items.ItemImageExpandable, KindFolder);
            SetIcon(axSftTree1.Items.ItemImageExpanded, KindFolder);
            SetIcon(axSftTree1.Items.ItemImageLeaf, KindFile);
            for (int i = 0; i < axSftTree1.Items.Count; ++i)
                SetIcon(axSftTree1.get_Item(i).Image, KindOf(i));
        }

        private void SetIcon(SftPictureObject picture, int kind) {
            picture.IconHandle = (int)icons[kind].Handle;
        }

        private int KindOf(int index) {
            return axSftTree1.get_Item(index).Data;
        }

        private string ItemName(int index) {
            if (index < 0 || index >= axSftTree1.Items.Count)
                return "";
            return axSftTree1.get_Cell(index, ColName).Text;
        }

        private static bool IsNameValid(string text) {
            return text.Length > 0 && text.IndexOfAny(new char[] { '\\', '/', ':', '*', '?' }) < 0;
        }

        // Edits a name with the form's text box. The Edit... events show, check and save it.
        private void EditName(int index) {
            axSftTree1.get_Cell(index, ColName).Edit(0, null);
        }

        private void ToggleShared(int index) {
            if (KindOf(index) != KindFile)
                return;
            SftPictureObject check = axSftTree1.get_Cell(index, ColShared).Image;
            if (check.Appearance == SftPictureImageConstants.sftImageCheckboxYes)
                check.Appearance = SftPictureImageConstants.sftImageCheckboxNo;
            else
                check.Appearance = SftPictureImageConstants.sftImageCheckboxYes;
        }

        // Returns the folder the dragged item goes into if it's dropped on an item, or -1.
        private int DropFolder(int index) {
            int dragged = axSftTree1.Items.Current;
            if (index < 0 || KindOf(dragged) == KindLocked)
                return -1;
            if (KindOf(index) == KindFile)
                index = axSftTree1.get_Item(index).Parent;
            if (index < 0 || KindOf(index) == KindLocked)
                return -1;
            if (index >= dragged && index <= dragged + axSftTree1.get_Item(dragged).DependentAllCount)
                return -1;                      // a folder can't be moved into itself
            return index;
        }

        // Moves an item and its dependents to the end of a folder.
        private void MoveToFolder(int index, int folder) {
            SftTreeItem target = axSftTree1.get_Item(folder);
            int count = 1 + axSftTree1.get_Item(index).DependentAllCount;
            int levels = target.Level + 1 - axSftTree1.get_Item(index).Level;

            axSftTree1.BulkUpdate = true;
            target.Expand(true, false);
            int to = folder + 1 + target.DependentAllCount;
            axSftTree1.Items.Move(index, count, to);
            if (to > index)
                to -= count;
            for (int i = to; i < to + count; ++i)
                axSftTree1.get_Item(i).Level = (short)(axSftTree1.get_Item(i).Level + levels);
            axSftTree1.Items.Current = to;
            axSftTree1.get_Item(to).Selected = true;
            axSftTree1.BulkUpdate = false;
        }

        private void SizeColumns() {
            columnEvent.Width = listEvents.ClientSize.Width * 45 / 100;
            columnData.Width = listEvents.ClientSize.Width - columnEvent.Width;
        }

        private void listEvents_Resize(object sender, EventArgs e) {
            if (listEvents.IsHandleCreated)
                listEvents.BeginInvoke(new MethodInvoker(SizeColumns));    // once the list has its new size
        }

        private void AddEvent(string title, string data) {
            if (!listEvents.IsHandleCreated)
                return;                         // while the form is created
            if (lastEvent == title) {
                if (lastEventRepeated)
                    return;
                lastEventRepeated = true;
                data = "Additional " + title + " events ... now suppressed";
            } else {
                lastEvent = title;
                lastEventRepeated = false;
            }
            ListViewItem item = listEvents.Items.Add(title);
            item.SubItems.Add(data);
            listEvents.SelectedItems.Clear();
            item.Selected = true;
            item.EnsureVisible();
        }

        // Lists an event with its arguments, the item it is for and what this sample does about it.
        private void LogEvent(string name, string data = "", string item = "", string note = "") {
            string title = name;
            if (item.Length > 0)
                title += " (" + item + ")";
            if (note.Length > 0)
                title += " - " + note;
            AddEvent(title, data);
        }

        private void ClearEvents() {
            listEvents.Items.Clear();
            lastEvent = "";
            lastEventRepeated = false;
        }

        private void buttonClear_Click(object sender, EventArgs e) {
            ClearEvents();
        }

        // The events left out here are for virtual mode, sorting, OLE drag & drop and the built-in cell editing of earlier versions.

private void axSftTree1_FocusIn(object sender, EventArgs e) {
            LogEvent("FocusIn");
        }

        private void axSftTree1_FocusOut(object sender, EventArgs e) {
            LogEvent("FocusOut");
        }

        private void axSftTree1_CaretChange(object sender, _DSftTreeEvents_CaretChangeEvent e) {
            LogEvent("CaretChange", "ItemIndex=" + e.itemIndex, ItemName(e.itemIndex));
        }

        private void axSftTree1_SelectionChange(object sender, EventArgs e) {
            LogEvent("SelectionChange");
        }

        private void axSftTree1_TopChange(object sender, _DSftTreeEvents_TopChangeEvent e) {
            LogEvent("TopChange", "ItemIndex=" + e.itemIndex, ItemName(e.itemIndex));
        }

        private void axSftTree1_OffsetChange(object sender, _DSftTreeEvents_OffsetChangeEvent e) {
            LogEvent("OffsetChange", "Offset=" + e.offset);
        }

        private void axSftTree1_ItemClick(object sender, _DSftTreeEvents_ItemClickEvent e) {
            LogEvent("ItemClick", "ItemIndex=" + e.itemIndex + " ColIndex=" + e.colIndex + " AreaType=" + ((SftTreeAreaTypeConstants)e.areaType).ToString() + " Button=" + e.button + " Shift=" + e.shift, ItemName(e.itemIndex));
            if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeCellGraphic)
                ToggleShared(e.itemIndex);
        }

        private void axSftTree1_ItemDblClick(object sender, _DSftTreeEvents_ItemDblClickEvent e) {
            LogEvent("ItemDblClick", "ItemIndex=" + e.itemIndex + " ColIndex=" + e.colIndex + " AreaType=" + ((SftTreeAreaTypeConstants)e.areaType).ToString() + " Button=" + e.button + " Shift=" + e.shift, ItemName(e.itemIndex));
            if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeCellGraphic)
                ToggleShared(e.itemIndex);
            else if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeColumnRes)
                axSftTree1.get_Column(e.colIndex).MakeOptimal();
        }

        private void axSftTree1_ItemClickAgain(object sender, _DSftTreeEvents_ItemClickAgainEvent e) {
            LogEvent("ItemClickAgain", "ItemIndex=" + e.itemIndex + " ColIndex=" + e.colIndex + " Button=" + e.button, ItemName(e.itemIndex));
            if (e.colIndex == ColName)
                EditName(e.itemIndex);
        }

        private void axSftTree1_ItemExpanded(object sender, _DSftTreeEvents_ItemExpandedEvent e) {
            LogEvent("ItemExpanded", "ItemIndex=" + e.itemIndex, ItemName(e.itemIndex));
        }

        private void axSftTree1_ItemCollapsed(object sender, _DSftTreeEvents_ItemCollapsedEvent e) {
            LogEvent("ItemCollapsed", "ItemIndex=" + e.itemIndex, ItemName(e.itemIndex));
        }

        private void axSftTree1_FlybyHighlightEvent(object sender, _DSftTreeEvents_FlybyHighlightEvent e) {
            LogEvent("FlybyHighlight", "ItemIndex=" + e.itemIndex, ItemName(e.itemIndex));
        }

        private void axSftTree1_EditAllowed(object sender, _DSftTreeEvents_EditAllowedEvent e) {
            if (KindOf(e.itemIndex) == KindLocked)
                e.allowed = false;
            LogEvent("EditAllowed", "ItemIndex=" + e.itemIndex + " ColIndex=" + e.colIndex + " Allowed=" + e.allowed, ItemName(e.itemIndex), e.allowed ? "" : "refused, the folder is locked");
        }

        private void axSftTree1_EditInitializing(object sender, _DSftTreeEvents_EditInitializingEvent e) {
            LogEvent("EditInitializing", "EditIndex=" + e.editIndex + " EditCol=" + e.editCol + " LeftPix=" + e.leftPix + " TopPix=" + e.topPix + " WidthPix=" + e.widthPix + " HeightPix=" + e.heightPix, ItemName(e.editIndex));
            // the text box is centered on the cell, Enter is reported by EditNavigating and Escape ends editing without the new name
            textName.Width = e.widthPix;
            textName.Text = ItemName(e.editIndex);
            textName.SelectAll();
            e.topPix += (e.heightPix - textName.Height) / 2;
            e.heightPix = textName.Height;
            e.window = (int)textName.Handle;
            axSftTree1.CellEditIntercept((int)Keys.Enter, SftTreeCellEditInterceptStyleConstants.cellEditInterceptSftTreeChar);
        }

        private void axSftTree1_EditInitialized(object sender, _DSftTreeEvents_EditInitializedEvent e) {
            LogEvent("EditInitialized", "EditIndex=" + e.editIndex + " EditCol=" + e.editCol + " LeftPix=" + e.leftPix + " TopPix=" + e.topPix + " WidthPix=" + e.widthPix + " HeightPix=" + e.heightPix + " Positioned=" + e.positioned, ItemName(e.editIndex));
        }

        private void axSftTree1_EditNavigating(object sender, _DSftTreeEvents_EditNavigatingEvent e) {
            LogEvent("EditNavigating", "Key=0x" + e.key.ToString("X2") + " Shift=" + e.shift + " ItemIndex=" + e.itemIndex + " ColIndex=" + e.colIndex, ItemName(e.itemIndex));
            if (e.key == (int)Keys.Enter)
                axSftTree1.EndEdit(true);
        }

        private void axSftTree1_EditValidate(object sender, _DSftTreeEvents_EditValidateEvent e) {
            e.inputValid = IsNameValid(textName.Text);
            LogEvent("EditValidate", "EditIndex=" + e.editIndex + " EditCol=" + e.editCol + " InputValid=" + e.inputValid, ItemName(e.editIndex), e.inputValid ? "" : "refused, not a valid name");
        }

        private void axSftTree1_EditEnding(object sender, _DSftTreeEvents_EditEndingEvent e) {
            LogEvent("EditEnding", "EditIndex=" + e.editIndex + " EditCol=" + e.editCol + " SaveInput=" + e.saveInput, ItemName(e.editIndex));
            if (e.saveInput)
                axSftTree1.get_Cell(e.editIndex, e.editCol).Text = textName.Text;
            textName.Visible = false;
        }

        private void axSftTree1_EditEnded(object sender, _DSftTreeEvents_EditEndedEvent e) {
            LogEvent("EditEnded", "Accepted=" + e.accepted + " ItemIndex=" + e.itemIndex + " ColIndex=" + e.colIndex, ItemName(e.itemIndex));
        }

        private void axSftTree1_AutoDragging(object sender, _DSftTreeEvents_AutoDraggingEvent e) {
            e.allowed = DropFolder(e.itemIndex) >= 0;
            LogEvent("AutoDragging", "ItemIndex=" + e.itemIndex + " Button=" + e.button + " Shift=" + e.shift + " Allowed=" + e.allowed, ItemName(e.itemIndex));
        }

        private void axSftTree1_AutoEndDragging(object sender, _DSftTreeEvents_AutoEndDraggingEvent e) {
            LogEvent("AutoEndDragging", "ItemIndex=" + e.itemIndex + " Button=" + e.button + " Shift=" + e.shift + " Allowed=" + e.allowed, ItemName(e.itemIndex));
            if (e.allowed)
                MoveToFolder(axSftTree1.Items.Current, DropFolder(e.itemIndex));
        }

        private void axSftTree1_AutoCancelDragging(object sender, EventArgs e) {
            LogEvent("AutoCancelDragging");
        }

        private void axSftTree1_ColumnSizeStarted(object sender, EventArgs e) {
            LogEvent("ColumnSizeStarted");
        }

        private void axSftTree1_ColumnSize(object sender, EventArgs e) {
            LogEvent("ColumnSize");
        }

        private void axSftTree1_ColumnSizeEnded(object sender, EventArgs e) {
            LogEvent("ColumnSizeEnded");
        }

        private void axSftTree1_ColumnsReordered(object sender, EventArgs e) {
            LogEvent("ColumnsReordered");
        }

        private void axSftTree1_KeyDownEvent(object sender, _DSftTreeEvents_KeyDownEvent e) {
            LogEvent("KeyDown", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
            if (e.keyCode == (short)Keys.F2) {
                EditName(axSftTree1.Items.Current);
                e.keyCode = 0;                  // handled
            } else if (e.keyCode == (short)Keys.Space) {
                ToggleShared(axSftTree1.Items.Current);
                e.keyCode = 0;
            }
        }

        private void axSftTree1_KeyPressEvent(object sender, _DSftTreeEvents_KeyPressEvent e) {
            LogEvent("KeyPress", "KeyAscii=" + e.keyAscii);
        }

        private void axSftTree1_KeyUpEvent(object sender, _DSftTreeEvents_KeyUpEvent e) {
            LogEvent("KeyUp", "KeyCode=0x" + e.keyCode.ToString("X2") + " Shift=" + e.shift);
        }

        private void axSftTree1_MouseDownEvent(object sender, _DSftTreeEvents_MouseDownEvent e) {
            LogEvent("MouseDown", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.x + " y=" + e.y);
        }

        private void axSftTree1_MouseUpEvent(object sender, _DSftTreeEvents_MouseUpEvent e) {
            LogEvent("MouseUp", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.x + " y=" + e.y);
        }

        private void axSftTree1_MouseMoveEvent(object sender, _DSftTreeEvents_MouseMoveEvent e) {
            if (!checkMouseMove.Checked)
                return;
            LogEvent("MouseMove", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.x + " y=" + e.y);
        }

        private void axSftTree1_MouseEnterControl(object sender, EventArgs e) {
            LogEvent("MouseEnterControl");
        }

        private void axSftTree1_MouseLeaveControl(object sender, EventArgs e) {
            LogEvent("MouseLeaveControl");
        }

        private void axSftTree1_ContextMenuEvent(object sender, _DSftTreeEvents_ContextMenuEvent e) {
            LogEvent("ContextMenu", "Button=" + e.button + " Shift=" + e.shift + " x=" + e.x + " y=" + e.y);
        }

        private void axSftTree1_ToolTipCell(object sender, _DSftTreeEvents_ToolTipCellEvent e) {
            LogEvent("ToolTipCell", "Text=" + e.text + " ItemIndex=" + e.itemIndex + " ColIndex=" + e.colIndex, ItemName(e.itemIndex));
        }

        private void axSftTree1_ToolTipVScroll(object sender, _DSftTreeEvents_ToolTipVScrollEvent e) {
            LogEvent("ToolTipVScroll", "Text=" + e.text + " ItemIndex=" + e.itemIndex + " ColIndex=" + e.colIndex, ItemName(e.itemIndex));
        }

        private void axSftTree1_DarkModeChange(object sender, _DSftTreeEvents_DarkModeChangeEvent e) {
            LogEvent("DarkModeChange", "Active=" + e.active);
        }

        private void axSftTree1_HighContrastChange(object sender, _DSftTreeEvents_HighContrastChangeEvent e) {
            LogEvent("HighContrastChange", "Active=" + e.active);
        }

        private void axSftTree1_DPIChanged(object sender, _DSftTreeEvents_DPIChangedEvent e) {
            LogEvent("DPIChanged", "DPI=" + e.dPI);
        }
    }
}
