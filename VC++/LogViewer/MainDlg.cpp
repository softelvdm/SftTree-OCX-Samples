/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/
/* SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md. */

#include "stdafx.h"
#include <shlwapi.h>
#include "MainDlg.h"

#pragma comment(lib, "shlwapi.lib")

#ifdef _DEBUG
#undef THIS_FILE
static char BASED_CODE THIS_FILE[] = __FILE__;
#endif

#define WM_APP_LAYOUT               (WM_APP + 1)

#ifndef WM_DPICHANGED
#define WM_DPICHANGED               0x02E0
#endif

/////////////////////////////////////////////////////////////////////////////
// Log Records

// The records are made up when they are needed, always the same for the same number. An application would read them from a file or a database.

#define FIRSTRECORDS    1000000         // records when the application starts
#define RECORDTIME      250             // milliseconds from one record to the next

enum { LEVEL_DEBUG, LEVEL_INFO, LEVEL_WARNING, LEVEL_ERROR, LEVELS };
static const LPCTSTR g_levels[LEVELS] = { _T("Debug"), _T("Info"), _T("Warning"), _T("Error") };

enum { SOURCE_CACHE, SOURCE_DATABASE, SOURCE_MAIL, SOURCE_PAYMENTS, SOURCE_SCHEDULER, SOURCE_WEB, SOURCES };
static const LPCTSTR g_sources[SOURCES] = { _T("Cache"), _T("Database"), _T("Mail"), _T("Payments"), _T("Scheduler"), _T("Web") };

static const struct {
    int level, source;
    LPCTSTR lpszText;
} g_messages[] = {
    { LEVEL_DEBUG, SOURCE_CACHE, _T("Session %d was found") },
    { LEVEL_DEBUG, SOURCE_CACHE, _T("Product %d was added") },
    { LEVEL_DEBUG, SOURCE_DATABASE, _T("Query returned %d rows") },
    { LEVEL_DEBUG, SOURCE_SCHEDULER, _T("Job %d isn't due yet") },
    { LEVEL_INFO, SOURCE_WEB, _T("GET /products/%d") },
    { LEVEL_INFO, SOURCE_WEB, _T("GET /orders/%d") },
    { LEVEL_INFO, SOURCE_WEB, _T("POST /cart/%d") },
    { LEVEL_INFO, SOURCE_MAIL, _T("Message %d was sent") },
    { LEVEL_INFO, SOURCE_PAYMENTS, _T("Payment %d was approved") },
    { LEVEL_INFO, SOURCE_SCHEDULER, _T("Job %d is finished") },
    { LEVEL_WARNING, SOURCE_WEB, _T("GET /products/%d was answered with 404, the product doesn't exist") },
    { LEVEL_WARNING, SOURCE_DATABASE, _T("Query %d took longer than expected") },
    { LEVEL_WARNING, SOURCE_MAIL, _T("Message %d couldn't be delivered and will be sent again") },
    { LEVEL_WARNING, SOURCE_CACHE, _T("Product %d was removed because memory is low") },
    { LEVEL_ERROR, SOURCE_DATABASE, _T("Transaction %d was rolled back because of a deadlock") },
    { LEVEL_ERROR, SOURCE_WEB, _T("POST /cart/%d was answered with 500, the server failed") },
    { LEVEL_ERROR, SOURCE_PAYMENTS, _T("Payment %d failed, the bank doesn't answer") },
};
#define MESSAGES        _countof(g_messages)
#define FIRST_WARNING   10              // index in g_messages
#define FIRST_ERROR     14

static void GetRecord(int record, RECORD& r)
{
    UINT hash = ((UINT) record + 1) * 2654435761u;

    hash = (hash ^ (hash >> 15)) * 2246822519u;
    hash ^= hash >> 13;
    int percent = hash % 1000;
    hash /= 1000;
    if (percent < 6)
        r.message = FIRST_ERROR + hash % (MESSAGES - FIRST_ERROR);
    else if (percent < 60)
        r.message = FIRST_WARNING + hash % (FIRST_ERROR - FIRST_WARNING);
    else
        r.message = hash % FIRST_WARNING;
    r.number = 1000 + hash % 8999;
    r.duration = percent < 60 ? 900 + hash % 4000 : 2 + hash % 180;
}

static CString FormatMessageText(const RECORD& r)
{
    CString strText;
    strText.Format(g_messages[r.message].lpszText, r.number);
    return strText;
}

static ULONGLONG LocalTimeInMilliseconds(void)
{
    SYSTEMTIME st;
    FILETIME ft;
    ULARGE_INTEGER t;
    GetLocalTime(&st);
    SystemTimeToFileTime(&st, &ft);
    t.LowPart = ft.dwLowDateTime;
    t.HighPart = ft.dwHighDateTime;
    return t.QuadPart / 10000;
}

CString CMainDlg::FormatTime(int record)
{
    SYSTEMTIME st;
    FILETIME ft;
    ULARGE_INTEGER t;
    CString strText;

    t.QuadPart = (m_startTime + (ULONGLONG) record * RECORDTIME) * 10000;
    ft.dwLowDateTime = t.LowPart;
    ft.dwHighDateTime = t.HighPart;
    FileTimeToSystemTime(&ft, &st);
    strText.Format(_T("%04d-%02d-%02d %02d:%02d:%02d.%03d"), st.wYear, st.wMonth, st.wDay, st.wHour, st.wMinute, st.wSecond, st.wMilliseconds);
    return strText;
}

static CString FormatNumber(int number)
{
    TCHAR szText[40], szDecimal[8], szThousand[8];
    NUMBERFMT format = { 0, 0, 3, szDecimal, szThousand, 1 };
    CString strNumber;

    GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_SDECIMAL, szDecimal, 8);
    GetLocaleInfo(LOCALE_USER_DEFAULT, LOCALE_STHOUSAND, szThousand, 8);
    strNumber.Format(_T("%d"), number);
    if (GetNumberFormat(LOCALE_USER_DEFAULT, 0, strNumber, &format, szText, 40))
        strNumber = szText;
    return strNumber;
}

/////////////////////////////////////////////////////////////////////////////
// Filter

#define ALL_LEVELS      ((1 << LEVELS) - 1)
#define ALL_SOURCES     ((1 << SOURCES) - 1)

int CMainDlg::RecordOfItem(int index)
{
    return m_fFiltered ? m_Items[index] : index;
}

// Returns the item of a record or, if the filter hides it, of the first one shown after it.
int CMainDlg::ItemOfRecord(int record)
{
    int low = 0, high = m_shown;

    if (!m_fFiltered)
        return min(record, m_shown - 1);
    while (low < high) {
        int middle = (low + high) / 2;
        if (m_Items[middle] < record)
            low = middle + 1;
        else
            high = middle;
    }
    return min(low, m_shown - 1);
}

// Filters the records that were added since the last call.
void CMainDlg::FilterRecords()
{
    if (!m_fFiltered) {
        m_shown = m_records;
        return;
    }
    for ( ; m_filtered < m_records; ++m_filtered) {
        RECORD record;
        GetRecord(m_filtered, record);
        if ((m_levelFilter & (1 << g_messages[record.message].level)) && (m_sourceFilter & (1 << g_messages[record.message].source)))
            m_Items.Add(m_filtered);
    }
    m_shown = (int) m_Items.GetCount();
}

/////////////////////////////////////////////////////////////////////////////
// Virtual Mode

enum { COL_RECORD, COL_TIME, COL_LEVEL, COL_SOURCE, COL_DURATION, COL_MESSAGE, COLUMNS };

// The tree control needs an item it displays.
void CMainDlg::OnTreeVirtualItem(long RowIndex, LPDISPATCH ItemObject)
{
    IVirtualItemPtr virtualItem = ItemObject;
    ISftTreeItemPtr item = virtualItem->Item;
    int number = RecordOfItem(RowIndex);
    RECORD record;
    CString strText;

    GetRecord(number, record);
    int level = g_messages[record.message].level;

    item->Cell[COL_RECORD]->Text = (LPCTSTR) FormatNumber(number + 1);
    item->Cell[COL_TIME]->Text = (LPCTSTR) FormatTime(number);
    item->Cell[COL_LEVEL]->Text = g_levels[level];
    item->Cell[COL_SOURCE]->Text = g_sources[g_messages[record.message].source];
    strText.Format(_T("%d ms"), record.duration);
    item->Cell[COL_DURATION]->Text = (LPCTSTR) strText;
    item->Cell[COL_MESSAGE]->Text = (LPCTSTR) FormatMessageText(record);
    if (m_hIcons[level])
        item->Cell[COL_LEVEL]->Image->IconHandle = (LONG_PTR) m_hIcons[level];
    if (level == LEVEL_ERROR && !m_Tree->HighContrastActive) {
        COLORREF color = m_Tree->DarkModeActive ? RGB(78, 34, 34) : RGB(255, 230, 230);
        for (short col = 0; col < COLUMNS; ++col)
            item->Cell[col]->BackColor = color;
    }
}

// While the scroll bar is dragged, a tooltip shows the time of the first record displayed.
void CMainDlg::OnTreeToolTipVScroll(BSTR* Text, long ItemIndex, short ColIndex)
{
    SysFreeString(*Text);
    *Text = FormatTime(RecordOfItem(ItemIndex)).AllocSysString();
}

/////////////////////////////////////////////////////////////////////////////
// Display

void CMainDlg::ShowDetails()
{
    int index = m_Tree->Items->Current;
    CString strText;

    if (index >= 0 && index < m_shown) {
        int number = RecordOfItem(index);
        RECORD record;
        GetRecord(number, record);
        strText.Format(_T("%s\r\n\r\nRecord %s, %s\r\n%s from %s, %d ms"), (LPCTSTR) FormatMessageText(record), (LPCTSTR) FormatNumber(number + 1),
            (LPCTSTR) FormatTime(number), g_levels[g_messages[record.message].level], g_sources[g_messages[record.message].source], record.duration);
    }
    SetDlgItemText(IDC_DETAILS, strText);
}

void CMainDlg::ShowStatus()
{
    CString strText = FormatNumber(m_records) + _T(" records");
    if (m_fFiltered)
        strText = FormatNumber(m_shown) + _T(" of ") + strText;
    SetDlgItemText(IDC_STATUS, strText);
}

void CMainDlg::SelectItem(int index)
{
    if (index >= 0) {
        m_Tree->Items->Current = index;
        m_Tree->Item[index]->Selected = VARIANT_TRUE;
        m_Tree->Item[index]->MakeVisible();
    }
    ShowDetails();
}

// Tells the tree control how many items there are now. It forgets the selection, so the application selects an item again.
void CMainDlg::UpdateCount(int record)
{
    m_Tree->BulkUpdate = VARIANT_TRUE;
    m_Tree->VirtualCount(m_shown);
    SelectItem(ItemOfRecord(record));
    m_Tree->BulkUpdate = VARIANT_FALSE;
    ShowStatus();
}

// Scrolls back when a larger window has room for more records than there are below the first one displayed.
void CMainDlg::FillWindow()
{
    long top = max(0, m_shown - m_Tree->Items->ShownComplete);
    if (m_Tree->Items->TopIndex > top)
        m_Tree->Items->TopIndex = top;
}

static int CountBits(int bits)
{
    int count = 0;
    for ( ; bits; bits &= bits - 1)
        ++count;
    return count;
}

void CMainDlg::SetFilter(int levels, int sources)
{
    int index = m_Tree->Items->Current;
    int record = index >= 0 && index < m_shown ? RecordOfItem(index) : 0;
    CString strText;

    m_levelFilter = levels ? levels : ALL_LEVELS;
    m_sourceFilter = sources ? sources : ALL_SOURCES;
    m_fFiltered = m_levelFilter != ALL_LEVELS || m_sourceFilter != ALL_SOURCES;
    m_Items.RemoveAll();
    m_filtered = 0;
    FilterRecords();

    strText = _T("Level");
    if (m_levelFilter != ALL_LEVELS)
        strText.Format(_T("Level (%d of %d)"), CountBits(m_levelFilter), LEVELS);
    m_Tree->Header[COL_LEVEL]->Text = (LPCTSTR) strText;
    strText = _T("Source");
    if (m_sourceFilter != ALL_SOURCES)
        strText.Format(_T("Source (%d of %d)"), CountBits(m_sourceFilter), SOURCES);
    m_Tree->Header[COL_SOURCE]->Text = (LPCTSTR) strText;
    UpdateCount(record);
}

void CMainDlg::OnFindNext()
{
    int index = m_Tree->Items->Current, i;
    CString strFind;

    GetDlgItemText(IDC_FIND, strFind);
    if (strFind.IsEmpty() || m_shown == 0) {
        GetDlgItem(IDC_FIND)->SetFocus();
        return;
    }
    CheckDlgButton(IDC_FOLLOW, BST_UNCHECKED);
    CWaitCursor wait;
    for (i = 1; i <= m_shown; ++i) {    // continues with the first record after the last one
        RECORD record;
        int found = (index + i) % m_shown;
        GetRecord(RecordOfItem(found), record);
        if (StrStrI(FormatMessageText(record), strFind)) {
            SelectItem(found);
            break;
        }
    }
    if (i > m_shown) {
        LPCTSTR lpszText = _T("The text was not found in the records shown.");
        SetDlgItemText(IDC_DETAILS, lpszText);
        m_Tree->Announce(lpszText, announceSftTreeWarning, VARIANT_TRUE);
    }
}

// Adds the records of the time that has passed, and shows the last one.
void CMainDlg::OnTimer(UINT_PTR id)
{
    int records = (int) ((LocalTimeInMilliseconds() - m_startTime) / RECORDTIME);

    if (IsDlgButtonChecked(IDC_FOLLOW) != BST_CHECKED || records <= m_records)
        return;
    m_records = records;
    FilterRecords();
    UpdateCount(m_records);
}

/////////////////////////////////////////////////////////////////////////////
// Menus

static void CreateFilterMenu(CMenu& menu, const LPCTSTR* lpszNames, int count, int filter, UINT idFirst)
{
    menu.CreatePopupMenu();
    for (int i = 0; i < count; ++i)
        menu.AppendMenu(MF_STRING | (filter & (1 << i) ? MF_CHECKED : MF_UNCHECKED), idFirst + i, lpszNames[i]);
}

// The filter buttons in the headers of the Level and Source columns open these menus.
void CMainDlg::OnTreeItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    long left, top, width, height;
    CMenu menu;

    if (AreaType != constSftTreeColumnHeaderButton || !m_Tree->Header[ColIndex]->GetButtonPositionPix(&left, &top, &width, &height))
        return;
    CPoint pt(left + width, top + height);
    ::ClientToScreen((HWND)(LONG_PTR) m_Tree->hWnd, &pt);
    if (ColIndex == COL_LEVEL)
        CreateFilterMenu(menu, g_levels, LEVELS, m_levelFilter, ID_LEVELS);
    else
        CreateFilterMenu(menu, g_sources, SOURCES, m_sourceFilter, ID_SOURCES);
    m_Tree->CancelMode();
    menu.TrackPopupMenu(TPM_RIGHTALIGN, pt.x, pt.y, this);
}

// The context menu has the filters too, so they can be used without a mouse.
void CMainDlg::OnTreeContextMenu(short Button, short Shift, OLE_XPOS_PIXELS x, OLE_YPOS_PIXELS y)
{
    HWND hwndTree = (HWND)(LONG_PTR) m_Tree->hWnd;
    long index = m_Tree->Items->Current;
    CMenu menu, levels, sources;
    CPoint pt(0, 0);

    if (x == -1 && y == -1) {           // Shift+F10
        long left, top, width, height;
        short span;
        if (index >= 0 && index < m_shown) {
            m_Tree->Item[index]->MakeVisible();
            if (m_Tree->Cell[index][COL_TIME]->GetPositionPix(&left, &top, &width, &height, &span))
                pt = CPoint(left, top + height);
        }
    } else {
        GetCursorPos(&pt);
        ::ScreenToClient(hwndTree, &pt);
        index = m_Tree->Items->HitTestPix(pt.x, pt.y);
        if (index >= 0 && index < m_shown) {
            CheckDlgButton(IDC_FOLLOW, BST_UNCHECKED);
            SelectItem(index);
        }
        index = m_Tree->Items->Current;
    }
    ::ClientToScreen(hwndTree, &pt);

    menu.CreatePopupMenu();
    if (index >= 0 && index < m_shown) {
        RECORD record;
        GetRecord(RecordOfItem(index), record);
        menu.AppendMenu(MF_STRING, ID_ONLYLEVEL, CString(_T("Only \"")) + g_levels[g_messages[record.message].level] + _T("\" &Records"));
        menu.AppendMenu(MF_STRING, ID_ONLYSOURCE, CString(_T("Only Records &from \"")) + g_sources[g_messages[record.message].source] + _T("\""));
        menu.AppendMenu(MF_SEPARATOR);
    }
    CreateFilterMenu(levels, g_levels, LEVELS, m_levelFilter, ID_LEVELS);
    CreateFilterMenu(sources, g_sources, SOURCES, m_sourceFilter, ID_SOURCES);
    menu.AppendMenu(MF_POPUP, (UINT_PTR) levels.Detach(), _T("&Level"));    // the menu deletes its submenus
    menu.AppendMenu(MF_POPUP, (UINT_PTR) sources.Detach(), _T("&Source"));
    menu.AppendMenu(MF_STRING | (m_fFiltered ? MF_ENABLED : MF_GRAYED), ID_SHOWALL, _T("Show &All Records"));
    m_Tree->CancelMode();
    menu.TrackPopupMenu(TPM_LEFTALIGN | TPM_RIGHTBUTTON, pt.x, pt.y, this);
}

// Returns FALSE if no record is selected.
BOOL CMainDlg::GetSelectedRecord(RECORD& record)
{
    int index = m_Tree->Items->Current;
    if (index < 0 || index >= m_shown)
        return FALSE;
    GetRecord(RecordOfItem(index), record);
    return TRUE;
}

void CMainDlg::OnOnlyLevel()
{
    RECORD record;
    if (GetSelectedRecord(record))
        SetFilter(1 << g_messages[record.message].level, m_sourceFilter);
}

void CMainDlg::OnOnlySource()
{
    RECORD record;
    if (GetSelectedRecord(record))
        SetFilter(m_levelFilter, 1 << g_messages[record.message].source);
}

void CMainDlg::OnShowAll()
{
    SetFilter(ALL_LEVELS, ALL_SOURCES);
}

void CMainDlg::OnLevel(UINT id)
{
    SetFilter(m_levelFilter ^ (1 << (id - ID_LEVELS)), m_sourceFilter);
}

void CMainDlg::OnSource(UINT id)
{
    SetFilter(m_levelFilter, m_sourceFilter ^ (1 << (id - ID_SOURCES)));
}

/////////////////////////////////////////////////////////////////////////////
// Initialization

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

// Loads the icons for the DPI of the monitor that shows the tree control. Debug records have none.
void CMainDlg::LoadIcons()
{
    int size = MulDiv(16, m_Tree->DPI, 96);
    HICON hOldIcons[LEVELS];

    memcpy(hOldIcons, m_hIcons, sizeof(hOldIcons));
    m_hIcons[LEVEL_INFO] = LoadStockIcon(SIID_INFO, size);
    m_hIcons[LEVEL_WARNING] = LoadStockIcon(SIID_WARNING, size);
    m_hIcons[LEVEL_ERROR] = LoadStockIcon(SIID_ERROR, size);

    m_Tree->VirtualImageSizes(0, 0, size, size, 0, 0, 0, 0);
    for (int i = 0; i < LEVELS; ++i)
        if (hOldIcons[i])
            DestroyIcon(hOldIcons[i]);
}

void CMainDlg::InitTree()
{
    static const struct { LPCTSTR lpszTitle; long width; } columns[COLUMNS] = {
        { _T("Record"), 70 }, { _T("Time"), 140 }, { _T("Level"), 110 }, { _T("Source"), 110 }, { _T("Duration"), 65 }, { _T("Message"), 340 },
    };

    // the tree control doesn't store any items, it asks for the ones it displays with the VirtualItem event
    m_Tree->VirtualMode = VARIANT_TRUE;

    // pixel values, such as column widths, are for 96 DPI
    m_Tree->PixelScaling = scalingSftTreeStretch;
    m_Tree->DarkMode = darkSftTreeAuto;
    m_Tree->HighContrastMode = highContrastSftTreeAuto;

    for (short col = 0; col < COLUMNS; ++col) {
        m_Tree->Column[col]->WidthPix = columns[col].width;
        m_Tree->Header[col]->Text = columns[col].lpszTitle;
        m_Tree->Header[col]->RemainUp = VARIANT_TRUE;
    }
    m_Tree->Column[COL_RECORD]->CellHAlign = halignSftTreeRight;
    m_Tree->Header[COL_RECORD]->TextHAlign = halignSftTreeRight;
    m_Tree->Column[COL_DURATION]->CellHAlign = halignSftTreeRight;
    m_Tree->Header[COL_DURATION]->TextHAlign = halignSftTreeRight;
    m_Tree->Column[COL_MESSAGE]->ToolTip = VARIANT_TRUE;
    m_Tree->Header[COL_LEVEL]->Button = headerButtonSftTreeFilter;
    m_Tree->Header[COL_SOURCE]->Button = headerButtonSftTreeFilter;
    m_Tree->RowHeaders->Appearance = rowheaderSftTreeNone;
    m_Tree->Scrollbars = scrollSftTreeBoth;
    m_Tree->Headers->Resizable = resizeSftTreeOne;
    m_Tree->Headers->Reorderable = VARIANT_TRUE;
    m_Tree->ColumnsObj->OpenEnded = VARIANT_TRUE;

    m_Tree->ShowTruncated = VARIANT_TRUE;
    m_Tree->Items->TreeLineStyle = treeSftTreeNone;
    m_Tree->Items->GridStyle = gridSftTreeBoth;
    m_Tree->Items->SelectStyle = selectSftTreeAll;
    m_Tree->Items->SelectionArea = selSftTreeAll;
    m_Tree->Items->CharSearchMode = searchSftTreeNone;
    m_Tree->Items->ScrollTips = VARIANT_TRUE;       // the time while the scroll bar is dragged, see OnTreeToolTipVScroll
    m_Tree->Items->CalcLimit = 100;                 // items looked at for the best column width
    LoadIcons();
}

/////////////////////////////////////////////////////////////////////////////
// Layout

// How far the edges of the controls move when the dialog grows, in percent of its additional width and height
static const CDialogLayout::ANCHOR g_anchors[] = {
    { IDC_TREE, 0, 0, 100, 100 },
    { IDC_STATUS, 100, 0, 100, 0 },
    { IDC_DETAILS, 0, 100, 100, 100 },
    { 0, 0, 0, 0, 0 },                  // all others
};

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

BEGIN_MESSAGE_MAP(CMainDlg, CDialog)
    ON_BN_CLICKED(IDC_FINDNEXT, OnFindNext)
    ON_COMMAND(ID_ONLYLEVEL, OnOnlyLevel)
    ON_COMMAND(ID_ONLYSOURCE, OnOnlySource)
    ON_COMMAND(ID_SHOWALL, OnShowAll)
    ON_COMMAND_RANGE(ID_LEVELS, ID_LEVELS + LEVELS - 1, OnLevel)
    ON_COMMAND_RANGE(ID_SOURCES, ID_SOURCES + SOURCES - 1, OnSource)
    ON_WM_TIMER()
    ON_WM_DESTROY()
    ON_WM_SIZE()
    ON_WM_GETMINMAXINFO()
    ON_MESSAGE(WM_DPICHANGED, OnDpiChanged)
    ON_MESSAGE(WM_APP_LAYOUT, OnAppLayout)
END_MESSAGE_MAP()

BEGIN_EVENTSINK_MAP(CMainDlg, CDialog)
    ON_EVENT(CMainDlg, IDC_TREE, 31 /* VirtualItem */, OnTreeVirtualItem, VTS_I4 VTS_DISPATCH)
    ON_EVENT(CMainDlg, IDC_TREE, 34 /* SelectionChange */, OnTreeSelectionChange, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 4 /* ItemClick */, OnTreeItemClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 5 /* ItemDblClick */, OnTreeItemDblClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 28 /* ToolTipVScroll */, OnTreeToolTipVScroll, VTS_PBSTR VTS_I4 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_KEYDOWN, OnTreeKeyDown, VTS_PI2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 35 /* ContextMenu */, OnTreeContextMenu, VTS_I2 VTS_I2 VTS_XPOS_PIXELS VTS_YPOS_PIXELS)
    ON_EVENT(CMainDlg, IDC_TREE, 52 /* DarkModeChange */, OnTreeColorsChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 53 /* HighContrastChange */, OnTreeColorsChange, VTS_BOOL)
    ON_EVENT(CMainDlg, IDC_TREE, 54 /* DPIChanged */, OnTreeDPIChanged, VTS_I4)
END_EVENTSINK_MAP()

CMainDlg::CMainDlg(CWnd* pParent) : CDialog(CMainDlg::IDD, pParent)
{
    m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
    memset(m_hIcons, 0, sizeof(m_hIcons));
    m_records = FIRSTRECORDS;
    m_startTime = LocalTimeInMilliseconds() - (ULONGLONG) m_records * RECORDTIME;
    m_levelFilter = ALL_LEVELS;
    m_sourceFilter = ALL_SOURCES;
    m_fFiltered = FALSE;
    m_shown = m_filtered = 0;
    m_Items.SetSize(0, 100000);         // grows in steps of 100,000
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
    InitTree();
    SetFilter(ALL_LEVELS, ALL_SOURCES);
    m_Tree->Items->RecalcHorizontalExtent();
    m_Tree->Splitter->MakeOptimal();
    SelectItem(m_shown - 1);
    SftDarkMode_ApplyToDialog(m_hWnd);
    m_Layout.Init(this, g_anchors, m_Tree->DPI);
    CenterWindow();
    SetTimer(1, RECORDTIME, NULL);
    GetDlgItem(IDC_TREE)->SetFocus();
    return FALSE;                       // the focus is set
}

void CMainDlg::OnOK()
{
    // the Enter key doesn't close the dialog
}

void CMainDlg::OnDestroy()
{
    KillTimer(1);
    m_Tree = NULL;
    CDialog::OnDestroy();
    for (int i = 0; i < LEVELS; ++i)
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
    FillWindow();
    return 0;
}

void CMainDlg::OnTreeKeyDown(short* KeyCode, short Shift)
{
    if (*KeyCode == VK_F3) {
        OnFindNext();
        *KeyCode = 0;                   // handled
    }
}

void CMainDlg::OnTreeSelectionChange()
{
    CheckDlgButton(IDC_FOLLOW, BST_UNCHECKED);
    ShowDetails();
}

void CMainDlg::OnTreeItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    if (AreaType == constSftTreeColumnRes) {
        if (ColIndex >= 0)
            m_Tree->Column[ColIndex]->MakeOptimal();
        else
            m_Tree->Splitter->MakeOptimal();
        m_Tree->Items->RecalcHorizontalExtent();
    }
}

// Windows switched between light and dark mode or to a contrast theme
void CMainDlg::OnTreeColorsChange(BOOL Active)
{
    if (m_Tree)
        m_Tree->VirtualItemChanged(-1); // the colors of all items
}

// The dialog moved to a monitor with another DPI. The event also occurs while the dialog is created.
void CMainDlg::OnTreeDPIChanged(long DPI)
{
    if (m_Tree) {
        LoadIcons();
        m_Tree->Item[m_Tree->Items->Current]->MakeVisible();
    }
}
