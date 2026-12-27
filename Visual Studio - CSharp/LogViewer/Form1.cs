// SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

using AxSftTreeLib80;
using SftTreeLib80;

namespace LogViewer
{
    public class Form1 : System.Windows.Forms.Form
    {
        private System.ComponentModel.IContainer components;
        private System.Windows.Forms.Label labelFind;
        private System.Windows.Forms.TextBox textFind;
        private System.Windows.Forms.Button buttonFindNext;
        private System.Windows.Forms.CheckBox checkFollow;
        private System.Windows.Forms.Label labelStatus;
        private AxSftTreeLib80.AxSftTree axSftTree1;
        private System.Windows.Forms.TextBox textDetails;
        private System.Windows.Forms.Timer timer1;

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
            this.components = new System.ComponentModel.Container();
            this.labelFind = new System.Windows.Forms.Label();
            this.textFind = new System.Windows.Forms.TextBox();
            this.buttonFindNext = new System.Windows.Forms.Button();
            this.checkFollow = new System.Windows.Forms.CheckBox();
            this.labelStatus = new System.Windows.Forms.Label();
            this.axSftTree1 = new AxSftTreeLib80.AxSftTree();
            this.textDetails = new System.Windows.Forms.TextBox();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.axSftTree1)).BeginInit();
            this.SuspendLayout();
            //
            // labelFind
            //
            this.labelFind.Location = new System.Drawing.Point(11, 16);
            this.labelFind.Name = "labelFind";
            this.labelFind.Size = new System.Drawing.Size(33, 13);
            this.labelFind.TabIndex = 0;
            this.labelFind.Text = "F&ind:";
            //
            // textFind
            //
            this.textFind.Location = new System.Drawing.Point(46, 12);
            this.textFind.Name = "textFind";
            this.textFind.Size = new System.Drawing.Size(225, 20);
            this.textFind.TabIndex = 1;
            //
            // buttonFindNext
            //
            this.buttonFindNext.Location = new System.Drawing.Point(279, 10);
            this.buttonFindNext.Name = "buttonFindNext";
            this.buttonFindNext.Size = new System.Drawing.Size(84, 25);
            this.buttonFindNext.TabIndex = 2;
            this.buttonFindNext.Text = "Find &Next";
            this.buttonFindNext.UseVisualStyleBackColor = true;
            this.buttonFindNext.Click += new System.EventHandler(this.buttonFindNext_Click);
            //
            // checkFollow
            //
            this.checkFollow.Location = new System.Drawing.Point(381, 14);
            this.checkFollow.Name = "checkFollow";
            this.checkFollow.Size = new System.Drawing.Size(135, 17);
            this.checkFollow.TabIndex = 3;
            this.checkFollow.Text = "&Follow new records";
            this.checkFollow.UseVisualStyleBackColor = true;
            //
            // labelStatus
            //
            this.labelStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelStatus.Location = new System.Drawing.Point(530, 16);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(299, 13);
            this.labelStatus.TabIndex = 4;
            this.labelStatus.Text = "";
            this.labelStatus.TextAlign = System.Drawing.ContentAlignment.TopRight;
            //
            // axSftTree1
            //
            this.axSftTree1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.axSftTree1.Location = new System.Drawing.Point(11, 42);
            this.axSftTree1.Name = "axSftTree1";
            this.axSftTree1.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axSftTree1.OcxState")));
            this.axSftTree1.Size = new System.Drawing.Size(818, 390);
            this.axSftTree1.TabIndex = 5;
            this.axSftTree1.VirtualItem += new AxSftTreeLib80._DSftTreeEvents_VirtualItemEventHandler(this.axSftTree1_VirtualItem);
            this.axSftTree1.SelectionChange += new System.EventHandler(this.axSftTree1_SelectionChange);
            this.axSftTree1.ItemClick += new AxSftTreeLib80._DSftTreeEvents_ItemClickEventHandler(this.axSftTree1_ItemClick);
            this.axSftTree1.ItemDblClick += new AxSftTreeLib80._DSftTreeEvents_ItemDblClickEventHandler(this.axSftTree1_ItemDblClick);
            this.axSftTree1.ToolTipVScroll += new AxSftTreeLib80._DSftTreeEvents_ToolTipVScrollEventHandler(this.axSftTree1_ToolTipVScroll);
            this.axSftTree1.KeyDownEvent += new AxSftTreeLib80._DSftTreeEvents_KeyDownEventHandler(this.axSftTree1_KeyDownEvent);
            this.axSftTree1.ContextMenuEvent += new AxSftTreeLib80._DSftTreeEvents_ContextMenuEventHandler(this.axSftTree1_ContextMenuEvent);
            this.axSftTree1.DarkModeChange += new AxSftTreeLib80._DSftTreeEvents_DarkModeChangeEventHandler(this.axSftTree1_DarkModeChange);
            this.axSftTree1.HighContrastChange += new AxSftTreeLib80._DSftTreeEvents_HighContrastChangeEventHandler(this.axSftTree1_HighContrastChange);
            //
            // textDetails
            //
            this.textDetails.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.textDetails.Location = new System.Drawing.Point(11, 441);
            this.textDetails.Name = "textDetails";
            this.textDetails.Size = new System.Drawing.Size(818, 84);
            this.textDetails.TabIndex = 6;
            this.textDetails.Multiline = true;
            this.textDetails.ReadOnly = true;
            this.textDetails.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            //
            // timer1
            //
            this.timer1.Interval = 250;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AcceptButton = this.buttonFindNext;
            this.ClientSize = new System.Drawing.Size(840, 536);
            this.Controls.Add(this.labelFind);
            this.Controls.Add(this.textFind);
            this.Controls.Add(this.buttonFindNext);
            this.Controls.Add(this.checkFollow);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.axSftTree1);
            this.Controls.Add(this.textDetails);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SftTree/OCX - Log Viewer";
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

        private const int ColRecord = 0, ColTime = 1, ColLevel = 2, ColSource = 3, ColDuration = 4, ColMessage = 5, ColCount = 6;
        private const int LevelInfo = 1, LevelWarning = 2, LevelError = 3;
        private const int FirstRecords = 1000000;       // records when the application starts
        private const int RecordTime = 250;             // milliseconds from one record to the next
        // commands of the menus, the first two are followed by the number of the level or source
        private const int MenuLevel = 0, MenuSource = 100, MenuOnlyLevel = 200, MenuOnlySource = 201, MenuShowAll = 202;

        private class LogMessage {
            public int Level, Source;
            public string Text;
            public LogMessage(int lvl, int src, string format) {
                Level = lvl;
                Source = src;
                Text = format;
            }
        }

        private struct LogRecord {
            public LogMessage Message;
            public int Number, Duration;
        }

        private static readonly string[] levelNames = { "Debug", "Info", "Warning", "Error" };
        private static readonly string[] sourceNames = { "Cache", "Database", "Mail", "Payments", "Scheduler", "Web" };
        private static readonly LogMessage[] messages = {
            new LogMessage(0, 0, "Session {0} was found"),
            new LogMessage(0, 0, "Product {0} was added"),
            new LogMessage(0, 1, "Query returned {0} rows"),
            new LogMessage(0, 4, "Job {0} isn't due yet"),
            new LogMessage(1, 5, "GET /products/{0}"),
            new LogMessage(1, 5, "GET /orders/{0}"),
            new LogMessage(1, 5, "POST /cart/{0}"),
            new LogMessage(1, 2, "Message {0} was sent"),
            new LogMessage(1, 3, "Payment {0} was approved"),
            new LogMessage(1, 4, "Job {0} is finished"),
            new LogMessage(2, 5, "GET /products/{0} was answered with 404, the product doesn't exist"),
            new LogMessage(2, 1, "Query {0} took longer than expected"),
            new LogMessage(2, 2, "Message {0} couldn't be delivered and will be sent again"),
            new LogMessage(2, 0, "Product {0} was removed because memory is low"),
            new LogMessage(3, 1, "Transaction {0} was rolled back because of a deadlock"),
            new LogMessage(3, 5, "POST /cart/{0} was answered with 500, the server failed"),
            new LogMessage(3, 3, "Payment {0} failed, the bank doesn't answer"),
        };
        private const int FirstWarning = 10, FirstError = 14;   // in the array

        private DateTime startTime;                     // the time of the first record
        private int records = FirstRecords;             // records in the log
        private int shownRecords;                              // the ones the tree control shows
        private const int AllLevels = 15, AllSources = 63;
        private int levelFilter = AllLevels;            // a bit for every level and source shown
        private int sourceFilter = AllSources;
        private bool filtered;                          // some levels or sources are hidden
        private int searched;                           // records the filter was applied to
        private List<int> matches = new List<int>();    // the records it shows
        private Icon[] icons = new Icon[4];             // by level

        private static uint Ole(Color color) { return (uint)ColorTranslator.ToOle(color); }

        // The records are made up when they are needed, always the same for the same number.
        // An application would read them from a file or a database.
        private static LogRecord GetRecord(int number) {
            LogRecord entry = new LogRecord();
            long hash = ((number + 1L) * 1597334677) & 0x7FFFFFFF;
            hash = ((hash ^ (hash >> 15)) * 812015929) & 0x7FFFFFFF;
            hash = hash ^ (hash >> 13);
            int permille = (int)(hash % 1000);
            int rest = (int)(hash / 1000);
            if (permille < 6)
                entry.Message = messages[FirstError + rest % (messages.Length - FirstError)];
            else if (permille < 60)
                entry.Message = messages[FirstWarning + rest % (FirstError - FirstWarning)];
            else
                entry.Message = messages[rest % FirstWarning];
            entry.Number = 1000 + rest % 8999;
            entry.Duration = permille < 60 ? 900 + rest % 4000 : 2 + rest % 180;
            return entry;
        }

        private static string TextOf(LogRecord entry) { return string.Format(entry.Message.Text, entry.Number); }

        private string TimeOf(int number) { return startTime.AddMilliseconds((double)number * RecordTime).ToString("yyyy-MM-dd HH:mm:ss.fff"); }

        private int RecordOfItem(int index) { return filtered ? matches[index] : index; }

        // Returns the item of a record or, if the filter hides it, of the first one shown after it.
        private int ItemOfRecord(int number) {
            int index = number;
            if (filtered) {
                index = matches.BinarySearch(number);
                if (index < 0)
                    index = -index - 1;
            }
            return Math.Min(index, shownRecords - 1);
        }

        // Filters the records that were added since the last call.
        private void FilterRecords() {
            if (filtered) {
                while (searched < records) {
                    LogMessage message = GetRecord(searched).Message;
                    if ((levelFilter & (1 << message.Level)) != 0 && (sourceFilter & (1 << message.Source)) != 0)
                        matches.Add(searched);
                    ++searched;
                }
                shownRecords = matches.Count;
            } else
                shownRecords = records;
        }

        // ActiveX controls (AxHost) do not take part in the form's automatic scaling, so the form scales their positions and sizes
        protected override void ScaleControl(SizeF factor, BoundsSpecified specified) {
            base.ScaleControl(factor, specified);
            foreach (Control c in Controls)
                if (c is AxHost)
                    c.SetBounds((int)Math.Round(c.Left * factor.Width), (int)Math.Round(c.Top * factor.Height), (int)Math.Round(c.Width * factor.Width), (int)Math.Round(c.Height * factor.Height));
        }

        private void Form1_Load(object sender, EventArgs e) {
            startTime = DateTime.Now.AddMilliseconds(-(double)FirstRecords * RecordTime);
            InitTree();
            SetFilter(AllLevels, AllSources);
            axSftTree1.Items.RecalcHorizontalExtent();
            axSftTree1.Splitter.MakeOptimal();
            SelectItem(shownRecords - 1);
            ActiveControl = axSftTree1;
            timer1.Start();
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e) {
            for (int i = LevelInfo; i <= LevelError; ++i)
                icons[i].Dispose();
        }

        private void InitTree() {
            string[] titles = { "Record", "Time", "Level", "Source", "Duration", "Message" };
            int[] widths = { 70, 140, 110, 110, 65, 340 };

            // the tree control doesn't store any items, it asks for the ones it displays with the VirtualItem event
            axSftTree1.VirtualMode = true;

            // pixel values, such as column widths, are for 96 DPI
            axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch;
            axSftTree1.DarkMode = SftTreeDarkModeConstants.darkSftTreeAuto;
            axSftTree1.HighContrastMode = SftTreeHighContrastConstants.highContrastSftTreeAuto;

            for (short col = 0; col < ColCount; ++col) {
                axSftTree1.get_Column(col).WidthPix = widths[col];
                axSftTree1.get_Header(col).Text = titles[col];
                axSftTree1.get_Header(col).RemainUp = true;
            }
            axSftTree1.get_Column(ColRecord).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Header(ColRecord).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Column(ColDuration).CellHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Header(ColDuration).TextHAlign = SftTreeHAlignConstants.halignSftTreeRight;
            axSftTree1.get_Column(ColMessage).ToolTip = true;
            axSftTree1.get_Header(ColLevel).Button = SftTreeHeaderButtonConstants.headerButtonSftTreeFilter;
            axSftTree1.get_Header(ColSource).Button = SftTreeHeaderButtonConstants.headerButtonSftTreeFilter;
            axSftTree1.RowHeaders.Appearance = SftTreeRowHeaderAppearanceConstants.rowheaderSftTreeNone;
            axSftTree1.Scrollbars = SftTreeScrollbarsConstants.scrollSftTreeBoth;
            axSftTree1.Headers.Resizable = SftTreeResizeConstants.resizeSftTreeOne;
            axSftTree1.Headers.Reorderable = true;
            axSftTree1.ColumnsObj.OpenEnded = true;

            axSftTree1.ShowTruncated = true;
            axSftTree1.Items.TreeLineStyle = SftTreeTreeLineStyleConstants.treeSftTreeNone;
            axSftTree1.Items.GridStyle = SftTreeGridStyleConstants.gridSftTreeBoth;
            axSftTree1.Items.SelectStyle = SftTreeSelectStyleConstants.selectSftTreeAll;
            axSftTree1.Items.SelectionArea = SftTreeSelectionAreaConstants.selSftTreeAll;
            axSftTree1.Items.CharSearchMode = SftTreeCharSearchModeConstants.searchSftTreeNone;
            axSftTree1.Items.ScrollTips = true;         // the time while the scroll bar is dragged, see ToolTipVScroll
            axSftTree1.Items.CalcLimit = 100;           // items looked at for the best column width

            int size = axSftTree1.DPI * 16 / 96;        // the icons are loaded in the size needed at the DPI of the screen
            icons[LevelInfo] = StockIcon.Load(StockIcon.Information, size);
            icons[LevelWarning] = StockIcon.Load(StockIcon.Warning, size);
            icons[LevelError] = StockIcon.Load(StockIcon.Error, size);
            axSftTree1.VirtualImageSizes(0, 0, size, size, 0, 0, 0, 0);
        }

        // The tree control needs an item it displays.
        private void axSftTree1_VirtualItem(object sender, _DSftTreeEvents_VirtualItemEvent e) {
            int number = RecordOfItem(e.rowIndex);
            LogRecord entry = GetRecord(number);
            SftTreeItem item = e.itemObject.Item;

            item.get_Cell(ColRecord).Text = (number + 1).ToString("N0");
            item.get_Cell(ColTime).Text = TimeOf(number);
            item.get_Cell(ColLevel).Text = levelNames[entry.Message.Level];
            item.get_Cell(ColSource).Text = sourceNames[entry.Message.Source];
            item.get_Cell(ColDuration).Text = entry.Duration + " ms";
            item.get_Cell(ColMessage).Text = TextOf(entry);
            if (entry.Message.Level >= LevelInfo)
                item.get_Cell(ColLevel).Image.IconHandle = (int)icons[entry.Message.Level].Handle;
            if (entry.Message.Level == LevelError && !axSftTree1.HighContrastActive) {
                uint back = Ole(axSftTree1.DarkModeActive ? Color.FromArgb(78, 34, 34) : Color.FromArgb(255, 230, 230));
                for (short col = 0; col < ColCount; ++col)
                    item.get_Cell(col).BackColor = back;
            }
        }

        private void ShowDetails() {
            int index = axSftTree1.Items.Current;
            string text = "";
            if (index >= 0 && index < shownRecords) {
                int number = RecordOfItem(index);
                LogRecord entry = GetRecord(number);
                text = TextOf(entry) + "\r\n\r\n" + string.Format("Record {0:N0}, {1}", number + 1, TimeOf(number)) + "\r\n" +
                    string.Format("{0} from {1}, {2} ms", levelNames[entry.Message.Level], sourceNames[entry.Message.Source], entry.Duration);
            }
            textDetails.Text = text;
        }

        private void SelectItem(int index) {
            if (index >= 0) {
                axSftTree1.Items.Current = index;
                axSftTree1.get_Item(index).Selected = true;
                axSftTree1.get_Item(index).MakeVisible();
            }
            ShowDetails();
        }

        // Tells the tree control how many items there are now. It forgets the selection, so the application selects an item again.
        private void UpdateCount(int number) {
            axSftTree1.BulkUpdate = true;
            axSftTree1.VirtualCount(shownRecords);
            SelectItem(ItemOfRecord(number));
            axSftTree1.BulkUpdate = false;
            labelStatus.Text = filtered ? string.Format("{0:N0} of {1:N0} records", shownRecords, records) : string.Format("{0:N0} records", records);
        }

        // Scrolls back when a larger form has room for more records than there are below the first one displayed.
        protected override void OnResize(EventArgs e) {
            base.OnResize(e);
            if (shownRecords > 0) {
                int top = Math.Max(0, shownRecords - axSftTree1.Items.ShownComplete);
                if (axSftTree1.Items.TopIndex > top)
                    axSftTree1.Items.TopIndex = top;
            }
        }

        // Adds the records of the time that has passed, and shows the last one.
        private void timer1_Tick(object sender, EventArgs e) {
            int count = (int)((DateTime.Now - startTime).TotalMilliseconds / RecordTime);
            if (!checkFollow.Checked || count <= records)
                return;
            records = count;
            FilterRecords();
            UpdateCount(records);
        }

        private void axSftTree1_SelectionChange(object sender, EventArgs e) {
            checkFollow.Checked = false;
            ShowDetails();
        }

        private void axSftTree1_ToolTipVScroll(object sender, _DSftTreeEvents_ToolTipVScrollEvent e) {
            e.text = TimeOf(RecordOfItem(e.itemIndex));
        }

        private void axSftTree1_KeyDownEvent(object sender, _DSftTreeEvents_KeyDownEvent e) {
            if (e.keyCode == (short)Keys.F3) {
                FindNext();
                e.keyCode = 0;                          // handled
            }
        }

        private void axSftTree1_ItemDblClick(object sender, _DSftTreeEvents_ItemDblClickEvent e) {
            if (e.areaType == (short)SftTreeAreaTypeConstants.constSftTreeColumnRes) {
                if (e.colIndex >= 0)
                    axSftTree1.get_Column(e.colIndex).MakeOptimal();
                else
                    axSftTree1.Splitter.MakeOptimal();
                axSftTree1.Items.RecalcHorizontalExtent();
            }
        }

        private void axSftTree1_DarkModeChange(object sender, _DSftTreeEvents_DarkModeChangeEvent e) {
            axSftTree1.VirtualItemChanged(-1);          // the colors of all items
        }

        private void axSftTree1_HighContrastChange(object sender, _DSftTreeEvents_HighContrastChangeEvent e) {
            axSftTree1.VirtualItemChanged(-1);
        }

        private void buttonFindNext_Click(object sender, EventArgs e) {
            FindNext();
        }

        // Selects the next record whose message contains the text, and continues with the first record after the last one.
        private void FindNext() {
            string find = textFind.Text;
            if (find.Length == 0 || shownRecords == 0) {
                textFind.Focus();
                return;
            }
            checkFollow.Checked = false;
            Cursor = Cursors.WaitCursor;
            int start = Math.Max(0, axSftTree1.Items.Current), found = -1;
            for (int i = 1; i <= shownRecords; ++i) {
                int index = (start + i) % shownRecords;
                if (TextOf(GetRecord(RecordOfItem(index))).IndexOf(find, StringComparison.OrdinalIgnoreCase) >= 0) {
                    found = index;
                    break;
                }
            }
            Cursor = Cursors.Default;
            if (found >= 0)
                SelectItem(found);
            else {
                textDetails.Text = "The text was not found in the records shown.";
                axSftTree1.Announce(textDetails.Text, SftTreeAnnounceConstants.announceSftTreeWarning, true);
            }
        }

        private static int CountBits(int bits) {
            int count = 0;
            while (bits != 0) {
                bits &= bits - 1;
                ++count;
            }
            return count;
        }

        // Shows the levels and sources whose bits are set, all of them if none is.
        private void SetFilter(int levels, int sources) {
            int index = axSftTree1.Items.Current;
            int number = index >= 0 && index < shownRecords ? RecordOfItem(index) : 0;

            levelFilter = levels != 0 ? levels : AllLevels;
            sourceFilter = sources != 0 ? sources : AllSources;
            filtered = levelFilter != AllLevels || sourceFilter != AllSources;
            matches.Clear();
            searched = 0;
            FilterRecords();

            string level = "Level", source = "Source";
            if (levelFilter != AllLevels)
                level = string.Format("Level ({0} of {1})", CountBits(levelFilter), levelNames.Length);
            if (sourceFilter != AllSources)
                source = string.Format("Source ({0} of {1})", CountBits(sourceFilter), sourceNames.Length);
            axSftTree1.get_Header(ColLevel).Text = level;
            axSftTree1.get_Header(ColSource).Text = source;
            UpdateCount(number);
        }

        private void AddMenuItem(ToolStripItemCollection items, string text, int command, bool check) {
            ToolStripMenuItem item = new ToolStripMenuItem(text);
            item.Checked = check;
            item.Tag = command;
            item.Click += menuItem_Click;
            items.Add(item);
        }

        private void AddFilterItems(ToolStripItemCollection items, string[] names, int filter, int command) {
            for (int i = 0; i < names.Length; ++i)
                AddMenuItem(items, names[i], command + i, (filter & (1 << i)) != 0);
        }

        private void ShowMenu(ContextMenuStrip menu, Point pt) {
            axSftTree1.CancelMode();
            menu.Show(axSftTree1, pt);
        }

        // The filter buttons in the headers of the Level and Source columns open a menu.
        private void axSftTree1_ItemClick(object sender, _DSftTreeEvents_ItemClickEvent e) {
            int left, top, width, height;
            if (e.areaType != (short)SftTreeAreaTypeConstants.constSftTreeColumnHeaderButton)
                return;
            ContextMenuStrip menu = new ContextMenuStrip();
            if (e.colIndex == ColLevel)
                AddFilterItems(menu.Items, levelNames, levelFilter, MenuLevel);
            else
                AddFilterItems(menu.Items, sourceNames, sourceFilter, MenuSource);
            axSftTree1.get_Header(e.colIndex).GetButtonPositionPix(out left, out top, out width, out height);
            ShowMenu(menu, new Point(left, top + height));
        }

        // The context menu has the filters too, so they can be used without a mouse.
        private void axSftTree1_ContextMenuEvent(object sender, _DSftTreeEvents_ContextMenuEvent e) {
            Point pt = new Point(0, 0);
            int left, top, width, height;
            short span;
            int index = axSftTree1.Items.Current;
            if (e.x == -1 && e.y == -1) {               // Shift+F10
                if (index >= 0 && index < shownRecords) {
                    axSftTree1.get_Item(index).MakeVisible();
                    if (axSftTree1.get_Cell(index, ColTime).GetPositionPix(out left, out top, out width, out height, out span))
                        pt = new Point(left, top + height);
                }
            } else {
                pt = axSftTree1.PointToClient(Cursor.Position);
                index = axSftTree1.Items.HitTestPix(pt.X, pt.Y);
                if (index >= 0 && index < shownRecords) {
                    checkFollow.Checked = false;
                    SelectItem(index);
                }
                index = axSftTree1.Items.Current;
            }

            ContextMenuStrip menu = new ContextMenuStrip();
            if (index >= 0 && index < shownRecords) {
                LogMessage message = GetRecord(RecordOfItem(index)).Message;
                AddMenuItem(menu.Items, "Only \"" + levelNames[message.Level] + "\" &Records", MenuOnlyLevel, false);
                AddMenuItem(menu.Items, "Only Records &from \"" + sourceNames[message.Source] + "\"", MenuOnlySource, false);
                menu.Items.Add(new ToolStripSeparator());
            }
            ToolStripMenuItem levels = new ToolStripMenuItem("&Level"), sources = new ToolStripMenuItem("&Source");
            AddFilterItems(levels.DropDownItems, levelNames, levelFilter, MenuLevel);
            AddFilterItems(sources.DropDownItems, sourceNames, sourceFilter, MenuSource);
            menu.Items.Add(levels);
            menu.Items.Add(sources);
            AddMenuItem(menu.Items, "Show &All Records", MenuShowAll, false);
            menu.Items[menu.Items.Count - 1].Enabled = filtered;
            ShowMenu(menu, pt);
        }

        private void menuItem_Click(object sender, EventArgs e) {
            int command = (int)((ToolStripMenuItem)sender).Tag;
            int index = axSftTree1.Items.Current;
            if (command == MenuShowAll)
                SetFilter(AllLevels, AllSources);
            else if (command == MenuOnlyLevel)
                SetFilter(1 << GetRecord(RecordOfItem(index)).Message.Level, sourceFilter);
            else if (command == MenuOnlySource)
                SetFilter(levelFilter, 1 << GetRecord(RecordOfItem(index)).Message.Source);
            else if (command >= MenuSource)
                SetFilter(levelFilter, sourceFilter ^ (1 << (command - MenuSource)));
            else
                SetFilter(levelFilter ^ (1 << (command - MenuLevel)), sourceFilter);
        }
    }
}
