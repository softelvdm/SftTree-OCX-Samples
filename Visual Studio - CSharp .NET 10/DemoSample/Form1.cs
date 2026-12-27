// SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md.

using System;
using System.Drawing;
using System.Windows.Forms;

using AxSftTreeLib80;
using SftTreeLib80;

namespace DemoSample
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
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

        private readonly bool darkForm = Application.IsDarkModeEnabled;

        // Windows Forms chooses light or dark when the program starts and keeps it, so with "Auto" the control uses the form's mode
        private void SetDarkMode(SftTreeDarkModeConstants mode) {
            if (mode == SftTreeDarkModeConstants.darkSftTreeAuto)
                mode = darkForm ? SftTreeDarkModeConstants.darkSftTreeOn : SftTreeDarkModeConstants.darkSftTreeOff;
            axSftTree1.DarkMode = mode;
        }

        private void InitTree() {
            string[] titles = { "Task", "Owner", "Due", "Status", "Progress" };
            int[] widths = { 130, 82, 78, 90, 70 };

            // pixel values, such as column widths, are for 96 DPI
            axSftTree1.PixelScaling = SftTreeScalingConstants.scalingSftTreeStretch;
            SetDarkMode(SftTreeDarkModeConstants.darkSftTreeAuto);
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
            comboDarkMode.SelectedIndex = (int)SftTreeDarkModeConstants.darkSftTreeAuto;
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
            boldFont = OleFont.ToIFontDisp(new Font(axSftTree1.Font, FontStyle.Bold));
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
                SetDarkMode((SftTreeDarkModeConstants)comboDarkMode.SelectedIndex);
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

    // AxHost knows how to turn a font into the OLE font object the control takes.
    internal class OleFont : AxHost
    {
        private OleFont() : base("") { }
        public static stdole.IFontDisp ToIFontDisp(Font font) { return (stdole.IFontDisp)GetIFontDispFromFont(font); }
    }
}
