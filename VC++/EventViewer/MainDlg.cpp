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

enum { COL_NAME, COL_MODIFIED, COL_SIZE, COL_SHARED, COLUMNS };
enum { KIND_FILE, KIND_FOLDER, KIND_LOCKED, KINDS };    // saved in the items' Data property

#define WM_APP_LAYOUT               (WM_APP + 1)

#ifndef WM_DPICHANGED
#define WM_DPICHANGED               0x02E0
#endif

/////////////////////////////////////////////////////////////////////////////
// Data

static const struct {
    short level;
    int kind;
    LPCTSTR lpszName, lpszModified, lpszSize;
    BOOL fShared;
} g_items[] = {
    { 0, KIND_FOLDER, _T("Contracts"), _T("Nov 30, 2026"), _T("") },
    { 1, KIND_FILE, _T("Contoso Services Agreement.docx"), _T("Nov 30, 2026"), _T("84 KB"), TRUE },
    { 1, KIND_FILE, _T("Fabrikam License.pdf"), _T("Jun 12, 2026"), _T("212 KB") },
    { 0, KIND_FOLDER, _T("Invoices"), _T("Dec 18, 2026"), _T("") },
    { 1, KIND_FOLDER, _T("November"), _T("Dec 1, 2026"), _T("") },
    { 2, KIND_FILE, _T("Invoice 10233.pdf"), _T("Nov 9, 2026"), _T("61 KB") },
    { 2, KIND_FILE, _T("Invoice 10234.pdf"), _T("Nov 24, 2026"), _T("58 KB") },
    { 1, KIND_FOLDER, _T("December"), _T("Dec 18, 2026"), _T("") },
    { 2, KIND_FILE, _T("Invoice 10235.pdf"), _T("Dec 18, 2026"), _T("63 KB"), TRUE },
    { 0, KIND_LOCKED, _T("Personnel (locked)"), _T("Oct 5, 2026"), _T("") },
    { 0, KIND_FOLDER, _T("Reports"), _T("Dec 15, 2026"), _T("") },
    { 1, KIND_FILE, _T("Annual Report.docx"), _T("Dec 15, 2026"), _T("1,240 KB"), TRUE },
    { 1, KIND_FILE, _T("Quarterly Results.xlsx"), _T("Oct 14, 2026"), _T("97 KB") },
};

/////////////////////////////////////////////////////////////////////////////
// Layout

// How far the edges of the controls move when the dialog grows, in percent of its additional width and height
static const CDialogLayout::ANCHOR g_anchors[] = {
    { IDC_TREE, 0, 0, 100, 0 },
    { IDC_EVENTS, 0, 0, 100, 100 },
    { IDC_NAME, 0, 0, 0, 0 },
    { 0, 100, 0, 100, 0 },              // all others
};

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

BEGIN_MESSAGE_MAP(CMainDlg, CDialog)
    ON_BN_CLICKED(IDC_CLEAR, OnClear)
    ON_WM_DESTROY()
    ON_WM_SIZE()
    ON_WM_GETMINMAXINFO()
    ON_MESSAGE(WM_DPICHANGED, OnDpiChanged)
    ON_MESSAGE(WM_APP_LAYOUT, OnAppLayout)
END_MESSAGE_MAP()

// The events left out here are for virtual mode, sorting, OLE drag & drop and the built-in cell editing of earlier versions.
BEGIN_EVENTSINK_MAP(CMainDlg, CDialog)
    ON_EVENT(CMainDlg, IDC_TREE, 32 /* FocusIn */, OnFocusIn, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 33 /* FocusOut */, OnFocusOut, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 1 /* CaretChange */, OnCaretChange, VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, 34 /* SelectionChange */, OnSelectionChange, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 2 /* TopChange */, OnTopChange, VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, 7 /* OffsetChange */, OnOffsetChange, VTS_R4)
    ON_EVENT(CMainDlg, IDC_TREE, 4 /* ItemClick */, OnItemClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 5 /* ItemDblClick */, OnItemDblClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 13 /* ItemClickAgain */, OnItemClickAgain, VTS_I4 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 42 /* ItemExpanded */, OnItemExpanded, VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, 41 /* ItemCollapsed */, OnItemCollapsed, VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, 51 /* FlybyHighlight */, OnFlybyHighlight, VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, 44 /* EditAllowed */, OnEditAllowed, VTS_I4 VTS_I2 VTS_PBOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 38 /* EditInitializing */, OnEditInitializing, VTS_PI4 VTS_PVARIANT VTS_I4 VTS_I2 VTS_PI4 VTS_PI4 VTS_PI4 VTS_PI4)
    ON_EVENT(CMainDlg, IDC_TREE, 39 /* EditInitialized */, OnEditInitialized, VTS_I4 VTS_VARIANT VTS_I4 VTS_I2 VTS_I4 VTS_I4 VTS_I4 VTS_I4 VTS_I4 VTS_PBOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 43 /* EditNavigating */, OnEditNavigating, VTS_I4 VTS_I2 VTS_I4 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 37 /* EditValidate */, OnEditValidate, VTS_I4 VTS_VARIANT VTS_I4 VTS_I2 VTS_PBOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 36 /* EditEnding */, OnEditEnding, VTS_I4 VTS_VARIANT VTS_I4 VTS_I2 VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 40 /* EditEnded */, OnEditEnded, VTS_BOOL VTS_I4 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 14 /* AutoDragging */, OnAutoDragging, VTS_I4 VTS_I2 VTS_I2 VTS_PBOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 15 /* AutoEndDragging */, OnAutoEndDragging, VTS_I4 VTS_I2 VTS_I2 VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 16 /* AutoCancelDragging */, OnAutoCancelDragging, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 45 /* ColumnSizeStarted */, OnColumnSizeStarted, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 3 /* ColumnSize */, OnColumnSize, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 46 /* ColumnSizeEnded */, OnColumnSizeEnded, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 12 /* ColumnsReordered */, OnColumnsReordered, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_KEYDOWN, OnKeyDown, VTS_PI2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_KEYPRESS, OnKeyPress, VTS_PI2)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_KEYUP, OnKeyUp, VTS_PI2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_MOUSEDOWN, OnMouseDown, VTS_I2 VTS_I2 VTS_I4 VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_MOUSEUP, OnMouseUp, VTS_I2 VTS_I2 VTS_I4 VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_MOUSEMOVE, OnMouseMove, VTS_I2 VTS_I2 VTS_I4 VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, 49 /* MouseEnterControl */, OnMouseEnterControl, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 50 /* MouseLeaveControl */, OnMouseLeaveControl, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 35 /* ContextMenu */, OnContextMenu, VTS_I2 VTS_I2 VTS_I4 VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, 30 /* ToolTipCell */, OnToolTipCell, VTS_PBSTR VTS_I4 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 28 /* ToolTipVScroll */, OnToolTipVScroll, VTS_PBSTR VTS_I4 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 52 /* DarkModeChange */, OnDarkModeChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 53 /* HighContrastChange */, OnHighContrastChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 54 /* DPIChanged */, OnDPIChanged, VTS_I4)
END_EVENTSINK_MAP()

CMainDlg::CMainDlg(CWnd* pParent) : CDialog(CMainDlg::IDD, pParent)
{
    m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
    memset(m_hIcons, 0, sizeof(m_hIcons));
}

void CMainDlg::DoDataExchange(CDataExchange* pDX)
{
    CDialog::DoDataExchange(pDX);
    DDX_Control(pDX, IDC_EVENTS, m_Events);
    DDX_Control(pDX, IDC_NAME, m_Name);
}

BOOL CMainDlg::OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
    // Route through SftDarkMode first so it can handle WM_CTLCOLOR*, WM_ERASEBKGND, etc.
    INT_PTR dmResult;
    BOOL fHandled = SftDarkMode_HandleDialogMessage(m_hWnd, message, wParam, lParam, &dmResult);
    if (message == WM_SETTINGCHANGE && m_Events.m_hWnd)
        m_Events.ApplyColors();         // dark mode may have changed
    if (fHandled) {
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

    m_Events.Init();
    m_Name.LimitText(100);
    m_Tree = GetDlgItem(IDC_TREE)->GetControlUnknown();
    ASSERT(m_Tree != NULL);
    InitTree();
    SetDlgItemText(IDC_HELPTEXT, _T("The tree control's events are listed below with their arguments.\n\n")
        _T("- Expand and collapse folders.\n")
        _T("- Drag files and folders into another folder. The locked folder refuses them.\n")
        _T("- Press F2, or click the name of the selected item again, to change it. The characters \\ / : * ? are refused.\n")
        _T("- Click a check box or press Space to share a file.\n")
        _T("- Resize and reorder the columns."));

    SftDarkMode_ApplyToDialog(m_hWnd);
    m_Events.ApplyColors();
    m_Layout.Init(this, g_anchors, m_Tree->DPI);
    m_Events.SizeColumns();
    CenterWindow();
    m_Events.Clear();
    return TRUE;
}

void CMainDlg::OnOK()
{
    // the Enter key doesn't close the dialog
}

void CMainDlg::OnDestroy()
{
    m_Tree = NULL;
    CDialog::OnDestroy();
    for (int i = 0; i < KINDS; ++i)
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
    m_Events.SizeColumns();
    return 0;
}

void CMainDlg::InitTree()
{
    static const struct { LPCTSTR lpszTitle; long width; } columns[COLUMNS] = {
        { _T("Name"), 200 }, { _T("Modified"), 90 }, { _T("Size"), 70 }, { _T("Shared"), 60 },
    };

    // pixel values, such as column widths, are for 96 DPI
    m_Tree->PixelScaling = scalingSftTreeStretch;
    m_Tree->DarkMode = darkSftTreeAuto;
    m_Tree->HighContrastMode = highContrastSftTreeAuto;

    m_Tree->ColumnsObj->Count = COLUMNS;
    for (short col = 0; col < COLUMNS; ++col) {
        m_Tree->Column[col]->WidthPix = columns[col].width;
        m_Tree->Header[col]->Text = columns[col].lpszTitle;
    }
    m_Tree->Column[COL_SIZE]->CellHAlign = halignSftTreeRight;
    m_Tree->Header[COL_SIZE]->TextHAlign = halignSftTreeRight;
    m_Tree->Column[COL_SHARED]->CellHAlign = halignSftTreeCenter;
    m_Tree->Header[COL_SHARED]->TextHAlign = halignSftTreeCenter;
    m_Tree->ColumnsObj->OpenEnded = VARIANT_FALSE;
    m_Tree->Headers->Reorderable = VARIANT_TRUE;
    m_Tree->Headers->Resizable = resizeSftTreeOne;

    // clicks on the expand/collapse buttons and the arrow keys expand and collapse the items
    m_Tree->AutoRespond = VARIANT_TRUE;
    m_Tree->ButtonStyle = buttonsSftTreeAll;
    m_Tree->ShowTruncated = VARIANT_TRUE;
    m_Tree->ButtonAppearance = buttonsSftTreeAutoThemeVista;
    m_Tree->Items->TreeLineStyle = treeSftTreeAutomatic0;
    m_Tree->Items->GridStyle = gridSftTreeHorz;
    m_Tree->Items->SelectStyle = selectSftTreeAll;
    m_Tree->Items->SelectionArea = selSftTreeAll;
    m_Tree->Items->FlybyHighlightStyle = flybySftTreeAllColumns;
    // items are dragged once the mouse moves with the button down
    m_Tree->DragMethod = dragSftTreeAuto;
    m_Tree->DragType = dragSftTreeBmpPixImm;
    m_Tree->Items->DropHighlightStyle = dropSftTreeOnTop;
    m_Tree->Items->AutoExpandDragDrop = VARIANT_TRUE;
    // keys for what the mouse does on headers and check boxes
    m_Tree->CommandKeys = keySftTreeAll;

    m_Tree->BulkUpdate = VARIANT_TRUE;
    for (int i = 0; i < _countof(g_items); ++i) {
        long index = m_Tree->Items->Add(g_items[i].lpszName);
        ISftTreeItemPtr item = m_Tree->Item[index];
        item->Level = g_items[i].level;
        item->Data = g_items[i].kind;
        item->Cell[COL_MODIFIED]->Text = g_items[i].lpszModified;
        item->Cell[COL_SIZE]->Text = g_items[i].lpszSize;
        item->Cell[COL_SHARED]->Data = g_items[i].fShared;
    }
    SetPictures();
    m_Tree->BulkUpdate = VARIANT_FALSE;
    m_Tree->Items->Current = 0;
    m_Tree->Item[0]->Selected = VARIANT_TRUE;
}

/////////////////////////////////////////////////////////////////////////////
// Icons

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

// Shows whether a file is shared, which its cell has in its Data property.
void CMainDlg::ShowShared(long index)
{
    ISftTreeCellPtr cell = m_Tree->Cell[index][COL_SHARED];
    cell->Image->Width = ForDpi(14);
    cell->Image->Height = ForDpi(14);
    cell->Image->Appearance = cell->Data ? sftImageCheckboxYes : sftImageCheckboxNo;
}

// Loads the pictures for the monitor that shows the control. All pictures of a kind have the same size, so the old ones go first.
void CMainDlg::SetPictures()
{
    static const SHSTOCKICONID ids[KINDS] = { SIID_DOCNOASSOC, SIID_FOLDER, SIID_LOCK };
    HICON hOldIcons[KINDS];

    for (int i = 0; i < KINDS; ++i) {
        hOldIcons[i] = m_hIcons[i];
        m_hIcons[i] = LoadStockIcon(ids[i], ForDpi(16));
    }
    m_Tree->Items->ClearItemImages();
    m_Tree->Items->ClearCellImages();
    // an item's own picture is only shown if there are pictures for all items
    m_Tree->Items->ItemImageExpandable->IconHandle = (LONG_PTR) m_hIcons[KIND_FOLDER];
    m_Tree->Items->ItemImageExpanded->IconHandle = (LONG_PTR) m_hIcons[KIND_FOLDER];
    m_Tree->Items->ItemImageLeaf->IconHandle = (LONG_PTR) m_hIcons[KIND_FILE];
    for (long i = 0; i < m_Tree->Items->Count; ++i) {
        m_Tree->Item[i]->Image->IconHandle = (LONG_PTR) m_hIcons[GetKind(i)];
        if (GetKind(i) == KIND_FILE)
            ShowShared(i);
    }
    for (int i = 0; i < KINDS; ++i)
        if (hOldIcons[i])
            DestroyIcon(hOldIcons[i]);
}

/////////////////////////////////////////////////////////////////////////////
// Items

int CMainDlg::GetKind(long index)
{
    return m_Tree->Item[index]->Data;
}

CString CMainDlg::ItemName(long index)
{
    if (!m_Tree || index < 0 || index >= m_Tree->Items->Count)
        return CString();
    return (LPCTSTR) m_Tree->Cell[index][COL_NAME]->Text;
}

static BOOL IsNameValid(const CString& strName)
{
    return !strName.IsEmpty() && strName.FindOneOf(_T("\\/:*?")) < 0;
}

// Edits a name with the dialog's edit control. The Edit... events show, check and save it.
void CMainDlg::EditName(long index)
{
    m_Tree->Cell[index][COL_NAME]->Edit(0, _variant_t());
}

void CMainDlg::ToggleShared(long index)
{
    if (GetKind(index) != KIND_FILE)
        return;
    ISftTreeCellPtr cell = m_Tree->Cell[index][COL_SHARED];
    cell->Data = !cell->Data;
    ShowShared(index);
}

// Returns the folder the dragged item goes into if it's dropped on an item, or -1.
long CMainDlg::DropFolder(long index)
{
    long dragged = m_Tree->Items->Current;
    if (index < 0 || GetKind(dragged) == KIND_LOCKED)
        return -1;
    if (GetKind(index) == KIND_FILE)
        index = m_Tree->Item[index]->Parent;
    if (index < 0 || GetKind(index) == KIND_LOCKED)
        return -1;
    if (index >= dragged && index <= dragged + m_Tree->Item[dragged]->DependentAllCount)
        return -1;                      // a folder can't be moved into itself
    return index;
}

// Moves an item and its dependents to the end of a folder.
void CMainDlg::MoveToFolder(long index, long folder)
{
    ISftTreeItemPtr target = m_Tree->Item[folder];
    long count = 1 + m_Tree->Item[index]->DependentAllCount;
    int levels = target->Level + 1 - m_Tree->Item[index]->Level;

    m_Tree->BulkUpdate = VARIANT_TRUE;
    target->Expand(VARIANT_TRUE, VARIANT_FALSE);
    long to = folder + 1 + target->DependentAllCount;
    m_Tree->Items->Move(index, count, to);
    if (to > index)
        to -= count;
    for (long i = to; i < to + count; ++i)
        m_Tree->Item[i]->Level = (short) (m_Tree->Item[i]->Level + levels);
    m_Tree->Items->Current = to;
    m_Tree->Item[to]->Selected = VARIANT_TRUE;
    m_Tree->BulkUpdate = VARIANT_FALSE;
}

/////////////////////////////////////////////////////////////////////////////
// Event Log

static CString Format(LPCTSTR lpszFormat, ...)
{
    CString text;
    va_list args;
    va_start(args, lpszFormat);
    text.FormatV(lpszFormat, args);
    va_end(args);
    return text;
}

static LPCTSTR Bool(VARIANT_BOOL value)
{
    return value != VARIANT_FALSE ? _T("True") : _T("False");
}

static LPCTSTR BstrText(BSTR bstr)
{
    return bstr ? bstr : _T("");
}

static LPCTSTR AreaName(short AreaType)
{
    static const LPCTSTR names[] = {
        _T("Label"), _T("PlusMinus"), _T("Tree"), _T("Button"), _T("Item"), _T("Text"), _T("ColumnHeader"), _T("RowColumnHeader"), _T("Row"),
        _T("CellText"), _T("CellGraphic"), _T("ColumnRes"), _T("ExpandAll"), _T(""), _T("RowColumnFooter"), _T("ColumnFooter"),
        _T("ColumnHeaderButton"), _T("ColumnFooterButton"),
    };
    return AreaType >= 0 && AreaType < _countof(names) ? names[AreaType] : _T("");
}

// Lists an event with its arguments, the item it is for and what this sample does about it.
void CMainDlg::LogEvent(LPCTSTR lpszEvent, const CString& strData, const CString& strItem, LPCTSTR lpszNote)
{
    CString strTitle = lpszEvent;
    if (!m_Events.m_hWnd)
        return;                         // while the dialog is created
    if (!strItem.IsEmpty())
        strTitle += _T(" (") + strItem + _T(")");
    if (*lpszNote)
        strTitle = strTitle + _T(" - ") + lpszNote;
    m_Events.AddEvent(strTitle, strData);
}

void CMainDlg::OnClear()
{
    m_Events.Clear();
}

/////////////////////////////////////////////////////////////////////////////
// Events

void CMainDlg::OnFocusIn()
{
    LogEvent(_T("FocusIn"));
}

void CMainDlg::OnFocusOut()
{
    LogEvent(_T("FocusOut"));
}

void CMainDlg::OnCaretChange(long ItemIndex)
{
    LogEvent(_T("CaretChange"), Format(_T("ItemIndex=%d"), ItemIndex), ItemName(ItemIndex));
}

void CMainDlg::OnSelectionChange()
{
    LogEvent(_T("SelectionChange"));
}

void CMainDlg::OnTopChange(long ItemIndex)
{
    LogEvent(_T("TopChange"), Format(_T("ItemIndex=%d"), ItemIndex), ItemName(ItemIndex));
}

void CMainDlg::OnOffsetChange(float Offset)
{
    LogEvent(_T("OffsetChange"), Format(_T("Offset=%g"), Offset));
}

void CMainDlg::OnItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    LogEvent(_T("ItemClick"), Format(_T("ItemIndex=%d ColIndex=%d AreaType=%s Button=%d Shift=%d"), ItemIndex, ColIndex, AreaName(AreaType), Button, Shift), ItemName(ItemIndex));
    if (AreaType == constSftTreeCellGraphic)
        ToggleShared(ItemIndex);
}

void CMainDlg::OnItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    LogEvent(_T("ItemDblClick"), Format(_T("ItemIndex=%d ColIndex=%d AreaType=%s Button=%d Shift=%d"), ItemIndex, ColIndex, AreaName(AreaType), Button, Shift), ItemName(ItemIndex));
    if (AreaType == constSftTreeCellGraphic)
        ToggleShared(ItemIndex);
    else if (AreaType == constSftTreeColumnRes)
        m_Tree->Column[ColIndex]->MakeOptimal();
}

void CMainDlg::OnItemClickAgain(long ItemIndex, short ColIndex, short Button)
{
    LogEvent(_T("ItemClickAgain"), Format(_T("ItemIndex=%d ColIndex=%d Button=%d"), ItemIndex, ColIndex, Button), ItemName(ItemIndex));
    if (ColIndex == COL_NAME)
        EditName(ItemIndex);
}

void CMainDlg::OnItemExpanded(long ItemIndex)
{
    LogEvent(_T("ItemExpanded"), Format(_T("ItemIndex=%d"), ItemIndex), ItemName(ItemIndex));
}

void CMainDlg::OnItemCollapsed(long ItemIndex)
{
    LogEvent(_T("ItemCollapsed"), Format(_T("ItemIndex=%d"), ItemIndex), ItemName(ItemIndex));
}

void CMainDlg::OnFlybyHighlight(long ItemIndex)
{
    LogEvent(_T("FlybyHighlight"), Format(_T("ItemIndex=%d"), ItemIndex), ItemName(ItemIndex));
}

void CMainDlg::OnEditAllowed(long ItemIndex, short ColIndex, VARIANT_BOOL* Allowed)
{
    if (GetKind(ItemIndex) == KIND_LOCKED)
        *Allowed = VARIANT_FALSE;
    LogEvent(_T("EditAllowed"), Format(_T("ItemIndex=%d ColIndex=%d Allowed=%s"), ItemIndex, ColIndex, Bool(*Allowed)), ItemName(ItemIndex), *Allowed ? _T("") : _T("refused, the folder is locked"));
}

void CMainDlg::OnEditInitializing(long* Window, VARIANT* vData, long EditIndex, short EditCol, long* LeftPix, long* TopPix, long* WidthPix, long* HeightPix)
{
    LogEvent(_T("EditInitializing"), Format(_T("EditIndex=%d EditCol=%d LeftPix=%d TopPix=%d WidthPix=%d HeightPix=%d"), EditIndex, EditCol, *LeftPix, *TopPix, *WidthPix, *HeightPix), ItemName(EditIndex));
    // the edit control is centered on the cell, Enter is reported by EditNavigating and Escape ends editing without the new name
    CRect rect;
    m_Name.GetWindowRect(&rect);
    m_Name.SetWindowPos(NULL, 0, 0, *WidthPix, rect.Height(), SWP_NOMOVE | SWP_NOZORDER);
    m_Name.SetWindowText(ItemName(EditIndex));
    m_Name.SetSel(0, -1);
    *TopPix += (*HeightPix - rect.Height()) / 2;
    *HeightPix = rect.Height();
    *Window = HandleToLong(m_Name.m_hWnd);
    m_Tree->CellEditIntercept(VK_RETURN, cellEditInterceptSftTreeChar);
}

void CMainDlg::OnEditInitialized(long Window, const VARIANT& vData, long EditIndex, short EditCol, long ParentWindow, long LeftPix, long TopPix, long WidthPix, long HeightPix, VARIANT_BOOL* Positioned)
{
    LogEvent(_T("EditInitialized"), Format(_T("EditIndex=%d EditCol=%d LeftPix=%d TopPix=%d WidthPix=%d HeightPix=%d Positioned=%s"), EditIndex, EditCol, LeftPix, TopPix, WidthPix, HeightPix, Bool(*Positioned)), ItemName(EditIndex));
}

void CMainDlg::OnEditNavigating(long Key, short Shift, long ItemIndex, short ColIndex)
{
    LogEvent(_T("EditNavigating"), Format(_T("Key=0x%02X Shift=%d ItemIndex=%d ColIndex=%d"), Key, Shift, ItemIndex, ColIndex), ItemName(ItemIndex));
    if (Key == VK_RETURN)
        m_Tree->EndEdit(VARIANT_TRUE);
}

void CMainDlg::OnEditValidate(long Window, const VARIANT& vData, long EditIndex, short EditCol, VARIANT_BOOL* InputValid)
{
    CString strName;
    m_Name.GetWindowText(strName);
    *InputValid = IsNameValid(strName) ? VARIANT_TRUE : VARIANT_FALSE;
    LogEvent(_T("EditValidate"), Format(_T("EditIndex=%d EditCol=%d InputValid=%s"), EditIndex, EditCol, Bool(*InputValid)), ItemName(EditIndex), *InputValid ? _T("") : _T("refused, not a valid name"));
}

void CMainDlg::OnEditEnding(long Window, const VARIANT& vData, long EditIndex, short EditCol, VARIANT_BOOL SaveInput)
{
    LogEvent(_T("EditEnding"), Format(_T("EditIndex=%d EditCol=%d SaveInput=%s"), EditIndex, EditCol, Bool(SaveInput)), ItemName(EditIndex));
    if (SaveInput) {
        CString strName;
        m_Name.GetWindowText(strName);
        m_Tree->Cell[EditIndex][EditCol]->Text = (LPCTSTR) strName;
    }
}

void CMainDlg::OnEditEnded(VARIANT_BOOL Accepted, long ItemIndex, short ColIndex)
{
    LogEvent(_T("EditEnded"), Format(_T("Accepted=%s ItemIndex=%d ColIndex=%d"), Bool(Accepted), ItemIndex, ColIndex), ItemName(ItemIndex));
}

void CMainDlg::OnAutoDragging(long ItemIndex, short Button, short Shift, VARIANT_BOOL* Allowed)
{
    *Allowed = DropFolder(ItemIndex) >= 0 ? VARIANT_TRUE : VARIANT_FALSE;
    LogEvent(_T("AutoDragging"), Format(_T("ItemIndex=%d Button=%d Shift=%d Allowed=%s"), ItemIndex, Button, Shift, Bool(*Allowed)), ItemName(ItemIndex));
}

void CMainDlg::OnAutoEndDragging(long ItemIndex, short Button, short Shift, VARIANT_BOOL Allowed)
{
    LogEvent(_T("AutoEndDragging"), Format(_T("ItemIndex=%d Button=%d Shift=%d Allowed=%s"), ItemIndex, Button, Shift, Bool(Allowed)), ItemName(ItemIndex));
    if (Allowed)
        MoveToFolder(m_Tree->Items->Current, DropFolder(ItemIndex));
}

void CMainDlg::OnAutoCancelDragging()
{
    LogEvent(_T("AutoCancelDragging"));
}

void CMainDlg::OnColumnSizeStarted()
{
    LogEvent(_T("ColumnSizeStarted"));
}

void CMainDlg::OnColumnSize()
{
    LogEvent(_T("ColumnSize"));
}

void CMainDlg::OnColumnSizeEnded()
{
    LogEvent(_T("ColumnSizeEnded"));
}

void CMainDlg::OnColumnsReordered()
{
    LogEvent(_T("ColumnsReordered"));
}

void CMainDlg::OnKeyDown(short* KeyCode, short Shift)
{
    LogEvent(_T("KeyDown"), Format(_T("KeyCode=0x%02X Shift=%d"), *KeyCode, Shift));
    if (*KeyCode == VK_F2) {
        EditName(m_Tree->Items->Current);
        *KeyCode = 0;                       // handled
    } else if (*KeyCode == VK_SPACE) {
        ToggleShared(m_Tree->Items->Current);
        *KeyCode = 0;
    }
}

void CMainDlg::OnKeyPress(short* KeyAscii)
{
    LogEvent(_T("KeyPress"), Format(_T("KeyAscii=%d"), *KeyAscii));
}

void CMainDlg::OnKeyUp(short* KeyCode, short Shift)
{
    LogEvent(_T("KeyUp"), Format(_T("KeyCode=0x%02X Shift=%d"), *KeyCode, Shift));
}

void CMainDlg::OnMouseDown(short Button, short Shift, long x, long y)
{
    LogEvent(_T("MouseDown"), Format(_T("Button=%d Shift=%d x=%d y=%d"), Button, Shift, x, y));
}

void CMainDlg::OnMouseUp(short Button, short Shift, long x, long y)
{
    LogEvent(_T("MouseUp"), Format(_T("Button=%d Shift=%d x=%d y=%d"), Button, Shift, x, y));
}

void CMainDlg::OnMouseMove(short Button, short Shift, long x, long y)
{
    if (!IsDlgButtonChecked(IDC_MOUSEMOVE))
        return;
    LogEvent(_T("MouseMove"), Format(_T("Button=%d Shift=%d x=%d y=%d"), Button, Shift, x, y));
}

void CMainDlg::OnMouseEnterControl()
{
    LogEvent(_T("MouseEnterControl"));
}

void CMainDlg::OnMouseLeaveControl()
{
    LogEvent(_T("MouseLeaveControl"));
}

void CMainDlg::OnContextMenu(short Button, short Shift, long x, long y)
{
    LogEvent(_T("ContextMenu"), Format(_T("Button=%d Shift=%d x=%d y=%d"), Button, Shift, x, y));
}

void CMainDlg::OnToolTipCell(BSTR* Text, long ItemIndex, short ColIndex)
{
    LogEvent(_T("ToolTipCell"), Format(_T("Text=%s ItemIndex=%d ColIndex=%d"), BstrText(*Text), ItemIndex, ColIndex), ItemName(ItemIndex));
}

void CMainDlg::OnToolTipVScroll(BSTR* Text, long ItemIndex, short ColIndex)
{
    LogEvent(_T("ToolTipVScroll"), Format(_T("Text=%s ItemIndex=%d ColIndex=%d"), BstrText(*Text), ItemIndex, ColIndex), ItemName(ItemIndex));
}

void CMainDlg::OnDarkModeChange(VARIANT_BOOL Active)
{
    LogEvent(_T("DarkModeChange"), Format(_T("Active=%s"), Bool(Active)));
}

void CMainDlg::OnHighContrastChange(VARIANT_BOOL Active)
{
    LogEvent(_T("HighContrastChange"), Format(_T("Active=%s"), Bool(Active)));
}

void CMainDlg::OnDPIChanged(long DPI)
{
    if (!m_Tree)
        return;                             // while the dialog is created
    LogEvent(_T("DPIChanged"), Format(_T("DPI=%d"), DPI));
    SetPictures();
}
