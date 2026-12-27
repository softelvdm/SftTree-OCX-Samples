// SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using AxSftTreeLib80;
using SftTreeLib80;

namespace Explorer
{
    public class Form1 : System.Windows.Forms.Form
    {
        private AxSftTreeLib80.AxSftTree axSftTree1;
        private System.Windows.Forms.Label labelStatus;
        private System.Windows.Forms.Button buttonOpen;
        private System.Windows.Forms.Button buttonShow;
        private System.Windows.Forms.Button buttonCopy;
        private System.Windows.Forms.Button buttonPaste;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonClose;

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
            this.labelStatus = new System.Windows.Forms.Label();
            this.buttonOpen = new System.Windows.Forms.Button();
            this.buttonShow = new System.Windows.Forms.Button();
            this.buttonCopy = new System.Windows.Forms.Button();
            this.buttonPaste = new System.Windows.Forms.Button();
            this.buttonRefresh = new System.Windows.Forms.Button();
            this.buttonClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.axSftTree1)).BeginInit();
            this.SuspendLayout();
            //
            // axSftTree1
            //
            this.axSftTree1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.axSftTree1.Location = new System.Drawing.Point(12, 12);
            this.axSftTree1.Name = "axSftTree1";
            this.axSftTree1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftTree1.OcxState")));
            this.axSftTree1.Size = new System.Drawing.Size(776, 446);
            this.axSftTree1.TabIndex = 0;
            this.axSftTree1.ItemClick += new AxSftTreeLib80._DSftTreeEvents_ItemClickEventHandler(this.axSftTree1_ItemClick);
            this.axSftTree1.ItemDblClick += new AxSftTreeLib80._DSftTreeEvents_ItemDblClickEventHandler(this.axSftTree1_ItemDblClick);
            this.axSftTree1.ItemExpanded += new AxSftTreeLib80._DSftTreeEvents_ItemExpandedEventHandler(this.axSftTree1_ItemExpanded);
            this.axSftTree1.SelectionChange += new System.EventHandler(this.axSftTree1_SelectionChange);
            this.axSftTree1.KeyDownEvent += new AxSftTreeLib80._DSftTreeEvents_KeyDownEventHandler(this.axSftTree1_KeyDownEvent);
            this.axSftTree1.ContextMenuEvent += new AxSftTreeLib80._DSftTreeEvents_ContextMenuEventHandler(this.axSftTree1_ContextMenuEvent);
            this.axSftTree1.OLEStartDrag += new AxSftTreeLib80._DSftTreeEvents_OLEStartDragEventHandler(this.axSftTree1_OLEStartDrag);
            this.axSftTree1.OLEDragOver += new AxSftTreeLib80._DSftTreeEvents_OLEDragOverEventHandler(this.axSftTree1_OLEDragOver);
            this.axSftTree1.OLEDragDrop += new AxSftTreeLib80._DSftTreeEvents_OLEDragDropEventHandler(this.axSftTree1_OLEDragDrop);
            this.axSftTree1.SortCompare += new AxSftTreeLib80._DSftTreeEvents_SortCompareEventHandler(this.axSftTree1_SortCompare);
            //
            // labelStatus
            //
            this.labelStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.labelStatus.Location = new System.Drawing.Point(12, 466);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(776, 13);
            this.labelStatus.TabIndex = 1;
            this.labelStatus.Text = "";
            this.labelStatus.UseMnemonic = false;
            this.labelStatus.AutoEllipsis = true;
            //
            // buttonOpen
            //
            this.buttonOpen.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonOpen.Location = new System.Drawing.Point(265, 488);
            this.buttonOpen.Name = "buttonOpen";
            this.buttonOpen.Size = new System.Drawing.Size(75, 25);
            this.buttonOpen.TabIndex = 2;
            this.buttonOpen.Text = "&Open";
            this.buttonOpen.UseVisualStyleBackColor = true;
            this.buttonOpen.Click += new System.EventHandler(this.buttonOpen_Click);
            //
            // buttonShow
            //
            this.buttonShow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonShow.Location = new System.Drawing.Point(346, 488);
            this.buttonShow.Name = "buttonShow";
            this.buttonShow.Size = new System.Drawing.Size(118, 25);
            this.buttonShow.TabIndex = 3;
            this.buttonShow.Text = "&Show in Explorer";
            this.buttonShow.UseVisualStyleBackColor = true;
            this.buttonShow.Click += new System.EventHandler(this.buttonShow_Click);
            //
            // buttonCopy
            //
            this.buttonCopy.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonCopy.Location = new System.Drawing.Point(470, 488);
            this.buttonCopy.Name = "buttonCopy";
            this.buttonCopy.Size = new System.Drawing.Size(75, 25);
            this.buttonCopy.TabIndex = 4;
            this.buttonCopy.Text = "&Copy";
            this.buttonCopy.UseVisualStyleBackColor = true;
            this.buttonCopy.Click += new System.EventHandler(this.buttonCopy_Click);
            //
            // buttonPaste
            //
            this.buttonPaste.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonPaste.Location = new System.Drawing.Point(551, 488);
            this.buttonPaste.Name = "buttonPaste";
            this.buttonPaste.Size = new System.Drawing.Size(75, 25);
            this.buttonPaste.TabIndex = 5;
            this.buttonPaste.Text = "&Paste";
            this.buttonPaste.UseVisualStyleBackColor = true;
            this.buttonPaste.Click += new System.EventHandler(this.buttonPaste_Click);
            //
            // buttonRefresh
            //
            this.buttonRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonRefresh.Location = new System.Drawing.Point(632, 488);
            this.buttonRefresh.Name = "buttonRefresh";
            this.buttonRefresh.Size = new System.Drawing.Size(75, 25);
            this.buttonRefresh.TabIndex = 6;
            this.buttonRefresh.Text = "&Refresh";
            this.buttonRefresh.UseVisualStyleBackColor = true;
            this.buttonRefresh.Click += new System.EventHandler(this.buttonRefresh_Click);
            //
            // buttonClose
            //
            this.buttonClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.buttonClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.buttonClose.Location = new System.Drawing.Point(713, 488);
            this.buttonClose.Name = "buttonClose";
            this.buttonClose.Size = new System.Drawing.Size(75, 25);
            this.buttonClose.TabIndex = 7;
            this.buttonClose.Text = "Close";
            this.buttonClose.UseVisualStyleBackColor = true;
            this.buttonClose.Click += new System.EventHandler(this.buttonClose_Click);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.buttonClose;
            this.ClientSize = new System.Drawing.Size(800, 525);
            this.Controls.Add(this.axSftTree1);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.buttonOpen);
            this.Controls.Add(this.buttonShow);
            this.Controls.Add(this.buttonCopy);
            this.Controls.Add(this.buttonPaste);
            this.Controls.Add(this.buttonRefresh);
            this.Controls.Add(this.buttonClose);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftTree/OCX - Explorer";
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

        private const int ColName = 0, ColModified = 1, ColType = 2, ColSize = 3, ColCount = 4;
        private const int EffectNone = 0, EffectCopy = 1;       // values for OLE drag and drop

        private class FileEntry {
            public string FullPath;
            public bool IsFolder;
            public long Size;
            public DateTime Modified;
        }

        private Dictionary<int, FileEntry> entries = new Dictionary<int, FileEntry>();     // by the ID the control gives each item

        private FileEntry EntryOf(int index) { return entries[axSftTree1.get_Item(index).ID]; }

        // Returns the item itself if it is a folder, otherwise the folder it is in.
        private int FolderOf(int index) { return EntryOf(index).IsFolder ? index : axSftTree1.get_Item(index).Parent; }

        // ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and sizes
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified) {
            base.ScaleControl(factor, specified);
            foreach (Control c in Controls)
                if (c is AxHost)
                    c.SetBounds((int)Math.Round(c.Left * factor.Width), (int)Math.Round(c.Top * factor.Height), (int)Math.Round(c.Width * factor.Width), (int)Math.Round(c.Height * factor.Height));
        }

        private void Form1_Load(object sender, EventArgs e) {
            InitTree();
            LoadRoots();
            ActiveControl = axSftTree1;
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e) {
            ShellHelper.FreeIcons();
        }

        private void InitTree() {
            string[] titles = { "Name", "Modified", "Type", "Size" };
            int[] widths = { 330, 130, 200, 80 };

            // pixel values, such as column widths, are for 96 DPI
            axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch;
            axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto;
            axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto;

            for (short col = 0; col < ColCount; ++col) {
                axSftTree1.get_Column(col).WidthPix = widths[col];
                axSftTree1.get_Column(col).ToolTip = true;
                axSftTree1.get_Header(col).Text = titles[col];
            }
            axSftTree1.get_Column(ColSize).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Header(ColSize).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Footer(ColSize).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.ColumnsObj.OpenEnded = true;
            axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne;
            axSftTree1.Headers.Reorderable = true;
            axSftTree1.Headers.SortIndicators = SftTreeHeaderSortIndicatorsConstants.headerSortIndicatorsSftTreeAuto;
            axSftTree1.get_Header(ColName).SortIndicator = SftTreeSortIndicatorConstants.sortIndicatorSftTreeAscending;
            axSftTree1.Footers.Appearance = axSftTree1.Headers.Appearance;
            axSftTree1.RowHeaders.Appearance = SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeNone;
            axSftTree1.Scrollbars = SftTreeScrollbarsConstants.scrollSftTreeBoth;

            // the application expands and collapses the items, because it opens files with the same clicks and keys
            axSftTree1.AutoRespond = false;
            axSftTree1.ButtonStyle = SftTreeButtonStyleConstants.buttonsSftTreeAll;
            axSftTree1.ButtonAppearance = SftTreeButtonAppearanceConstants.buttonsSftTreeAutoThemeVista;
            axSftTree1.ShowTruncated = true;
            axSftTree1.Items.TreeLineStyle = SftTreeTreeLineStyleConstants.treeSftTreeAutomatic0;
            axSftTree1.Items.MultiSelect = SftTreeMultiSelectConstants.selectSftTreeMulti;
            axSftTree1.Items.SelectStyle = SftTreeSelectStyleConstants.selectSftTreeAll;
            axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll;

            // files can be dragged to and from any application, such as File Explorer
            axSftTree1.DragMethod = SftTreeDragMethodConstants.dragSftTreeOLE;
            axSftTree1.DragType = SftTreeDragTypeConstants.dragSftTreeBmpPixImm;
            axSftTree1.OLEDropMode = SftTreeOLEDropModeConstants.OLEDropSftTreeManual;
            axSftTree1.Items.DropHighlightStyle = SftTreeDropHighlightStyleConstants.dropSftTreeOnTop;
            axSftTree1.Items.AutoExpandDragDrop = true;
        }

        // Adds the user's folders and the drives of this PC, or the folder on the command line.
        private void LoadRoots() {
            List<string> roots = new List<string>();
            string[] args = Environment.GetCommandLineArgs();
            if (args.Length > 1 && Directory.Exists(args[1])) {
                roots.Add(Path.GetFullPath(args[1]));
            } else {
                roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
                roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments));
                roots.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads"));
                roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.MyPictures));
                foreach (DriveInfo drive in DriveInfo.GetDrives()) {
                    roots.Add(drive.Name);
                }
            }

            // every item has a picture of its own, these three define the size
            string typeName = null;
            int folderIcon = (int)ShellHelper.GetIcon(roots[0], true, out typeName).Handle;
            axSftTree1.Items.ItemImageExpandable.IconHandle = folderIcon;
            axSftTree1.Items.ItemImageExpanded.IconHandle = folderIcon;
            axSftTree1.Items.ItemImageLeaf.IconHandle = folderIcon;

            axSftTree1.BulkUpdate = true;
            foreach (string root in roots) {
                FileEntry entry = new FileEntry();
                entry.FullPath = root;
                entry.IsFolder = true;
                AddItem(axSftTree1.Items.Count, 0, ShellHelper.GetName(root), entry);
            }
            axSftTree1.BulkUpdate = false;
            if (roots.Count == 1)
                ReadFolder(0);
            SelectOnly(0);
        }

        private void AddItem(int index, short level, string name, FileEntry entry) {
            string typeName = null;
            axSftTree1.Items.Insert(index, name);
            SftTreeItem item = axSftTree1.get_Item(index);
            item.Level = level;
            entries[item.ID] = entry;
            item.Image.IconHandle = (int)ShellHelper.GetIcon(entry.FullPath, entry.IsFolder, out typeName).Handle;
            item.get_Cell(ColType).Text = typeName;
            if (entry.IsFolder)
                item.Expandable = true;         // its files are read when it is expanded
            else
                item.get_Cell(ColSize).Text = ShellHelper.FormatSize(entry.Size);
            if (entry.Modified != DateTime.MinValue)
                item.get_Cell(ColModified).Text = entry.Modified.ToString("g");
        }

        // Reads the files of a folder, again if it already has some, and expands it.
        private void ReadFolder(int index) {
            SftTreeItem parent = axSftTree1.get_Item(index);
            FileSystemInfo[] files;
            Cursor = Cursors.WaitCursor;
            try {
                files = new DirectoryInfo(EntryOf(index).FullPath).GetFileSystemInfos();
            } catch (Exception ex) {
                Cursor = Cursors.Default;
                parent.Collapse(true);
                ShowMessage(ex.Message);
                return;
            }

            axSftTree1.BulkUpdate = true;
            for (int i = index + 1; i <= index + parent.DependentAllCount; ++i)
                entries.Remove(axSftTree1.get_Item(i).ID);
            parent.Expandable = false;          // deletes the items it has
            parent.Expandable = true;
            parent.Expand(true, false);
            int next = index + 1;
            short level = (short)(parent.Level + 1);
            foreach (FileSystemInfo file in files) {
                if ((file.Attributes & FileAttributes.Hidden) == 0) {
                    FileEntry entry = new FileEntry();
                    entry.FullPath = file.FullName;
                    entry.IsFolder = file is DirectoryInfo;
                    entry.Modified = file.LastWriteTime;
                    if (!entry.IsFolder)
                        entry.Size = ((FileInfo)file).Length;
                    AddItem(next, level, file.Name, entry);
                    ++next;
                }
            }
            if (next == index + 1)
                parent.Expandable = false;
            else
                SortFolder(index);
            axSftTree1.Items.RecalcHorizontalExtent();
            axSftTree1.BulkUpdate = false;
            Cursor = Cursors.Default;
        }

        // Shows a message below the tree control. Screen readers read it.
        private void ShowMessage(string text) {
            labelStatus.Text = text;
            axSftTree1.Announce(text, SftTreeAnnounceConstants.announceSftTreeWarning, true);
        }

        private void SelectOnly(int index) {
            if (index >= axSftTree1.Items.Count)
                return;
            axSftTree1.Items.SelectRange(0, axSftTree1.Items.Count - 1, false);
            axSftTree1.Items.Current = index;
            axSftTree1.get_Item(index).Selected = true;
            axSftTree1.get_Item(index).MakeVisible();
            ShowSelection();
        }

        // Returns the selected items without those in a selected folder.
        private List<int> GetSelectedItems() {
            List<int> items = new List<int>();
            int index = 0;
            while (index < axSftTree1.Items.Count) {
                if (axSftTree1.get_Item(index).Selected) {
                    items.Add(index);
                    index += axSftTree1.get_Item(index).DependentAllCount;
                }
                ++index;
            }
            return items;
        }

        private string[] GetSelectedFiles() {
            List<string> files = new List<string>();
            foreach (int index in GetSelectedItems()) {
                files.Add(EntryOf(index).FullPath);
            }
            return files.ToArray();
        }

        // The footer shows how many items are selected and how large the files are.
        private void ShowSelection() {
            long size = 0;
            int count = 0;
            for (int i = 0; i < axSftTree1.Items.SelectionCount; ++i) {
                size += EntryOf(axSftTree1.Items.Selection(i)).Size;
                ++count;
            }
            axSftTree1.get_Footer(ColName).Text = count + " selected";
            axSftTree1.get_Footer(ColSize).Text = size > 0 ? ShellHelper.FormatSize(size) : "";
            int current = axSftTree1.Items.Current;
            labelStatus.Text = current >= 0 ? EntryOf(current).FullPath : "";
            buttonOpen.Enabled = count > 0;
            buttonShow.Enabled = count > 0;
            buttonCopy.Enabled = count > 0;
        }

        private void axSftTree1_SelectionChange(object sender, EventArgs e) {
            ShowSelection();
        }

        // Expands or collapses a folder, or opens a file with the application Windows has for it.
        private void OpenItem(int index) {
            FileEntry entry = EntryOf(index);
            SftTreeItem item = axSftTree1.get_Item(index);
            if (!entry.IsFolder) {
                ProcessStartInfo info = new ProcessStartInfo(entry.FullPath);
                info.UseShellExecute = true;
                info.ErrorDialog = true;
                info.ErrorDialogParentHandle = Handle;
                try {
                    Process.Start(info);
                } catch (System.ComponentModel.Win32Exception ex) {
                    ShowMessage(ex.Message);        // for example, the user canceled
                }
            } else if (item.Expanded)
                item.Collapse(true);
            else if (item.Expandable)
                item.Expand(true, false);
        }

        private void axSftTree1_ItemClick(object sender, _DSftTreeEvents_ItemClickEvent e) {
            if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeButton)
                OpenItem(e.itemIndex);
            else if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeColumnHeader)
                SortAll();
        }

        // The Enter key raises this event too.
        private void axSftTree1_ItemDblClick(object sender, _DSftTreeEvents_ItemDblClickEvent e) {
            if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeColumnRes) {
                axSftTree1.get_Column(e.colIndex).MakeOptimal();
                axSftTree1.Items.RecalcHorizontalExtent();
            } else if (e.itemIndex >= 0)
                OpenItem(e.itemIndex);
        }

        // An item was expanded, also by the control itself while files are dragged over a folder.
        // Items can't be changed in this event, so the folder is read afterwards.
        private void axSftTree1_ItemExpanded(object sender, _DSftTreeEvents_ItemExpandedEvent e) {
            if (e.itemIndex >= 0 && axSftTree1.get_Item(e.itemIndex).DependentCount == 0)
                BeginInvoke(new Action<int>(ReadExpandedFolder), e.itemIndex);
        }

        private void ReadExpandedFolder(int index) {
            SftTreeItem item = axSftTree1.get_Item(index);
            if (item.Expandable && item.DependentCount == 0)
                ReadFolder(index);
        }

        // Folders come first, and items with the same size, type or date are in the order of their names.
        private void axSftTree1_SortCompare(object sender, _DSftTreeEvents_SortCompareEvent e) {
            FileEntry entry1 = EntryOf(e.itemData1), entry2 = EntryOf(e.itemData2);
            int col = axSftTree1.Headers.SortedColumn, result = 0;

            if (entry1.IsFolder != entry2.IsFolder) {
                e.retVal = (short)(entry1.IsFolder ? -1 : 1);
                return;
            }
            if (col == ColSize)
                result = entry1.Size.CompareTo(entry2.Size);
            else if (col == ColType)
                result = string.Compare(e.stringVal1, e.stringVal2, StringComparison.CurrentCultureIgnoreCase);
            else if (col == ColModified)
                result = entry1.Modified.CompareTo(entry2.Modified);
            if (result == 0)
                result = ShellHelper.CompareNames(entry1.FullPath, entry2.FullPath);
            if (col >= 0 && axSftTree1.get_Header((short)col).SortIndicator == SftTreeSortIndicatorConstants.sortIndicatorSftTreeDescending)
                result = -result;
            e.retVal = (short)Math.Sign(result);
        }

        // SortDependents sorts one level, so it is called for every folder that was read.
        private void SortFolder(int index) {
            axSftTree1.Items.SortDependents(index, (short)Math.Max(ColName, (int)axSftTree1.Headers.SortedColumn), SftTreeSortTypeConstants.sortSftTreeEventWithIndex);
            int child = axSftTree1.get_Item(index).FirstDependent;
            while (child >= 0) {
                if (axSftTree1.get_Item(child).DependentCount > 0)
                    SortFolder(child);
                child = axSftTree1.get_Item(child).NextSibling;
            }
        }

        // A click on a header has changed the sort indicators. Sorting drops the selection, so the same items are selected again afterwards.
        private void SortAll() {
            List<int> selected = new List<int>();
            for (int i = 0; i < axSftTree1.Items.SelectionCount; ++i)
                selected.Add(axSftTree1.get_Item(axSftTree1.Items.Selection(i)).ID);
            int current = axSftTree1.get_Item(axSftTree1.Items.Current).ID;

            axSftTree1.BulkUpdate = true;
            int index = 0;
            while (index >= 0) {
                if (axSftTree1.get_Item(index).DependentCount > 0)
                    SortFolder(index);
                index = axSftTree1.get_Item(index).NextSibling;
            }
            axSftTree1.Items.SelectRange(0, axSftTree1.Items.Count - 1, false);
            axSftTree1.Items.Current = axSftTree1.Items.get_ItemIndex(current);
            foreach (int id in selected) {
                axSftTree1.get_Item(axSftTree1.Items.get_ItemIndex(id)).Selected = true;
            }
            axSftTree1.get_Item(axSftTree1.Items.Current).MakeVisible();
            axSftTree1.BulkUpdate = false;
        }

        private void CopyTo(string[] files, string folder) {
            string message = null;
            try {
                foreach (string file in files) {
                    ShellHelper.CopyTo(file, folder);
                }
            } catch (Exception ex) {
                message = ex.Message;
            }

            // shows the folder with its new files
            for (int i = 0; i < axSftTree1.Items.Count; ++i) {
                if (string.Equals(EntryOf(i).FullPath, folder, StringComparison.OrdinalIgnoreCase)) {
                    ReadFolder(i);
                    SelectOnly(i);
                    break;
                }
            }
            if (message != null)
                ShowMessage(message);
        }

        private void CopyFiles() {
            StringCollection files = new StringCollection();
            files.AddRange(GetSelectedFiles());
            if (files.Count > 0)
                Clipboard.SetFileDropList(files);
        }

        private void PasteFiles() {
            StringCollection list = Clipboard.GetFileDropList();
            if (list.Count == 0) {
                ShowMessage("There are no files on the clipboard.");
                return;
            }
            string[] files = new string[list.Count];
            list.CopyTo(files, 0);
            CopyTo(files, EntryOf(FolderOf(axSftTree1.Items.Current)).FullPath);
        }

        // Reads the current folder again.
        private void RefreshFolder() {
            int index = FolderOf(axSftTree1.Items.Current);
            ReadFolder(index);
            SelectOnly(index);
        }

        private void buttonOpen_Click(object sender, EventArgs e) {
            OpenItem(axSftTree1.Items.Current);
        }

        private void buttonShow_Click(object sender, EventArgs e) {
            Process.Start("explorer.exe", "/select,\"" + EntryOf(axSftTree1.Items.Current).FullPath + "\"");
        }

        private void buttonCopy_Click(object sender, EventArgs e) {
            CopyFiles();
        }

        private void buttonPaste_Click(object sender, EventArgs e) {
            PasteFiles();
        }

        private void buttonRefresh_Click(object sender, EventArgs e) {
            RefreshFolder();
        }

        private void buttonClose_Click(object sender, EventArgs e) {
            Close();
        }

        private void axSftTree1_KeyDownEvent(object sender, _DSftTreeEvents_KeyDownEvent e) {
            bool ctrl = e.shift == (short)SftTreeKeyConstants.constSftTreeCtrlMask;
            if (e.keyCode == (short)Keys.F5)
                RefreshFolder();
            else if (ctrl && e.keyCode == (short)Keys.C)
                CopyFiles();
            else if (ctrl && e.keyCode == (short)Keys.V)
                PasteFiles();
            else
                return;
            e.keyCode = 0;                      // handled
        }

        // The menu opens at the mouse pointer, or below the current item when it was opened with the keyboard.
        private void axSftTree1_ContextMenuEvent(object sender, _DSftTreeEvents_ContextMenuEvent e) {
            Point pt = new Point(0, 0);
            int left, top, width, height;
            short span;
            int index = axSftTree1.Items.Current;
            if (e.x == -1 && e.y == -1) {       // Shift+F10
                axSftTree1.get_Item(index).MakeVisible();
                if (axSftTree1.get_Cell(index, ColName).GetPositionPix(out left, out top, out width, out height, out span))
                    pt = new Point(left, top + height);
            } else {
                pt = axSftTree1.PointToClient(Cursor.Position);
                index = axSftTree1.Items.HitTestPix(pt.X, pt.Y);
                if (index >= 0 && index < axSftTree1.Items.Count) {
                    if (axSftTree1.get_Item(index).Selected)
                        axSftTree1.Items.Current = index;
                    else
                        SelectOnly(index);
                }
            }

            ContextMenuStrip menu = new ContextMenuStrip();
            bool selected = axSftTree1.Items.SelectionCount > 0;
            AddMenuItem(menu, "&Open", "Enter", new EventHandler(buttonOpen_Click), selected);
            AddMenuItem(menu, "&Show in Explorer", "", new EventHandler(buttonShow_Click), selected);
            menu.Items.Add(new ToolStripSeparator());
            AddMenuItem(menu, "&Copy", "Ctrl+C", new EventHandler(buttonCopy_Click), selected);
            AddMenuItem(menu, "&Paste", "Ctrl+V", new EventHandler(buttonPaste_Click), Clipboard.ContainsFileDropList());
            menu.Items.Add(new ToolStripSeparator());
            AddMenuItem(menu, "&Refresh", "F5", new EventHandler(buttonRefresh_Click), true);
            axSftTree1.CancelMode();
            menu.Show(axSftTree1, pt);
        }

        private static void AddMenuItem(ContextMenuStrip menu, string text, string keys, EventHandler handler, bool enabled) {
            ToolStripMenuItem item = new ToolStripMenuItem(text, null, handler);
            item.ShortcutKeyDisplayString = keys;
            item.Enabled = enabled;
            menu.Items.Add(item);
        }

        // The user drags the selected files and folders. They can be dropped on any application that accepts files.
        private void axSftTree1_OLEStartDrag(object sender, _DSftTreeEvents_OLEStartDragEvent e) {
            foreach (string file in GetSelectedFiles()) {
                e.data.Files.Add(file, Type.Missing);
            }
            e.data.SetData(Type.Missing, (short)SftOLEClipboardConstants.sftCFFiles);
            e.allowedEffects = EffectCopy;
        }

        // Returns the folder for files dropped at a position. Files dropped on a file go into the folder it is in.
        private int GetDropFolder(float x, float y) {
            int index = axSftTree1.Items.HitTest(x, y);
            return index >= 0 && index < axSftTree1.Items.Count ? FolderOf(index) : -1;
        }

        // The control highlights the item under the mouse pointer, and scrolls and expands folders.
        private void axSftTree1_OLEDragOver(object sender, _DSftTreeEvents_OLEDragOverEvent e) {
            int index = -1;
            if (e.state != (short)SftTreeOLEDragOverConstants.leaveSftTree && e.data.GetFormat((short)SftOLEClipboardConstants.sftCFFiles))
                index = GetDropFolder(e.x, e.y);
            e.effect = index >= 0 ? EffectCopy : EffectNone;
            string text = index >= 0 ? "Copy to " + EntryOf(index).FullPath : "";
            if (labelStatus.Text != text)
                labelStatus.Text = text;
        }

        // The files are copied after this event, so the application they come from doesn't have to wait.
        private void axSftTree1_OLEDragDrop(object sender, _DSftTreeEvents_OLEDragDropEvent e) {
            int index = GetDropFolder(e.x, e.y);
            string[] files = new string[e.data.Files.Count];
            for (int i = 0; i < files.Length; ++i)
                files[i] = e.data.Files[i + 1];
            if (index >= 0 && files.Length > 0) {
                e.effect = EffectCopy;
                BeginInvoke(new Action<string[], string>(CopyTo), files, EntryOf(index).FullPath);
            }
        }
    }
}
