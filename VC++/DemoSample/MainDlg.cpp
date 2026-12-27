/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/
/* SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md. */

#include "stdafx.h"
#include "MainDlg.h"

#ifdef _DEBUG
#undef THIS_FILE
static char BASED_CODE THIS_FILE[] = __FILE__;
#endif

enum { COL_TASK, COL_OWNER, COL_DUE, COL_STATUS, COL_PROGRESS, COLUMNS };

#define WM_APP_LAYOUT               (WM_APP + 1)

#ifndef WM_DPICHANGED
#define WM_DPICHANGED               0x02E0
#endif

/////////////////////////////////////////////////////////////////////////////
// Data

static TASK g_tasks[] = {
    { 0, _T("Contoso Website"), _T("Anna Berg") },
    { 1, _T("Planning"), _T("Anna Berg") },
    { 2, _T("Collect requirements"), _T("Anna Berg"), -41, 100 },
    { 2, _T("Interview customers"), _T("Marco Silva"), -34, 100 },
    { 2, _T("Approve budget"), _T("Joan Keller"), -30, 100 },
    { 1, _T("Design"), _T("Priya Nair") },
    { 2, _T("Page layouts"), _T("Priya Nair"), -12, 100 },
    { 2, _T("Icons and photos"), _T("Priya Nair"), -3, 70 },
    { 2, _T("Accessibility review"), _T("Tom Becker"), 6, 25 },
    { 1, _T("Development"), _T("Marco Silva") },
    { 2, _T("Product catalog"), _T("Marco Silva"), 9, 60 },
    { 2, _T("Shopping cart"), _T("Li Wei"), 16, 35 },
    { 2, _T("Payment service"), _T("Li Wei"), 23, 0 },
    { 0, _T("Fabrikam Annual Report"), _T("Joan Keller") },
    { 1, _T("Financial statements"), _T("Joan Keller") },
    { 2, _T("Income statement"), _T("Joan Keller"), -5, 100 },
    { 2, _T("Balance sheet"), _T("Joan Keller"), -2, 85 },
    { 2, _T("Notes and disclosures"), _T("Omar Haddad"), 4, 40 },
    { 1, _T("Letter to shareholders"), _T("Omar Haddad"), 8, 10 },
    { 1, _T("Print and distribute"), _T("Tom Becker"), 28, 0 },
    { 0, _T("Northwind Warehouse Move"), _T("Tom Becker") },
    { 1, _T("Inventory"), _T("Li Wei") },
    { 2, _T("Count stock"), _T("Li Wei"), -8, 100 },
    { 2, _T("Label shelves"), _T("Omar Haddad"), 2, 50 },
    { 1, _T("Moving company"), _T("Tom Becker") },
    { 2, _T("Compare quotes"), _T("Tom Becker"), -15, 100 },
    { 2, _T("Sign contract"), _T("Tom Becker"), -1, 0 },
    { 1, _T("Moving day"), _T("Tom Becker"), 35, 0 },
};

// the progress bars are dimmed, so the text on them stays readable
static const struct {
    LPCTSTR lpszText;
    COLORREF color, bar, barDark;
} g_status[] = {
    { _T("Not started"), RGB(138, 138, 138), RGB(225, 225, 225), RGB(70, 70, 70) },
    { _T("In progress"), RGB(40, 130, 220), RGB(185, 217, 249), RGB(24, 78, 130) },
    { _T("Late"), RGB(215, 65, 65), RGB(250, 205, 205), RGB(125, 40, 40) },
    { _T("Done"), RGB(50, 150, 70), RGB(195, 232, 203), RGB(28, 92, 44) },
};

static int GetStatus(const TASK& task)
{
    if (task.progress >= 100)
        return 3;
    if (task.due < 0)
        return 2;
    return task.progress > 0 ? 1 : 0;
}

static CString FormatDueDate(int days)
{
    return (COleDateTime::GetCurrentTime() + COleDateTimeSpan(days, 0, 0, 0)).Format(VAR_DATEVALUEONLY);
}

/////////////////////////////////////////////////////////////////////////////
// Options

static LPCTSTR g_modes[] = { _T("Off"), _T("On"), _T("Auto") };

static LPCTSTR g_treeLines[] = { _T("Automatic"), _T("None"), _T("Solid"), _T("Dotted"), _T("Dotted, all levels") };
static const SftTreeTreeLineStyleConstants g_treeLineStyles[] = {
    treeSftTreeAutomatic0, treeSftTreeNone, treeSftTreeShown, treeSftTreeDotted, treeSftTreeDotted0,
};

static LPCTSTR g_buttons[] = { _T("Windows Explorer"), _T("Windows theme"), _T("Simple"), _T("Standard"), _T("Large"), _T("None") };
static const SftTreeButtonAppearanceConstants g_buttonLooks[] = {
    buttonsSftTreeAutoThemeVista, buttonsSftTreeAutoTheme, buttonsSftTreeSimple, buttonsSftTreeClassicSmall, buttonsSftTreeClassicLarge,
};

static LPCTSTR g_grids[] = { _T("None"), _T("Horizontal"), _T("Vertical"), _T("Both"), _T("Horizontal, dotted"), _T("Both, dotted") };
static const SftTreeGridStyleConstants g_gridStyles[] = {
    gridSftTreeNone, gridSftTreeHorz, gridSftTreeVert, gridSftTreeBoth, gridSftTreeHorzDot, gridSftTreeBothDot,
};

static LPCTSTR g_selections[] = { _T("Entire item"), _T("First cell"), _T("Text only"), _T("First cell, full width") };
static const SftTreeSelectStyleConstants g_selectStyles[] = {
    selectSftTreeAll, selectSftTreeCell1, selectSftTreeText, selectSftTreeCell1Full,
};

static LPCTSTR g_noFocus[] = { _T("Selection"), _T("Frame"), _T("Nothing") };
static LPCTSTR g_highlights[] = { _T("None"), _T("First column"), _T("All columns") };

static LPCTSTR g_rowHeaders[] = { _T("None"), _T("Numbers"), _T("Numbers, buttons") };
static const SftTreeRowHeaderAppearanceConstants g_rowHeaderLooks[] = {
    rowheaderSftTreeNone, rowheaderSftTreeTextCnt1, rowheaderSftTreeButtonCnt1,
};

static const CDialogLayout::ANCHOR g_anchors[] = {
    { IDC_TREE, 0, 0, 100, 100 },
    { IDC_SELECTION, 0, 100, 100, 100 },
    { IDC_HELPTEXT, 0, 100, 100, 100 },
    { IDCANCEL, 100, 100, 100, 100 },
    { 0, 100, 0, 100, 0 },              // the options
};

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

BEGIN_MESSAGE_MAP(CMainDlg, CDialog)
    ON_CONTROL_RANGE(CBN_SELCHANGE, IDC_DARKMODE, IDC_ROWHEADERS, OnOption)
    ON_CONTROL_RANGE(BN_CLICKED, IDC_HEADERS, IDC_THEMES, OnOption)
    ON_BN_CLICKED(IDC_EXPANDALL, OnExpandAll)
    ON_BN_CLICKED(IDC_COLLAPSEALL, OnCollapseAll)
    ON_BN_CLICKED(IDC_FITCOLUMNS, OnFitColumns)
    ON_WM_DESTROY()
    ON_WM_SIZE()
    ON_WM_GETMINMAXINFO()
    ON_MESSAGE(WM_DPICHANGED, OnDpiChanged)
    ON_MESSAGE(WM_APP_LAYOUT, OnAppLayout)
END_MESSAGE_MAP()

BEGIN_EVENTSINK_MAP(CMainDlg, CDialog)
    ON_EVENT(CMainDlg, IDC_TREE, 34 /* SelectionChange */, OnTreeSelectionChange, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 4 /* ItemClick */, OnTreeItemClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 5 /* ItemDblClick */, OnTreeItemDblClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_KEYPRESS, OnTreeKeyPress, VTS_PI2)
    ON_EVENT(CMainDlg, IDC_TREE, 52 /* DarkModeChange */, OnTreeColorsChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 53 /* HighContrastChange */, OnTreeColorsChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 54 /* DPIChanged */, OnTreeDPIChanged, VTS_I4)
END_EVENTSINK_MAP()

CMainDlg::CMainDlg(CWnd* pParent) : CDialog(CMainDlg::IDD, pParent), m_DefaultOddColor(0)
{
    m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
    memset(m_hIcons, 0, sizeof(m_hIcons));
}

BOOL CMainDlg::OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
    // Route through SftDarkMode first so it can handle WM_CTLCOLOR*, WM_ERASEBKGND, etc.
    INT_PTR dmResult;
    if (SftDarkMode_HandleDialogMessage(m_hWnd, message, wParam, lParam, &dmResult)) {
        if (pResult) *pResult = dmResult;
        return TRUE;
    }
    return CDialog::OnWndMsg(message, wParam, lParam, pResult);
}

BOOL CMainDlg::OnInitDialog()
{
    CDialog::OnInitDialog();
    SetIcon(m_hIcon, TRUE);
    SetIcon(m_hIcon, FALSE);

    m_Tree = GetDlgItem(IDC_TREE)->GetControlUnknown();
    ASSERT(m_Tree != NULL);
    InitTree();
    InitOptions();
    m_Tree->Items->Current = 0;
    m_Tree->Item[0]->Selected = VARIANT_TRUE;
    ShowSelection();

    SftDarkMode_ApplyToDialog(m_hWnd);
    m_Layout.Init(this, g_anchors, m_Tree->DPI);
    CenterWindow();
    return TRUE;
}

void CMainDlg::OnOK()
{
    // the Enter key doesn't close the dialog
}

void CMainDlg::OnDestroy()
{
    m_Tree = NULL;
    m_BoldFont = NULL;
    CDialog::OnDestroy();
    for (int i = 0; i < 3; ++i)
        if (m_hIcons[i])
            DestroyIcon(m_hIcons[i]);
}

void CMainDlg::OnSize(UINT type, int cx, int cy)
{
    CDialog::OnSize(type, cx, cy);
    if (m_Tree)
        OnAppLayout(0, 0);
}

void CMainDlg::OnGetMinMaxInfo(MINMAXINFO* lpInfo)
{
    CDialog::OnGetMinMaxInfo(lpInfo);
    if (m_Tree)
        m_Layout.GetMinSize(m_Tree->DPI, lpInfo->ptMinTrackSize);
}

LRESULT CMainDlg::OnDpiChanged(WPARAM wParam, LPARAM lParam)
{
    PostMessage(WM_APP_LAYOUT);         // after Windows has moved the controls
    return Default();
}

LRESULT CMainDlg::OnAppLayout(WPARAM wParam, LPARAM lParam)
{
    m_Layout.Apply(m_Tree->DPI);
    return 0;
}

void CMainDlg::InitTree()
{
    static const struct { LPCTSTR lpszTitle; long width; } columns[COLUMNS] = {
        { _T("Task"), 130 }, { _T("Owner"), 82 }, { _T("Due"), 78 }, { _T("Status"), 90 }, { _T("Progress"), 70 },
    };

    // pixel values, such as column widths, are for 96 DPI
    m_Tree->PixelScaling = scalingSftTreeStretch;
    m_Tree->DarkMode = darkSftTreeAuto;
    m_Tree->HighContrastMode = highContrastSftTreeAuto;

    m_Tree->ColumnsObj->Count = COLUMNS;
    for (short col = 0; col < COLUMNS; ++col) {
        m_Tree->Column[col]->WidthPix = columns[col].width;
        m_Tree->Column[col]->MinWidthPix = 30;
        m_Tree->Header[col]->Text = columns[col].lpszTitle;
    }
    m_Tree->Column[COL_PROGRESS]->CellHAlign = halignSftTreeRight;
    m_Tree->Header[COL_PROGRESS]->TextHAlign = halignSftTreeRight;
    m_Tree->Footer[COL_PROGRESS]->TextHAlign = halignSftTreeRight;
    m_Tree->ColumnsObj->OpenEnded = VARIANT_FALSE;
    m_Tree->Headers->Resizable = resizeSftTreeOne;

    // clicks on the expand/collapse buttons and the arrow keys expand and collapse the items
    m_Tree->AutoRespond = VARIANT_TRUE;
    m_Tree->ButtonStyle = buttonsSftTreeAll;
    m_Tree->MouseOverTransitionEffect = transitionSftTreeNone;
    m_Tree->ShowTruncated = VARIANT_TRUE;
    m_Tree->Items->SelectionArea = selSftTreeAll;
    m_Tree->Items->CharSearchMode = searchSftTreeAllChars2;
    // keys for what the mouse does on headers, check boxes and tooltips
    m_Tree->CommandKeys = keySftTreeAll;
    m_DefaultOddColor = m_Tree->Items->BackColorOdd;
    LoadResources();

    m_Tree->BulkUpdate = VARIANT_TRUE;
    for (int i = 0; i < _countof(g_tasks); ++i) {
        long index = m_Tree->Items->Add(g_tasks[i].lpszTask);
        ISftTreeItemPtr item = m_Tree->Item[index];
        item->Level = g_tasks[i].level;
        item->Data = i;
        item->Cell[COL_OWNER]->Text = g_tasks[i].lpszOwner;
    }
    m_Tree->BulkUpdate = VARIANT_FALSE;
}

void CMainDlg::FillCombo(int id, LPCTSTR* lpszItems, int count, int sel)
{
    CComboBox* pCombo = (CComboBox*) GetDlgItem(id);
    for (int i = 0; i < count; ++i)
        pCombo->AddString(lpszItems[i]);
    pCombo->SetCurSel(sel);
}

void CMainDlg::InitOptions()
{
    FillCombo(IDC_DARKMODE, g_modes, _countof(g_modes), m_Tree->DarkMode);
    FillCombo(IDC_HIGHCONTRAST, g_modes, _countof(g_modes), m_Tree->HighContrastMode);
    FillCombo(IDC_TREELINES, g_treeLines, _countof(g_treeLines), 0);
    FillCombo(IDC_BUTTONS, g_buttons, _countof(g_buttons), 0);
    FillCombo(IDC_GRID, g_grids, _countof(g_grids), 1);
    FillCombo(IDC_SELSTYLE, g_selections, _countof(g_selections), 0);
    FillCombo(IDC_NOFOCUS, g_noFocus, _countof(g_noFocus), 0);
    FillCombo(IDC_HIGHLIGHT, g_highlights, _countof(g_highlights), 2);
    FillCombo(IDC_ROWHEADERS, g_rowHeaders, _countof(g_rowHeaders), 0);
    for (int id = IDC_HEADERS; id <= IDC_THEMES; ++id)
        CheckDlgButton(id, id == IDC_ALTERNATE ? BST_UNCHECKED : BST_CHECKED);

    for (int id = IDC_DARKMODE; id <= IDC_ROWHEADERS; ++id)
        OnOption(id);
    for (int id = IDC_HEADERS; id <= IDC_THEMES; ++id)
        OnOption(id);
    SetDlgItemText(IDC_HELPTEXT, _T("Click a column header to sort by it, and drag headers to move or resize columns. A click on a check box or ")
        _T("the Space key marks a task, or all tasks of a parent item, as done. Double-click the edge of a header to fit its column."));
}

/////////////////////////////////////////////////////////////////////////////
// Pictures and Fonts

// Pictures are loaded in the size needed at the DPI of the monitor.
int CMainDlg::ForDpi(int pixels)
{
    return MulDiv(pixels, m_Tree->DPI, 96);
}

// Windows' own icons are available in every size, so they are sharp at any DPI.
static HICON LoadStockIcon(SHSTOCKICONID id, int size)
{
    SHSTOCKICONINFO info;
    HICON hIcon = NULL;

    memset(&info, 0, sizeof(info));
    info.cbSize = sizeof(info);
    if (SUCCEEDED(SHGetStockIconInfo(id, SHGSI_ICONLOCATION, &info)))
        SHDefExtractIconW(info.szPath, info.iIcon, 0, &hIcon, NULL, (UINT) size);
    return hIcon;
}

// Loads the pictures and the bold font for the monitor that shows the control.
void CMainDlg::LoadResources()
{
    static const SHSTOCKICONID ids[3] = { SIID_FOLDER, SIID_FOLDEROPEN, SIID_DOCNOASSOC };
    HICON hOldIcons[3] = { m_hIcons[0], m_hIcons[1], m_hIcons[2] };
    long dpi = m_Tree->DPI;

    for (int i = 0; i < 3; ++i)
        m_hIcons[i] = LoadStockIcon(ids[i], ForDpi(16));
    if (IsDlgButtonChecked(IDC_PICTURES))
        ShowPictures(TRUE);
    for (int i = 0; i < 3; ++i)
        if (hOldIcons[i])
            DestroyIcon(hOldIcons[i]);

    // font objects have the size for the primary monitor
    IFontPtr font, bold;
    IFontDispPtr(m_Tree->GetFont(), false).QueryInterface(__uuidof(IFont), &font);
    if (font != NULL && SUCCEEDED(font->Clone(&bold))) {
        CClientDC dc(NULL);
        CY size;
        bold->get_Size(&size);
        size.int64 = size.int64 * dpi / dc.GetDeviceCaps(LOGPIXELSY);
        bold->put_Size(size);
        bold->put_Bold(TRUE);
        m_BoldFont = bold;
    }
}

void CMainDlg::ShowPictures(BOOL fShow)
{
    ISftPictureObjectPtr pictures[3] = { m_Tree->Items->ItemImageExpandable, m_Tree->Items->ItemImageExpanded, m_Tree->Items->ItemImageLeaf };
    for (int i = 0; i < 3; ++i) {
        pictures[i]->Clear();
        if (fShow)
            pictures[i]->IconHandle = (LONG_PTR) m_hIcons[i];
    }
}

/////////////////////////////////////////////////////////////////////////////
// Items

TASK& CMainDlg::GetTask(long index)
{
    return g_tasks[m_Tree->Item[index]->Data];
}

// Shows a task's data in its item.
void CMainDlg::ShowTask(long index)
{
    const TASK& task = GetTask(index);
    ISftTreeItemPtr item = m_Tree->Item[index];
    BOOL fParent = item->DependentCount > 0;
    int status = GetStatus(task);
    CString text;

    // sorting uses the cells' Data property where the order of the texts isn't the right one
    ISftTreeCellPtr cell = item->Cell[COL_DUE];
    cell->Text = (LPCTSTR) FormatDueDate(task.due);
    cell->Data = task.due;

    cell = item->Cell[COL_STATUS];
    cell->Text = g_status[status].lpszText;
    cell->Data = status;
    if (IsDlgButtonChecked(IDC_STATUSCOLORS)) {
        cell->Image->Width = ForDpi(9);
        cell->Image->Height = ForDpi(9);
        cell->Image->SetColorSample(g_status[status].color, g_status[status].color);
    } else
        cell->Image->Clear();

    cell = item->Cell[COL_PROGRESS];
    text.Format(_T("%d%%"), task.progress);
    cell->Text = (LPCTSTR) text;
    cell->Data = task.progress;
    cell->ProgressMax = IsDlgButtonChecked(IDC_PROGRESS) ? 100 : 0;
    cell->ProgressValue = task.progress;
    cell->ProgressColor = m_Tree->DarkModeActive ? g_status[status].barDark : g_status[status].bar;
    cell->ProgressColorEnd = cell->ProgressColor;

    BOOL fBold = fParent && IsDlgButtonChecked(IDC_BOLDPARENTS);
    for (short col = 0; col < COLUMNS; ++col)
        item->Cell[col]->PutRefFont(fBold ? m_BoldFont.GetInterfacePtr() : NULL);

    if (!IsDlgButtonChecked(IDC_CHECKBOXES))
        item->LabelImage->Clear();
    else {
        item->LabelImage->Width = ForDpi(14);
        item->LabelImage->Height = ForDpi(14);
        if (task.progress >= 100)
            item->LabelImage->Appearance = sftImageCheckboxYes;
        else if (fParent && task.progress > 0)
            item->LabelImage->Appearance = sftImageCheckboxUnknown;
        else
            item->LabelImage->Appearance = sftImageCheckboxNo;
    }
}

// Calculates the parent items from their tasks, from the last item to the first, so children come before their parents.
void CMainDlg::UpdateItems()
{
    int tasks = 0, done = 0, total = 0;
    CString text;

    m_Tree->BulkUpdate = VARIANT_TRUE;
    for (long index = m_Tree->Items->Count - 1; index >= 0; --index) {
        TASK& task = GetTask(index);
        long child = m_Tree->Item[index]->FirstDependent;
        if (child >= 0) {
            int count = 0, progress = 0, due = INT_MIN;
            for ( ; child >= 0; child = m_Tree->Item[child]->NextSibling) {
                progress += GetTask(child).progress;
                due = max(due, GetTask(child).due);
                ++count;
            }
            task.progress = progress / count;
            task.due = due;
        } else {
            ++tasks;
            total += task.progress;
            if (task.progress >= 100)
                ++done;
        }
        ShowTask(index);
    }
    text.Format(_T("%d tasks"), tasks);
    m_Tree->Footer[COL_TASK]->Text = (LPCTSTR) text;
    text.Format(_T("%d done"), done);
    m_Tree->Footer[COL_STATUS]->Text = (LPCTSTR) text;
    text.Format(_T("%d%%"), total / tasks);
    m_Tree->Footer[COL_PROGRESS]->Text = (LPCTSTR) text;
    m_Tree->BulkUpdate = VARIANT_FALSE;
}

// Colors set by the application are used as given in dark mode too, so there is one for each mode.
void CMainDlg::UpdateColors()
{
    COLORREF color = m_Tree->DarkModeActive ? RGB(41, 41, 41) : RGB(244, 247, 250);
    m_Tree->Items->BackColorOdd = IsDlgButtonChecked(IDC_ALTERNATE) ? color : m_DefaultOddColor;
    UpdateItems();
}

// A check box marks a task, or all tasks of a parent item, as done or not started.
void CMainDlg::ToggleDone(long index)
{
    if (index < 0)
        return;
    int progress = GetTask(index).progress >= 100 ? 0 : 100;
    long last = index + m_Tree->Item[index]->DependentAllCount;
    for (long i = index; i <= last; ++i)
        GetTask(i).progress = progress;
    UpdateItems();
    ShowSelection();
}

void CMainDlg::ShowSelection()
{
    CString text = _T("Selected: (none)");
    long index = m_Tree->Items->Current;
    if (index >= 0) {
        const TASK& task = GetTask(index);
        text.Format(_T("Selected: %s, %s, due %s, %s, %d%%"), task.lpszTask, task.lpszOwner, (LPCTSTR) FormatDueDate(task.due),
            g_status[GetStatus(task)].lpszText, task.progress);
    }
    SetDlgItemText(IDC_SELECTION, text);
}

// SortDependents sorts one level, so it is called for every parent item.
void CMainDlg::SortTasks(long parent, short col, SftTreeSortTypeConstants order)
{
    m_Tree->Items->SortDependents(parent, col, order);
    long child = parent < 0 ? 0 : m_Tree->Item[parent]->FirstDependent;
    for ( ; child >= 0; child = m_Tree->Item[child]->NextSibling)
        if (m_Tree->Item[child]->DependentCount > 0)
            SortTasks(child, col, order);
}

// The control has updated the sort indicators when it reports the click.
void CMainDlg::SortByColumn()
{
    short col = m_Tree->Headers->SortedColumn;
    if (col < 0)
        return;
    BOOL fAscending = m_Tree->Header[col]->SortIndicator == sortIndicatorSftTreeAscending;
    SftTreeSortTypeConstants order;
    if (col >= COL_DUE)
        order = fAscending ? sortSftTreeAscCellItemData : sortSftTreeDscCellItemData;
    else
        order = fAscending ? sortSftTreeAscending : sortSftTreeDescending;

    // sorting drops the selection, so the same task is selected again afterwards
    long current = m_Tree->Items->Current;
    long id = current >= 0 ? m_Tree->Item[current]->ID : 0;
    m_Tree->BulkUpdate = VARIANT_TRUE;
    SortTasks(-1, col, order);
    m_Tree->BulkUpdate = VARIANT_FALSE;
    if (current >= 0) {
        current = m_Tree->Items->ItemIndex[id];
        m_Tree->Items->Current = current;
        m_Tree->Item[current]->Selected = VARIANT_TRUE;
        m_Tree->Item[current]->MakeVisible();
    }
}

/////////////////////////////////////////////////////////////////////////////
// Options

void CMainDlg::OnOption(UINT id)
{
    int sel = id >= IDC_DARKMODE && id <= IDC_ROWHEADERS ? max(0, ((CComboBox*) GetDlgItem(id))->GetCurSel()) : 0;
    BOOL fChecked = IsDlgButtonChecked(id);
    VARIANT_BOOL vbChecked = fChecked ? VARIANT_TRUE : VARIANT_FALSE;
    ISftTreeItemsPtr items = m_Tree->Items;

    switch (id) {
    case IDC_DARKMODE:
        m_Tree->DarkMode = (SftTreeDarkModeConstants) sel;
        UpdateColors();
        break;
    case IDC_HIGHCONTRAST:
        m_Tree->HighContrastMode = (SftTreeHighContrastConstants) sel;
        UpdateColors();
        break;
    case IDC_TREELINES:
        items->TreeLineStyle = g_treeLineStyles[sel];
        break;
    case IDC_BUTTONS:
        m_Tree->ButtonStyle = sel < _countof(g_buttonLooks) ? buttonsSftTreeAll : buttonsSftTreeNone;
        if (sel < _countof(g_buttonLooks))
            m_Tree->ButtonAppearance = g_buttonLooks[sel];
        break;
    case IDC_GRID:
        items->GridStyle = g_gridStyles[sel];
        break;
    case IDC_SELSTYLE:
        items->SelectStyle = g_selectStyles[sel];
        break;
    case IDC_NOFOCUS:
        items->NoFocusStyle = (SftTreeNoFocusStyleConstants) sel;
        break;
    case IDC_HIGHLIGHT:
        items->FlybyHighlightStyle = (SftTreeFlybyHighlightStyleConstants) sel;
        break;
    case IDC_ROWHEADERS:
        m_Tree->RowHeaders->Appearance = g_rowHeaderLooks[sel];
        m_Tree->RowHeaders->MakeOptimal();
        items->RecalcHorizontalExtent();
        break;
    case IDC_HEADERS:
        m_Tree->Headers->Appearance = fChecked ? headerSftTreeButton : headerSftTreeNone;
        break;
    case IDC_FOOTERS:
        m_Tree->Footers->Appearance = fChecked ? headerSftTreeButton : headerSftTreeNone;
        break;
    case IDC_PICTURES:
        ShowPictures(fChecked);
        break;
    case IDC_CHECKBOXES:
    case IDC_STATUSCOLORS:
    case IDC_PROGRESS:
    case IDC_BOLDPARENTS:
        UpdateItems();
        break;
    case IDC_ALTERNATE:
        UpdateColors();
        break;
    case IDC_REORDER:
        m_Tree->Headers->Reorderable = vbChecked;
        break;
    case IDC_SORT:
        m_Tree->Headers->ClearSortIndicators();
        m_Tree->Headers->SortIndicators = fChecked ? headerSortIndicatorsSftTreeAuto : headerSortIndicatorsSftTreeNone;
        break;
    case IDC_TOOLTIPS:
        for (short col = 0; col < COLUMNS; ++col)
            m_Tree->Column[col]->ToolTip = vbChecked;
        items->ScrollTips = vbChecked;
        break;
    case IDC_THEMES:
        m_Tree->UseThemes = vbChecked;
        break;
    }
}

void CMainDlg::OnExpandAll()
{
    m_Tree->Items->Expand(VARIANT_FALSE, VARIANT_TRUE);
}

void CMainDlg::OnCollapseAll()
{
    m_Tree->Items->Collapse(VARIANT_FALSE);
}

void CMainDlg::OnFitColumns()
{
    m_Tree->ColumnsObj->MakeOptimal();
    m_Tree->RowHeaders->MakeOptimal();
    m_Tree->Items->RecalcHorizontalExtent();
}

/////////////////////////////////////////////////////////////////////////////
// Events of the tree control

void CMainDlg::OnTreeSelectionChange()
{
    ShowSelection();
}

void CMainDlg::OnTreeItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    if (Button != constSftTreeLeftButton)
        return;
    switch (AreaType) {
    case constSftTreeLabel:
        ToggleDone(ItemIndex);
        break;
    case constSftTreeColumnHeader:
        if (IsDlgButtonChecked(IDC_SORT))
            SortByColumn();
        break;
    }
}

// The second click of a double-click is reported as ItemDblClick instead of ItemClick.
void CMainDlg::OnTreeItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    if (AreaType == constSftTreeColumnRes) {
        m_Tree->Column[ColIndex]->MakeOptimal();
        m_Tree->Items->RecalcHorizontalExtent();
    } else
        OnTreeItemClick(ItemIndex, ColIndex, AreaType, Button, Shift);
}

void CMainDlg::OnTreeKeyPress(short* KeyAscii)
{
    if (*KeyAscii == VK_SPACE && IsDlgButtonChecked(IDC_CHECKBOXES)) {
        ToggleDone(m_Tree->Items->Current);
        *KeyAscii = 0;                  // handled
    }
}

// Windows switched between light and dark mode or to a contrast theme
void CMainDlg::OnTreeColorsChange(BOOL Active)
{
    if (m_Tree)
        UpdateColors();
}

// The dialog moved to a monitor with another DPI. The event also occurs while the dialog is created.
void CMainDlg::OnTreeDPIChanged(long DPI)
{
    if (m_Tree) {
        // all pictures of a kind have the same size, so the old ones go first
        m_Tree->Items->ClearItemImages();
        m_Tree->Items->ClearCellImages();
        m_Tree->Items->ClearLabelImages();
        LoadResources();
        UpdateItems();
    }
}
