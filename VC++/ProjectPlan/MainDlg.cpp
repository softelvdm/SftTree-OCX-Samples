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

enum { COL_TASK, COL_OWNER, COL_START, COL_DAYS, COL_FINISH, COL_DONE, COLUMNS };
enum { LEVEL_PROJECT, LEVEL_PHASE, LEVEL_TASK };

#define WM_APP_LAYOUT               (WM_APP + 1)

#ifndef WM_DPICHANGED
#define WM_DPICHANGED               0x02E0
#endif

/////////////////////////////////////////////////////////////////////////////
// Data

static const struct {
    LPCTSTR lpszName;
    COLORREF color;
} g_owners[] = {
    { _T("Anna Berg"), RGB(40, 130, 220) },
    { _T("Joan Keller"), RGB(150, 90, 200) },
    { _T("Li Wei"), RGB(30, 150, 140) },
    { _T("Marco Silva"), RGB(220, 120, 30) },
    { _T("Priya Nair"), RGB(205, 70, 120) },
};

static const struct {
    short level;
    LPCTSTR lpszName;
    int owner;
    int start, days, done;              // start in days from today, done in percent
} g_plan[] = {
    { 0, _T("Contoso Website"), 0 },
    { 1, _T("Planning"), 0 },
    { 2, _T("Collect requirements"), 0, -21, 8, 100 },
    { 2, _T("Interview customers"), 3, -17, 7, 100 },
    { 2, _T("Approve budget"), 1, -10, 3, 100 },
    { 1, _T("Design"), 4 },
    { 2, _T("Page layouts"), 4, -8, 7, 80 },
    { 2, _T("Icons and photos"), 4, -1, 8, 20 },
    { 2, _T("Accessibility review"), 2, 7, 5 },
    { 1, _T("Development"), 3 },
    { 2, _T("Product catalog"), 3, -4, 14, 35 },
    { 2, _T("Shopping cart"), 2, 10, 12 },
    { 2, _T("Payment service"), 2, 20, 9 },
    { 1, _T("Launch"), 1 },
    { 2, _T("Load test"), 3, 29, 4 },
    { 2, _T("Announcement"), 1, 31, 3 },
    { 2, _T("Go live"), 0, 34, 1 },
    { 0, _T("Office Move"), 1 },
    { 1, _T("Preparation"), 1 },
    { 2, _T("Compare quotes"), 1, -6, 5, 100 },
    { 2, _T("Sign contract"), 1, -1, 3, 50 },
    { 1, _T("Moving"), 0 },
    { 2, _T("Pack"), 0, 15, 4 },
    { 2, _T("Move"), 3, 19, 2 },
};

static long Today()
{
    return (long) COleDateTime::GetCurrentTime().m_dt;
}

static CString FormatDay(long day)
{
    return COleDateTime((DATE) day).Format(VAR_DATEVALUEONLY);
}

static CString FormatNumber(long number, LPCTSTR lpszFormat = _T("%d"))
{
    CString text;
    text.Format(lpszFormat, number);
    return text;
}

static const CDialogLayout::ANCHOR g_anchors[] = {
    { IDC_TREE, 0, 0, 100, 100 },
    { IDC_HELPTEXT, 0, 100, 100, 100 },
    { IDC_STATUS, 0, 100, 100, 100 },
    { IDC_VALUE, 0, 0, 0, 0 },
    { IDC_OWNER, 0, 0, 0, 0 },
    { IDC_START, 0, 0, 0, 0 },
    { 0, 100, 100, 100, 100 },          // the buttons
};

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

BEGIN_MESSAGE_MAP(CMainDlg, CDialog)
    ON_BN_CLICKED(IDC_NEWTASK, OnNewTask)
    ON_BN_CLICKED(IDC_DELETETASK, OnDeleteTask)
    ON_BN_CLICKED(IDC_EXPANDALL, OnExpandAll)
    ON_BN_CLICKED(IDC_COLLAPSEALL, OnCollapseAll)
    ON_WM_DESTROY()
    ON_WM_SIZE()
    ON_WM_GETMINMAXINFO()
    ON_MESSAGE(WM_DPICHANGED, OnDpiChanged)
    ON_MESSAGE(WM_APP_LAYOUT, OnAppLayout)
END_MESSAGE_MAP()

BEGIN_EVENTSINK_MAP(CMainDlg, CDialog)
    ON_EVENT(CMainDlg, IDC_TREE, 4 /* ItemClick */, OnTreeItemClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 5 /* ItemDblClick */, OnTreeItemDblClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 13 /* ItemClickAgain */, OnTreeItemClickAgain, VTS_I4 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_KEYDOWN, OnTreeKeyDown, VTS_PI2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 14 /* AutoDragging */, OnTreeAutoDragging, VTS_I4 VTS_I2 VTS_I2 VTS_PBOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 15 /* AutoEndDragging */, OnTreeAutoEndDragging, VTS_I4 VTS_I2 VTS_I2 VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 44 /* EditAllowed */, OnTreeEditAllowed, VTS_I4 VTS_I2 VTS_PBOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 38 /* EditInitializing */, OnTreeEditInitializing, VTS_PI4 VTS_PVARIANT VTS_I4 VTS_I2 VTS_PI4 VTS_PI4 VTS_PI4 VTS_PI4)
    ON_EVENT(CMainDlg, IDC_TREE, 43 /* EditNavigating */, OnTreeEditNavigating, VTS_I4 VTS_I2 VTS_I4 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 37 /* EditValidate */, OnTreeEditValidate, VTS_I4 VTS_VARIANT VTS_I4 VTS_I2 VTS_PBOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 36 /* EditEnding */, OnTreeEditEnding, VTS_I4 VTS_VARIANT VTS_I4 VTS_I2 VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 40 /* EditEnded */, OnTreeEditEnded, VTS_BOOL VTS_I4 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 52 /* DarkModeChange */, OnTreeColorsChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 53 /* HighContrastChange */, OnTreeColorsChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 54 /* DPIChanged */, OnTreeDPIChanged, VTS_I4)
END_EVENTSINK_MAP()

CMainDlg::CMainDlg(CWnd* pParent) : CDialog(CMainDlg::IDD, pParent), m_pEditor(NULL), m_EditColumn(COL_TASK), m_fChanged(FALSE), m_DefaultColor(0)
{
    m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
    memset(m_hIcons, 0, sizeof(m_hIcons));
}

void CMainDlg::DoDataExchange(CDataExchange* pDX)
{
    CDialog::DoDataExchange(pDX);
    DDX_Control(pDX, IDC_VALUE, m_Value);
    DDX_Control(pDX, IDC_OWNER, m_Owner);
    DDX_Control(pDX, IDC_START, m_Start);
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

    for (int i = 0; i < _countof(g_owners); ++i)
        m_Owner.AddString(g_owners[i].lpszName);
    m_Tree = GetDlgItem(IDC_TREE)->GetControlUnknown();
    ASSERT(m_Tree != NULL);
    InitTree();
    LoadPlan();
    SetDlgItemText(IDC_HELPTEXT, _T("Press F2, or click a cell of the selected item again, to change it. Tab, Shift+Tab, Up and Down go on to another cell, ")
        _T("Enter ends editing and Escape keeps the old value. Drag a task to another position or phase, press Insert to add a task and Delete ")
        _T("to remove an item. Phases and projects show the dates and the progress of their tasks."));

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
    m_Tree->EndEdit(VARIANT_FALSE);
    m_Layout.Apply(m_Tree->DPI);
    return 0;
}

void CMainDlg::InitTree()
{
    static const struct { LPCTSTR lpszTitle; long width; } columns[COLUMNS] = {
        { _T("Task"), 220 }, { _T("Owner"), 120 }, { _T("Start"), 100 }, { _T("Days"), 55 }, { _T("Finish"), 90 }, { _T("Done"), 110 },
    };

    // pixel values, such as column widths, are for 96 DPI
    m_Tree->PixelScaling = scalingSftTreeStretch;
    m_Tree->DarkMode = darkSftTreeAuto;
    m_Tree->HighContrastMode = highContrastSftTreeAuto;

    m_Tree->ColumnsObj->Count = COLUMNS;
    for (short col = 0; col < COLUMNS; ++col) {
        m_Tree->Column[col]->WidthPix = columns[col].width;
        m_Tree->Column[col]->MinWidthPix = 40;
        m_Tree->Header[col]->Text = columns[col].lpszTitle;
        if (col >= COL_START) {
            m_Tree->Column[col]->CellHAlign = halignSftTreeRight;
            m_Tree->Header[col]->TextHAlign = halignSftTreeRight;
            m_Tree->Footer[col]->TextHAlign = halignSftTreeRight;
        }
    }
    m_Tree->ColumnsObj->OpenEnded = VARIANT_FALSE;
    m_Tree->Headers->Resizable = resizeSftTreeOne;
    m_Tree->Footers->Appearance = m_Tree->Headers->Appearance;

    // clicks on the expand/collapse buttons and the arrow keys expand and collapse the items
    m_Tree->AutoRespond = VARIANT_TRUE;
    m_Tree->ButtonStyle = buttonsSftTreeAll;
    m_Tree->ButtonAppearance = buttonsSftTreeAutoThemeVista;
    m_Tree->ShowTruncated = VARIANT_TRUE;
    m_Tree->Items->TreeLineStyle = treeSftTreeAutomatic0;
    m_Tree->Items->GridStyle = gridSftTreeHorz;
    m_Tree->Items->SelectStyle = selectSftTreeAll;
    m_Tree->Items->SelectionArea = selSftTreeAll;
    // items are dragged once the mouse moves with the button down, a line shows where they go
    m_Tree->DragMethod = dragSftTreeAuto;
    m_Tree->DragType = dragSftTreeBmpPixImm;
    m_Tree->Items->DropHighlightStyle = dropSftTreeBetween;
    m_Tree->Items->AutoExpandDragDrop = VARIANT_TRUE;
    m_DefaultColor = m_Tree->Column[COL_FINISH]->ForeColor;
    LoadResources();
}

void CMainDlg::LoadPlan()
{
    m_Tree->BulkUpdate = VARIANT_TRUE;
    for (int i = 0; i < _countof(g_plan); ++i) {
        PLANITEM data;
        data.level = g_plan[i].level;
        data.strName = g_plan[i].lpszName;
        data.owner = g_plan[i].owner;
        data.start = Today() + g_plan[i].start;
        data.days = max(1, g_plan[i].days);
        data.work = data.days;
        data.done = g_plan[i].done;
        long index = m_Tree->Items->Add(g_plan[i].lpszName);
        m_Tree->Item[index]->Level = data.level;
        m_Tree->Item[index]->Data = (long) m_Plan.Add(data);
    }
    m_Tree->BulkUpdate = VARIANT_FALSE;
    m_Tree->RowHeaders->Appearance = rowheaderSftTreeTextCnt1;
    m_Tree->RowHeaders->MakeOptimal();
    UpdatePlan();
    SelectItem(0);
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
    ISftPictureObjectPtr pictures[3] = { m_Tree->Items->ItemImageExpandable, m_Tree->Items->ItemImageExpanded, m_Tree->Items->ItemImageLeaf };
    long dpi = m_Tree->DPI;

    for (int i = 0; i < 3; ++i) {
        HICON hOldIcon = m_hIcons[i];
        m_hIcons[i] = LoadStockIcon(ids[i], ForDpi(16));
        pictures[i]->IconHandle = (LONG_PTR) m_hIcons[i];
        if (hOldIcon)
            DestroyIcon(hOldIcon);
    }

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

/////////////////////////////////////////////////////////////////////////////
// Items

PLANITEM& CMainDlg::GetData(long index)
{
    return m_Plan[m_Tree->Item[index]->Data];
}

void CMainDlg::SelectItem(long index)
{
    m_Tree->Items->Current = index;
    m_Tree->Item[index]->Selected = VARIANT_TRUE;
    m_Tree->Item[index]->MakeVisible();
}

// Shows an entry of the plan in its item.
void CMainDlg::ShowItem(long index)
{
    const PLANITEM& data = GetData(index);
    ISftTreeItemPtr item = m_Tree->Item[index];
    BOOL fParent = item->DependentCount > 0;
    BOOL fLate = data.done < 100 && data.GetFinish() < Today();
    BOOL fDark = m_Tree->DarkModeActive;

    item->Cell[COL_TASK]->Text = (LPCTSTR) data.strName;
    ISftTreeCellPtr cell = item->Cell[COL_OWNER];
    cell->Text = g_owners[data.owner].lpszName;
    cell->Image->Width = ForDpi(10);
    cell->Image->Height = ForDpi(10);
    cell->Image->SetColorSample(g_owners[data.owner].color, g_owners[data.owner].color);
    item->Cell[COL_START]->Text = (LPCTSTR) FormatDay(data.start);
    item->Cell[COL_DAYS]->Text = (LPCTSTR) FormatNumber(data.days);

    // colors set by the application are used as given in dark mode too, so there is one for each mode
    cell = item->Cell[COL_FINISH];
    cell->Text = (LPCTSTR) FormatDay(data.GetFinish());
    cell->ForeColor = m_DefaultColor;
    if (fLate && !m_Tree->HighContrastActive)
        cell->ForeColor = fDark ? RGB(255, 135, 125) : RGB(190, 35, 35);
    cell = item->Cell[COL_DONE];
    cell->Text = (LPCTSTR) FormatNumber(data.done, _T("%d%%"));
    cell->ProgressMax = 100;
    cell->ProgressValue = data.done;
    if (fParent)
        cell->ProgressColor = fDark ? RGB(28, 92, 44) : RGB(195, 232, 203);
    else
        cell->ProgressColor = fDark ? RGB(24, 78, 130) : RGB(185, 217, 249);
    cell->ProgressColorEnd = cell->ProgressColor;
    for (short col = 0; col < COLUMNS; ++col)
        item->Cell[col]->PutRefFont(fParent ? m_BoldFont.GetInterfacePtr() : NULL);
}

// Calculates phases and projects from their tasks, from the last item to the first, so dependents come before their parents.
void CMainDlg::UpdatePlan()
{
    long tasks = 0, work = 0, done = 0, finish = Today();

    m_fChanged = FALSE;
    m_Tree->BulkUpdate = VARIANT_TRUE;
    for (long index = m_Tree->Items->Count - 1; index >= 0; --index) {
        PLANITEM& data = GetData(index);
        long child = m_Tree->Item[index]->FirstDependent;
        if (child >= 0) {
            long first = LONG_MAX, last = 0, sum = 0;
            data.work = 0;
            for ( ; child >= 0; child = m_Tree->Item[child]->NextSibling) {
                const PLANITEM& task = GetData(child);
                first = min(first, task.start);
                last = max(last, task.GetFinish());
                data.work += task.work;
                sum += task.work * task.done;
            }
            data.start = first;
            data.days = last - first + 1;
            data.done = sum / data.work;
        } else {
            ++tasks;
            data.work = data.days;
            work += data.work;
            done += data.work * data.done;
            finish = max(finish, data.GetFinish());
        }
        ShowItem(index);
    }
    m_Tree->Footer[COL_TASK]->Text = (LPCTSTR) FormatNumber(tasks, _T("%d tasks"));
    m_Tree->Footer[COL_DAYS]->Text = (LPCTSTR) FormatNumber(work);
    m_Tree->Footer[COL_FINISH]->Text = (LPCTSTR) FormatDay(finish);
    m_Tree->Footer[COL_DONE]->Text = (LPCTSTR) (work > 0 ? FormatNumber(done / work, _T("%d%%")) : CString());
    m_Tree->BulkUpdate = VARIANT_FALSE;
}

// Adds a task after the current one, or at the end of the current phase or project.
void CMainDlg::OnNewTask()
{
    static const LPCTSTR names[] = { _T("New project"), _T("New phase"), _T("New task") };
    if (m_Tree->EndEdit(VARIANT_TRUE) == VARIANT_FALSE)
        return;                         // the value that is being edited isn't valid

    long index = m_Tree->Items->Current;
    PLANITEM task;
    task.level = LEVEL_PROJECT;
    task.owner = 0;
    task.start = Today();
    task.days = task.work = 1;
    task.done = 0;
    if (index >= 0) {
        const PLANITEM& data = GetData(index);
        task.level = data.level == LEVEL_PROJECT && m_Tree->Item[index]->DependentCount == 0 ? LEVEL_PHASE : LEVEL_TASK;
        task.owner = data.owner;
        if (data.level != LEVEL_TASK)
            index += m_Tree->Item[index]->DependentAllCount;
    }
    task.strName = names[task.level];
    m_Tree->Items->Insert(++index, _T(""));
    m_Tree->Item[index]->Level = task.level;
    m_Tree->Item[index]->Data = (long) m_Plan.Add(task);
    UpdatePlan();
    SelectItem(index);
    GetDlgItem(IDC_TREE)->SetFocus();
    EditCell(index, COL_TASK);
}

void CMainDlg::OnDeleteTask()
{
    m_Tree->EndEdit(VARIANT_FALSE);
    long index = m_Tree->Items->Current;
    if (index >= 0) {
        m_Tree->Item[index]->DeleteDependents();
        m_Tree->Items->Remove(index);
        UpdatePlan();
        if (m_Tree->Items->Count > 0)
            SelectItem(min(index, m_Tree->Items->Count - 1));
    }
    GetDlgItem(IDC_TREE)->SetFocus();
}

void CMainDlg::OnExpandAll()
{
    m_Tree->Items->Expand(VARIANT_FALSE, VARIANT_TRUE);
}

void CMainDlg::OnCollapseAll()
{
    m_Tree->Items->Collapse(VARIANT_FALSE);
}

/////////////////////////////////////////////////////////////////////////////
// Cell Editing

static int GetNumber(const CWnd& wnd)
{
    CString text;
    wnd.GetWindowText(text);
    text.Trim(_T(" %"));
    return text.IsEmpty() || !text.SpanExcluding(_T("0123456789")).IsEmpty() || text.GetLength() > 4 ? -1 : _ttoi(text);
}

// Shows a message for a value that can't be used. Screen readers get it too.
void CMainDlg::ShowMessage(LPCTSTR lpszText)
{
    SetDlgItemText(IDC_STATUS, lpszText);
    if (*lpszText)
        m_Tree->Announce(lpszText, announceSftTreeError, VARIANT_TRUE);
}

void CMainDlg::EditCell(long index, short col)
{
    if (index >= 0)
        m_Tree->Cell[index][col]->Edit(0, _variant_t());
}

// Phases and projects get their dates and their progress from their tasks.
void CMainDlg::OnTreeEditAllowed(long ItemIndex, short ColIndex, VARIANT_BOOL* Allowed)
{
    BOOL fParent = m_Tree->Item[ItemIndex]->DependentCount > 0;
    *Allowed = ColIndex == COL_TASK || ColIndex == COL_OWNER || (!fParent && ColIndex != COL_FINISH) ? VARIANT_TRUE : VARIANT_FALSE;
}

void CMainDlg::OnTreeEditInitializing(long* Window, VARIANT* vData, long EditIndex, short EditCol, long* LeftPix, long* TopPix, long* WidthPix, long* HeightPix)
{
    CRect rect;
    if (m_fChanged)
        UpdatePlan();                   // after the cell that was edited before
    SelectItem(EditIndex);
    m_EditColumn = EditCol;
    const PLANITEM& data = GetData(EditIndex);
    switch (EditCol) {
    case COL_OWNER:
        m_Owner.SetCurSel(data.owner);
        m_pEditor = &m_Owner;
        break;
    case COL_START:
        m_Start.SetTime(COleDateTime((DATE) data.start));
        m_pEditor = &m_Start;
        break;
    default:
        m_Value.GetWindowRect(&rect);
        m_Value.SetWindowPos(NULL, 0, 0, *WidthPix, rect.Height(), SWP_NOMOVE | SWP_NOZORDER);
        m_Value.SetWindowText(EditCol == COL_TASK ? data.strName : FormatNumber(EditCol == COL_DAYS ? data.days : data.done));
        m_Value.SetSel(0, -1);
        m_pEditor = &m_Value;
        break;
    }
    // the control is centered on the cell
    m_pEditor->GetWindowRect(&rect);
    *TopPix += (*HeightPix - rect.Height()) / 2;
    *HeightPix = rect.Height();
    *Window = HandleToLong(m_pEditor->m_hWnd);

    // the keys that EditNavigating handles, Escape always ends editing
    m_Tree->CellEditIntercept(VK_RETURN, cellEditInterceptSftTreeChar);
    m_Tree->CellEditIntercept(VK_TAB, (SftTreeCellEditInterceptStyleConstants) (cellEditInterceptSftTreeChar | cellEditInterceptSftTreeShiftChar));
    if (m_pEditor == &m_Value) {
        m_Tree->CellEditIntercept(VK_UP, cellEditInterceptSftTreeChar);
        m_Tree->CellEditIntercept(VK_DOWN, cellEditInterceptSftTreeChar);
    }
}

void CMainDlg::OnTreeEditNavigating(long Key, short Shift, long ItemIndex, short ColIndex)
{
    if (Key == VK_RETURN)
        m_Tree->EndEdit(VARIANT_TRUE);
    else
        m_Tree->EditNavigate(Key, Shift);
}

void CMainDlg::OnTreeEditValidate(long Window, const VARIANT& vData, long EditIndex, short EditCol, VARIANT_BOOL* InputValid)
{
    LPCTSTR lpszMessage = _T("");
    CString strName;
    m_Value.GetWindowText(strName);
    int number = GetNumber(m_Value);

    if (EditCol == COL_TASK && strName.Trim().IsEmpty())
        lpszMessage = _T("Enter a name for the task.");
    else if (EditCol == COL_DAYS && (number < 1 || number > 999))
        lpszMessage = _T("Enter a number of days from 1 to 999.");
    else if (EditCol == COL_DONE && (number < 0 || number > 100))
        lpszMessage = _T("Enter a percentage from 0 to 100.");
    ShowMessage(lpszMessage);
    *InputValid = *lpszMessage ? VARIANT_FALSE : VARIANT_TRUE;
}

void CMainDlg::OnTreeEditEnding(long Window, const VARIANT& vData, long EditIndex, short EditCol, VARIANT_BOOL SaveInput)
{
    if (SaveInput == VARIANT_FALSE) {
        ShowMessage(_T(""));
        return;
    }
    PLANITEM& data = GetData(EditIndex);
    COleDateTime start;
    switch (EditCol) {
    case COL_TASK:
        m_Value.GetWindowText(data.strName);
        data.strName.Trim();
        break;
    case COL_OWNER:
        data.owner = m_Owner.GetCurSel();
        break;
    case COL_START:
        m_Start.GetTime(start);
        data.start = (long) start.m_dt;
        break;
    case COL_DAYS:
        data.days = GetNumber(m_Value);
        break;
    case COL_DONE:
        data.done = GetNumber(m_Value);
        break;
    }
    ShowItem(EditIndex);
    m_fChanged = TRUE;
}

// This event does not occur when editing goes on with another cell.
void CMainDlg::OnTreeEditEnded(VARIANT_BOOL Accepted, long ItemIndex, short ColIndex)
{
    if (m_fChanged && m_Tree)
        UpdatePlan();
}

/////////////////////////////////////////////////////////////////////////////
// Mouse and Keyboard

void CMainDlg::OnTreeItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    if (ItemIndex >= 0 && ColIndex >= 0)
        m_EditColumn = ColIndex;
}

void CMainDlg::OnTreeItemClickAgain(long ItemIndex, short ColIndex, short Button)
{
    EditCell(ItemIndex, ColIndex);
}

void CMainDlg::OnTreeItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    if (AreaType == constSftTreeColumnRes)
        m_Tree->Column[ColIndex]->MakeOptimal();
}

void CMainDlg::OnTreeKeyDown(short* KeyCode, short Shift)
{
    switch (*KeyCode) {
    case VK_F2:
        EditCell(m_Tree->Items->Current, m_EditColumn);
        break;
    case VK_INSERT:
        OnNewTask();
        break;
    case VK_DELETE:
        OnDeleteTask();
        break;
    default:
        return;
    }
    *KeyCode = 0;                       // handled
}

// A task is dropped in front of the item at this index. It stays a task, so it needs a phase or another task above it.
BOOL CMainDlg::CanDrop(long index)
{
    if (index <= 0 || GetData(m_Tree->Items->Current).level != LEVEL_TASK)
        return FALSE;
    return GetData(index - 1).level != LEVEL_PROJECT;
}

void CMainDlg::OnTreeAutoDragging(long ItemIndex, short Button, short Shift, VARIANT_BOOL* Allowed)
{
    *Allowed = CanDrop(ItemIndex) ? VARIANT_TRUE : VARIANT_FALSE;
}

void CMainDlg::OnTreeAutoEndDragging(long ItemIndex, short Button, short Shift, VARIANT_BOOL Allowed)
{
    long index = m_Tree->Items->Current;
    if (Allowed == VARIANT_FALSE || ItemIndex == index || ItemIndex == index + 1)
        return;
    m_Tree->Items->Move(index, 1, ItemIndex);
    UpdatePlan();
    SelectItem(ItemIndex > index ? ItemIndex - 1 : ItemIndex);
}

/////////////////////////////////////////////////////////////////////////////
// Dark Mode and DPI

// Windows switched between light and dark mode or to a contrast theme
void CMainDlg::OnTreeColorsChange(BOOL Active)
{
    if (m_Tree)
        UpdatePlan();
}

// The dialog moved to a monitor with another DPI. The event also occurs while the dialog is created.
void CMainDlg::OnTreeDPIChanged(long DPI)
{
    if (m_Tree) {
        // all pictures of a kind have the same size, so the old ones go first
        m_Tree->Items->ClearItemImages();
        m_Tree->Items->ClearCellImages();
        LoadResources();
        UpdatePlan();
    }
}
