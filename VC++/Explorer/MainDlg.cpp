/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/
/* SftTree/OCX 8.0 sample. Guide: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0.txt, API reference: https://softelvdm.com/Vault/Softelvdm.com/llms/SftTree-OCX-8.0-reference.txt - see AGENTS.md. */

#include "stdafx.h"
#include <shlobj.h>
#include <shlwapi.h>
#include "MainDlg.h"

#pragma comment(lib, "shlwapi.lib")

#ifdef _DEBUG
#undef THIS_FILE
static char BASED_CODE THIS_FILE[] = __FILE__;
#endif

#define WM_APP_LAYOUT               (WM_APP + 1)
#define WM_APP_READFOLDER           (WM_APP + 2)
#define WM_APP_COPY                 (WM_APP + 3)

#ifndef WM_DPICHANGED
#define WM_DPICHANGED               0x02E0
#endif

enum { COL_NAME, COL_MODIFIED, COL_TYPE, COL_SIZE, COLUMNS };

/////////////////////////////////////////////////////////////////////////////
// Icons

// Returns the index of a file's icon in the image list, and what Windows calls this type of file.
int CMainDlg::GetImage(const CString& strPath, BOOL fFolder, CString& strType)
{
    SHFILEINFO info = { 0 };
    UINT flags = SHGFI_SYSICONINDEX | SHGFI_TYPENAME;
    int image = 0;

    // most icons depend on the extension only, so there is no need to read the file
    LPCTSTR lpszExtension = PathFindExtension(strPath);
    if (!fFolder && lstrcmpi(lpszExtension, _T(".exe")) && lstrcmpi(lpszExtension, _T(".lnk")) && lstrcmpi(lpszExtension, _T(".ico")))
        flags |= SHGFI_USEFILEATTRIBUTES;
    SHGetFileInfo(strPath, fFolder ? FILE_ATTRIBUTE_DIRECTORY : FILE_ATTRIBUTE_NORMAL, &info, sizeof(info), flags);
    strType = info.szTypeName;

    if (!m_ImageOf.Lookup(info.iIcon, image)) {
        CComPtr<IShellItemImageFactory> pFactory;
        SIZE size;
        HBITMAP hBitmap;
        int cx, cy;
        ImageList_GetIconSize(m_Images, &cx, &cy);
        size.cx = cx;
        size.cy = cy;
        if (SUCCEEDED(SHCreateItemFromParsingName(strPath, NULL, IID_PPV_ARGS(&pFactory))) && SUCCEEDED(pFactory->GetImage(size, SIIGBF_ICONONLY, &hBitmap))) {
            image = ImageList_Add(m_Images, hBitmap, NULL);
            ::DeleteObject(hBitmap);
            m_ImageOf[info.iIcon] = image;
        }
    }
    return image;
}

// Loads the icons in the size for the DPI of the monitor that shows the tree control.
void CMainDlg::LoadImages()
{
    int size = MulDiv(16, m_Tree->DPI, 96);
    CImageList oldImages;               // used by the items until they have their new pictures
    CString strType;

    oldImages.Attach(m_Images.Detach());
    m_ImageOf.RemoveAll();
    m_Images.Create(size, size, ILC_COLOR32, 50, 50);

    m_Tree->BulkUpdate = VARIANT_TRUE;
    m_Tree->Items->ClearItemImages();
    int image = GetImage(FileOf(0).strPath, TRUE, strType);
    LONG_PTR hImages = (LONG_PTR) m_Images.GetSafeHandle();
    m_Tree->Items->ItemImageExpandable->SetImageListH(hImages, (short) image);  // every item has a picture of its own, these define the size
    m_Tree->Items->ItemImageExpanded->SetImageListH(hImages, (short) image);
    m_Tree->Items->ItemImageLeaf->SetImageListH(hImages, (short) image);
    for (long index = 0; index < m_Tree->Items->Count; ++index)
        m_Tree->Item[index]->Image->SetImageListH(hImages, (short) GetImage(FileOf(index).strPath, FileOf(index).fFolder, strType));
    m_Tree->BulkUpdate = VARIANT_FALSE;
}

/////////////////////////////////////////////////////////////////////////////
// Items

FILEITEM& CMainDlg::FileOf(long index)
{
    return m_Files[m_Tree->Item[index]->ID];
}

// Returns the item itself if it is a folder, otherwise the folder it is in.
long CMainDlg::FolderOf(long index)
{
    return FileOf(index).fFolder ? index : m_Tree->Item[index]->Parent;
}

static CString FormatSize(ULONGLONG size)
{
    TCHAR szSize[40];
    return StrFormatByteSizeW(size, szSize, 40);
}

static CString FormatDate(const FILETIME& ft)
{
    SYSTEMTIME utc, st;
    TCHAR szDate[80], szTime[80];
    if (!FileTimeToSystemTime(&ft, &utc) || !SystemTimeToTzSpecificLocalTime(NULL, &utc, &st) ||
            !GetDateFormat(LOCALE_USER_DEFAULT, DATE_SHORTDATE, &st, NULL, szDate, 80) || !GetTimeFormat(LOCALE_USER_DEFAULT, TIME_NOSECONDS, &st, NULL, szTime, 80))
        return CString();
    return CString(szDate) + _T(" ") + szTime;
}

void CMainDlg::AddItem(long index, short level, LPCTSTR lpszName, const FILEITEM& file)
{
    CString strType;

    m_Tree->Items->Insert(index, lpszName);
    ISftTreeItemPtr pItem = m_Tree->Item[index];
    pItem->Level = level;
    m_Files[pItem->ID] = file;
    if (m_Images.GetSafeHandle())       // otherwise LoadImages follows
        pItem->Image->SetImageListH((LONG_PTR) m_Images.GetSafeHandle(), (short) GetImage(file.strPath, file.fFolder, strType));
    pItem->Cell[COL_TYPE]->Text = (LPCTSTR) strType;
    if (file.modified.dwHighDateTime)
        pItem->Cell[COL_MODIFIED]->Text = (LPCTSTR) FormatDate(file.modified);
    if (file.fFolder)
        pItem->Expandable = VARIANT_TRUE;   // its files are read when it is expanded
    else
        pItem->Cell[COL_SIZE]->Text = (LPCTSTR) FormatSize(file.size);
}

// Adds the user's folders and the drives of this PC, or the folder on the command line.
void CMainDlg::LoadRoots()
{
    static const KNOWNFOLDERID folders[] = { FOLDERID_Desktop, FOLDERID_Documents, FOLDERID_Downloads, FOLDERID_Pictures };
    CStringArray roots;

    if (__argc > 1 && PathIsDirectory(__targv[1])) {
        TCHAR szPath[MAX_PATH];
        if (GetFullPathName(__targv[1], MAX_PATH, szPath, NULL))
            roots.Add(szPath);
    }
    if (roots.IsEmpty()) {
        for (int i = 0; i < _countof(folders); ++i) {
            CComHeapPtr<WCHAR> pPath;
            if (SUCCEEDED(SHGetKnownFolderPath(folders[i], 0, NULL, &pPath)))
                roots.Add(CString(pPath));
        }
        DWORD drives = GetLogicalDrives();
        for (TCHAR letter = 'A'; letter <= 'Z'; ++letter)
            if (drives & (1 << (letter - 'A')))
                roots.Add(CString(letter) + _T(":\\"));
    }

    m_Tree->BulkUpdate = VARIANT_TRUE;
    for (int i = 0; i < roots.GetCount(); ++i) {
        SHFILEINFO info = { 0 };
        FILEITEM file = { roots[i], TRUE, 0, { 0, 0 } };
        SHGetFileInfo(roots[i], 0, &info, sizeof(info), SHGFI_DISPLAYNAME | SHGFI_TYPENAME);
        AddItem(i, 0, info.szDisplayName[0] ? info.szDisplayName : roots[i], file);
        m_Tree->Cell[i][COL_TYPE]->Text = info.szTypeName;
    }
    m_Tree->BulkUpdate = VARIANT_FALSE;
    LoadImages();
    if (roots.GetCount() == 1)
        ReadFolder(0);
    SelectOnly(0);
}

// Reads the files of a folder, again if it already has some, and expands it.
void CMainDlg::ReadFolder(long index)
{
    ISftTreeItemPtr pParent = m_Tree->Item[index];
    CString strPath = FileOf(index).strPath;
    short level = pParent->Level + 1;
    long next = index + 1, i;
    WIN32_FIND_DATA data;
    CWaitCursor wait;

    if (strPath.Right(1) != _T("\\"))
        strPath += _T("\\");
    HANDLE hFind = FindFirstFileEx(strPath + _T("*"), FindExInfoBasic, &data, FindExSearchNameMatch, NULL, FIND_FIRST_EX_LARGE_FETCH);
    if (hFind == INVALID_HANDLE_VALUE && GetLastError() != ERROR_FILE_NOT_FOUND) {
        LPTSTR lpszError = NULL;
        FormatMessage(FORMAT_MESSAGE_ALLOCATE_BUFFER | FORMAT_MESSAGE_FROM_SYSTEM | FORMAT_MESSAGE_MAX_WIDTH_MASK, NULL, GetLastError(), 0, (LPTSTR) &lpszError, 0, NULL);
        pParent->Collapse(VARIANT_TRUE);
        ShowMessage(lpszError ? lpszError : _T("This folder can't be read."));
        LocalFree(lpszError);
        return;
    }

    m_Tree->BulkUpdate = VARIANT_TRUE;
    for (i = index + pParent->DependentAllCount; i > index; --i)
        m_Files.erase(m_Tree->Item[i]->ID);
    pParent->Expandable = VARIANT_FALSE;    // deletes the items it has
    pParent->Expandable = VARIANT_TRUE;
    pParent->Expand(VARIANT_TRUE, VARIANT_FALSE);
    if (hFind != INVALID_HANDLE_VALUE) {
        do {
            if ((data.dwFileAttributes & FILE_ATTRIBUTE_HIDDEN) || lstrcmp(data.cFileName, _T(".")) == 0 || lstrcmp(data.cFileName, _T("..")) == 0)
                continue;
            FILEITEM file = { strPath + data.cFileName, (data.dwFileAttributes & FILE_ATTRIBUTE_DIRECTORY) != 0, 0, data.ftLastWriteTime };
            if (!file.fFolder)
                file.size = ((ULONGLONG) data.nFileSizeHigh << 32) | data.nFileSizeLow;
            AddItem(next++, level, data.cFileName, file);
        } while (FindNextFile(hFind, &data));
        FindClose(hFind);
    }
    if (next == index + 1)
        pParent->Expandable = VARIANT_FALSE;
    else
        SortFolder(index);
    m_Tree->Items->RecalcHorizontalExtent();
    m_Tree->BulkUpdate = VARIANT_FALSE;
}

// An item was expanded, also by the control itself while files are dragged over a folder.
// Items can't be changed in this event, so the folder is read afterwards.
void CMainDlg::OnTreeItemExpanded(long ItemIndex)
{
    if (ItemIndex >= 0 && m_Tree->Item[ItemIndex]->DependentCount == 0)
        PostMessage(WM_APP_READFOLDER, ItemIndex);
}

LRESULT CMainDlg::OnAppReadFolder(WPARAM wParam, LPARAM lParam)
{
    long index = (long) wParam;
    if (m_Tree->Item[index]->Expandable && m_Tree->Item[index]->DependentCount == 0)
        ReadFolder(index);
    return 0;
}

/////////////////////////////////////////////////////////////////////////////
// Selection

void CMainDlg::SelectOnly(long index)
{
    m_Tree->Items->SelectRange(0, m_Tree->Items->Count - 1, VARIANT_FALSE);
    m_Tree->Items->Current = index;
    m_Tree->Item[index]->Selected = VARIANT_TRUE;
    m_Tree->Item[index]->MakeVisible();
    ShowSelection();
}

// Returns the selected files and folders without those in a selected folder.
void CMainDlg::GetSelectedFiles(CStringArray& files)
{
    for (long index = 0; index < m_Tree->Items->Count; ++index)
        if (m_Tree->Item[index]->Selected) {
            files.Add(FileOf(index).strPath);
            index += m_Tree->Item[index]->DependentAllCount;
        }
}

// The footer shows how many items are selected and how large the files are.
void CMainDlg::ShowSelection()
{
    long count = m_Tree->Items->SelectionCount;
    ULONGLONG size = 0;
    CString strText;

    for (long i = 0; i < count; ++i)
        size += FileOf(m_Tree->Items->Selection(i)).size;
    strText.Format(_T("%d selected"), count);
    m_Tree->Footer[COL_NAME]->Text = (LPCTSTR) strText;
    m_Tree->Footer[COL_SIZE]->Text = size > 0 ? (LPCTSTR) FormatSize(size) : _T("");
    SetDlgItemText(IDC_STATUS, FileOf(m_Tree->Items->Current).strPath);
    GetDlgItem(IDC_OPENFILE)->EnableWindow(count > 0);
    GetDlgItem(IDC_SHOWFILE)->EnableWindow(count > 0);
    GetDlgItem(IDC_COPY)->EnableWindow(count > 0);
}

void CMainDlg::OnTreeSelectionChange()
{
    ShowSelection();
}

// Shows a message below the tree control. Screen readers read it.
void CMainDlg::ShowMessage(LPCTSTR lpszText)
{
    SetDlgItemText(IDC_STATUS, lpszText);
    m_Tree->Announce(lpszText, announceSftTreeWarning, VARIANT_TRUE);
}

/////////////////////////////////////////////////////////////////////////////
// Sort Order

// Folders come first, and items with the same size, type or date are in the order of their names.
void CMainDlg::OnTreeSortCompare(LPCTSTR StringVal1, LPCTSTR StringVal2, long ItemData1, long ItemData2, short* RetVal)
{
    const FILEITEM& file1 = FileOf(ItemData1);
    const FILEITEM& file2 = FileOf(ItemData2);
    short col = m_Tree->Headers->SortedColumn;
    int diff = 0;

    if (file1.fFolder != file2.fFolder) {
        *RetVal = file1.fFolder ? -1 : 1;
        return;
    }
    switch (col) {
    case COL_MODIFIED: diff = CompareFileTime(&file1.modified, &file2.modified); break;
    case COL_TYPE: diff = lstrcmpi(StringVal1, StringVal2); break;
    case COL_SIZE: diff = file1.size < file2.size ? -1 : file1.size > file2.size; break;
    }
    if (diff == 0)
        diff = StrCmpLogicalW(file1.strPath, file2.strPath);
    if (col >= 0 && m_Tree->Header[col]->SortIndicator == sortIndicatorSftTreeDescending)
        diff = -diff;
    *RetVal = diff < 0 ? -1 : diff > 0;
}

// SortDependents sorts one level, so it is called for every folder that was read.
void CMainDlg::SortFolder(long index)
{
    m_Tree->Items->SortDependents(index, max(COL_NAME, m_Tree->Headers->SortedColumn), sortSftTreeEventWithIndex);
    for (long child = m_Tree->Item[index]->FirstDependent; child >= 0; child = m_Tree->Item[child]->NextSibling)
        if (m_Tree->Item[child]->DependentCount > 0)
            SortFolder(child);
}

// A click on a header has changed the sort indicators. Sorting drops the selection, so the same items are selected again afterwards.
void CMainDlg::SortAll()
{
    CArray<long> selected;
    long current = m_Tree->Item[m_Tree->Items->Current]->ID, index;
    int i;

    for (i = 0; i < m_Tree->Items->SelectionCount; ++i)
        selected.Add(m_Tree->Item[m_Tree->Items->Selection(i)]->ID);

    m_Tree->BulkUpdate = VARIANT_TRUE;
    for (index = 0; index >= 0; index = m_Tree->Item[index]->NextSibling)
        if (m_Tree->Item[index]->DependentCount > 0)
            SortFolder(index);
    m_Tree->Items->SelectRange(0, m_Tree->Items->Count - 1, VARIANT_FALSE);
    m_Tree->Items->Current = m_Tree->Items->ItemIndex[current];
    for (i = 0; i < selected.GetCount(); ++i)
        m_Tree->Item[m_Tree->Items->ItemIndex[selected[i]]]->Selected = VARIANT_TRUE;
    m_Tree->Item[m_Tree->Items->Current]->MakeVisible();
    m_Tree->BulkUpdate = VARIANT_FALSE;
}

/////////////////////////////////////////////////////////////////////////////
// Commands

// Expands or collapses a folder, or opens a file with the application Windows has for it.
void CMainDlg::OpenItem(long index)
{
    ISftTreeItemPtr pItem = m_Tree->Item[index];

    if (!FileOf(index).fFolder)
        ShellExecute(m_hWnd, NULL, FileOf(index).strPath, NULL, NULL, SW_SHOWNORMAL);
    else if (pItem->Expanded)
        pItem->Collapse(VARIANT_TRUE);
    else if (pItem->Expandable)
        pItem->Expand(VARIANT_TRUE, VARIANT_FALSE);
}

void CMainDlg::OnTreeItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    if (AreaType == constSftTreeButton)
        OpenItem(ItemIndex);
    else if (AreaType == constSftTreeColumnHeader)
        SortAll();
}

// The Enter key raises this event too.
void CMainDlg::OnTreeItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift)
{
    if (AreaType == constSftTreeColumnRes) {
        m_Tree->Column[ColIndex]->MakeOptimal();
        m_Tree->Items->RecalcHorizontalExtent();
    } else if (ItemIndex >= 0)
        OpenItem(ItemIndex);
}

void CMainDlg::OnOpenFile()
{
    OpenItem(m_Tree->Items->Current);
}

void CMainDlg::OnShowFile()
{
    PIDLIST_ABSOLUTE id = ILCreateFromPath(FileOf(m_Tree->Items->Current).strPath);
    if (id) {
        SHOpenFolderAndSelectItems(id, 0, NULL, 0);
        ILFree(id);
    }
}

// Reads the current folder again.
void CMainDlg::OnRefresh()
{
    long index = FolderOf(m_Tree->Items->Current);
    ReadFolder(index);
    SelectOnly(index);
}

// The files are on the clipboard as File Explorer puts them there: a DROPFILES structure, followed by the names.
void CMainDlg::OnCopyFiles()
{
    CStringArray files;
    size_t length = 1;
    int i;

    GetSelectedFiles(files);
    for (i = 0; i < files.GetCount(); ++i)
        length += files[i].GetLength() + 1;
    if (files.IsEmpty() || !OpenClipboard())
        return;
    EmptyClipboard();
    HGLOBAL hFiles = GlobalAlloc(GHND, sizeof(DROPFILES) + length * sizeof(TCHAR));
    DROPFILES* pFiles = hFiles ? (DROPFILES*) GlobalLock(hFiles) : NULL;
    if (pFiles) {
        LPTSTR lpszName = (LPTSTR) (pFiles + 1);
        pFiles->pFiles = sizeof(DROPFILES);
        pFiles->fWide = TRUE;
        for (i = 0; i < files.GetCount(); ++i) {
            _tcscpy_s(lpszName, length, files[i]);
            lpszName += files[i].GetLength() + 1;
            length -= files[i].GetLength() + 1;
        }
        GlobalUnlock(hFiles);
        SetClipboardData(CF_HDROP, hFiles);
    }
    CloseClipboard();
}

void CMainDlg::OnPasteFiles()
{
    CStringArray files;

    if (OpenClipboard()) {
        HDROP hFiles = (HDROP) GetClipboardData(CF_HDROP);
        UINT count = hFiles ? DragQueryFile(hFiles, 0xFFFFFFFF, NULL, 0) : 0;
        for (UINT i = 0; i < count; ++i) {
            CString strFile;
            UINT length = DragQueryFile(hFiles, i, NULL, 0);
            DragQueryFile(hFiles, i, strFile.GetBuffer(length), length + 1);
            strFile.ReleaseBuffer();
            files.Add(strFile);
        }
        CloseClipboard();
    }
    if (files.IsEmpty())
        ShowMessage(_T("There are no files on the clipboard."));
    else
        CopyTo(files, FileOf(FolderOf(m_Tree->Items->Current)).strPath);
}

// Windows shows the progress and asks before it replaces anything. Copying can be undone in File Explorer.
void CMainDlg::CopyTo(const CStringArray& files, const CString& strFolder)
{
    CComPtr<IFileOperation> pOperation;
    CComPtr<IShellItem> pFolder;
    int count = 0;

    if (FAILED(pOperation.CoCreateInstance(CLSID_FileOperation)) || FAILED(SHCreateItemFromParsingName(strFolder, NULL, IID_PPV_ARGS(&pFolder))))
        return;
    pOperation->SetOperationFlags(FOF_ALLOWUNDO | FOF_NOCONFIRMMKDIR);
    pOperation->SetOwnerWindow(m_hWnd);
    for (int i = 0; i < files.GetCount(); ++i) {
        CComPtr<IShellItem> pFile;
        CString strParent = files[i];
        PathRemoveFileSpec(strParent.GetBuffer());
        strParent.ReleaseBuffer();
        if (strParent.CompareNoCase(strFolder) != 0 && SUCCEEDED(SHCreateItemFromParsingName(files[i], NULL, IID_PPV_ARGS(&pFile))) &&
                SUCCEEDED(pOperation->CopyItem(pFile, pFolder, NULL, NULL)))
            ++count;
    }
    if (count > 0)
        pOperation->PerformOperations();

    // shows the folder with its new files
    for (long index = 0; index < m_Tree->Items->Count; ++index)
        if (FileOf(index).strPath.CompareNoCase(strFolder) == 0) {
            ReadFolder(index);
            SelectOnly(index);
            break;
        }
}

void CMainDlg::OnTreeKeyDown(short* KeyCode, short Shift)
{
    if (*KeyCode == VK_F5)
        OnRefresh();
    else if (Shift == constSftTreeCtrlMask && *KeyCode == 'C')
        OnCopyFiles();
    else if (Shift == constSftTreeCtrlMask && *KeyCode == 'V')
        OnPasteFiles();
    else
        return;
    *KeyCode = 0;                       // handled
}

// The menu opens at the mouse pointer, or below the current item when it was opened with the keyboard.
void CMainDlg::OnTreeContextMenu(short Button, short Shift, OLE_XPOS_PIXELS x, OLE_YPOS_PIXELS y)
{
    HWND hwndTree = (HWND)(LONG_PTR) m_Tree->hWnd;
    long index = m_Tree->Items->Current;
    CMenu menu;
    CPoint pt(0, 0);

    if (x == -1 && y == -1) {           // Shift+F10
        long left, top, width, height;
        short span;
        m_Tree->Item[index]->MakeVisible();
        if (m_Tree->Cell[index][COL_NAME]->GetPositionPix(&left, &top, &width, &height, &span))
            pt = CPoint(left, top + height);
    } else {
        GetCursorPos(&pt);
        ::ScreenToClient(hwndTree, &pt);
        index = m_Tree->Items->HitTestPix(pt.x, pt.y);
        if (index >= 0 && index < m_Tree->Items->Count) {
            if (m_Tree->Item[index]->Selected)
                m_Tree->Items->Current = index;
            else
                SelectOnly(index);
        }
    }
    ::ClientToScreen(hwndTree, &pt);

    UINT selected = m_Tree->Items->SelectionCount > 0 ? MF_ENABLED : MF_GRAYED;
    menu.CreatePopupMenu();
    menu.AppendMenu(MF_STRING | selected, IDC_OPENFILE, _T("&Open\tEnter"));
    menu.AppendMenu(MF_STRING | selected, IDC_SHOWFILE, _T("&Show in Explorer"));
    menu.AppendMenu(MF_SEPARATOR);
    menu.AppendMenu(MF_STRING | selected, IDC_COPY, _T("&Copy\tCtrl+C"));
    menu.AppendMenu(MF_STRING | (IsClipboardFormatAvailable(CF_HDROP) ? MF_ENABLED : MF_GRAYED), IDC_PASTE, _T("&Paste\tCtrl+V"));
    menu.AppendMenu(MF_SEPARATOR);
    menu.AppendMenu(MF_STRING, IDC_REFRESH, _T("&Refresh\tF5"));
    m_Tree->CancelMode();
    menu.TrackPopupMenu(TPM_LEFTALIGN | TPM_RIGHTBUTTON, pt.x, pt.y, this);
}

/////////////////////////////////////////////////////////////////////////////
// Drag and Drop

// The user drags the selected files and folders. They can be dropped on any application that accepts files.
void CMainDlg::OnTreeOLEStartDrag(LPDISPATCH* Data, long* AllowedEffects)
{
    IVDMDataObjectPtr pData = *Data;
    CStringArray files;

    GetSelectedFiles(files);
    for (int i = 0; i < files.GetCount(); ++i)
        pData->Files->Add((LPCTSTR) files[i], vtMissing);
    pData->SetData(vtMissing, (short) sftCFFiles);
    *AllowedEffects = DROPEFFECT_COPY;
}

// Returns the folder for files dropped at a position. Files dropped on a file go into the folder it is in.
long CMainDlg::GetDropFolder(float x, float y)
{
    long index = m_Tree->Items->HitTest(x, y);
    return index >= 0 && index < m_Tree->Items->Count ? FolderOf(index) : -1;
}

// The control highlights the item under the mouse pointer, and scrolls and expands folders.
void CMainDlg::OnTreeOLEDragOver(LPDISPATCH* Data, long* Effect, short* Button, short* Shift, float* x, float* y, short* State)
{
    IVDMDataObjectPtr pData = *Data;
    CString strText, strOldText;
    long index = -1;

    if (*State != leaveSftTree && pData->GetFormat(sftCFFiles))
        index = GetDropFolder(*x, *y);
    *Effect = index >= 0 ? DROPEFFECT_COPY : DROPEFFECT_NONE;
    if (index >= 0)
        strText = _T("Copy to ") + FileOf(index).strPath;
    GetDlgItemText(IDC_STATUS, strOldText);
    if (strText != strOldText)
        SetDlgItemText(IDC_STATUS, strText);
}

// The files are copied after this event, so the application they come from doesn't have to wait.
void CMainDlg::OnTreeOLEDragDrop(LPDISPATCH* Data, long* Effect, short* Button, short* Shift, float* x, float* y)
{
    IVDMDataObjectPtr pData = *Data;
    long index = GetDropFolder(*x, *y);

    m_Dropped.RemoveAll();
    for (long i = 1; i <= pData->Files->Count; ++i)
        m_Dropped.Add((LPCTSTR) pData->Files->GetItem(i));
    if (index >= 0 && !m_Dropped.IsEmpty()) {
        *Effect = DROPEFFECT_COPY;
        m_strDropFolder = FileOf(index).strPath;
        PostMessage(WM_APP_COPY);
    }
}

LRESULT CMainDlg::OnAppCopy(WPARAM wParam, LPARAM lParam)
{
    CopyTo(m_Dropped, m_strDropFolder);
    return 0;
}

/////////////////////////////////////////////////////////////////////////////
// Initialization

void CMainDlg::InitTree()
{
    static const struct { LPCTSTR lpszTitle; long width; } columns[COLUMNS] = {
        { _T("Name"), 330 }, { _T("Modified"), 130 }, { _T("Type"), 200 }, { _T("Size"), 80 },
    };

    // pixel values, such as column widths, are for 96 DPI
    m_Tree->PixelScaling = scalingSftTreeStretch;
    m_Tree->DarkMode = darkSftTreeAuto;
    m_Tree->HighContrastMode = highContrastSftTreeAuto;

    for (short col = 0; col < COLUMNS; ++col) {
        m_Tree->Column[col]->WidthPix = columns[col].width;
        m_Tree->Column[col]->ToolTip = VARIANT_TRUE;
        m_Tree->Header[col]->Text = columns[col].lpszTitle;
    }
    m_Tree->Column[COL_SIZE]->CellHAlign = halignSftTreeRight;
    m_Tree->Header[COL_SIZE]->TextHAlign = halignSftTreeRight;
    m_Tree->Footer[COL_SIZE]->TextHAlign = halignSftTreeRight;
    m_Tree->ColumnsObj->OpenEnded = VARIANT_TRUE;
    m_Tree->Headers->Resizable = resizeSftTreeOne;
    m_Tree->Headers->Reorderable = VARIANT_TRUE;
    m_Tree->Headers->SortIndicators = headerSortIndicatorsSftTreeAuto;
    m_Tree->Header[COL_NAME]->SortIndicator = sortIndicatorSftTreeAscending;
    m_Tree->Footers->Appearance = m_Tree->Headers->Appearance;
    m_Tree->RowHeaders->Appearance = rowheaderSftTreeNone;
    m_Tree->Scrollbars = scrollSftTreeBoth;

    // the application expands and collapses the items, because it opens files with the same clicks and keys
    m_Tree->AutoRespond = VARIANT_FALSE;
    m_Tree->ButtonStyle = buttonsSftTreeAll;
    m_Tree->ButtonAppearance = buttonsSftTreeAutoThemeVista;
    m_Tree->ShowTruncated = VARIANT_TRUE;
    m_Tree->Items->TreeLineStyle = treeSftTreeAutomatic0;
    m_Tree->Items->MultiSelect = selectSftTreeMulti;
    m_Tree->Items->SelectStyle = selectSftTreeAll;
    m_Tree->Items->SelectionArea = selSftTreeAll;

    // files can be dragged to and from any application, such as File Explorer
    m_Tree->DragMethod = dragSftTreeOLE;
    m_Tree->DragType = dragSftTreeBmpPixImm;
    m_Tree->OLEDropMode = OLEDropSftTreeManual;
    m_Tree->Items->DropHighlightStyle = dropSftTreeOnTop;
    m_Tree->Items->AutoExpandDragDrop = VARIANT_TRUE;
}

/////////////////////////////////////////////////////////////////////////////
// Layout

// How far the edges of the controls move when the dialog grows, in percent of its additional width and height
static const CDialogLayout::ANCHOR g_anchors[] = {
    { IDC_TREE, 0, 0, 100, 100 },
    { IDC_STATUS, 0, 100, 100, 100 },
    { IDC_OPENFILE, 100, 100, 100, 100 },
    { IDC_SHOWFILE, 100, 100, 100, 100 },
    { IDC_COPY, 100, 100, 100, 100 },
    { IDC_PASTE, 100, 100, 100, 100 },
    { IDC_REFRESH, 100, 100, 100, 100 },
    { IDCANCEL, 100, 100, 100, 100 },
    { 0, 0, 0, 0, 0 },                  // all others
};

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

BEGIN_MESSAGE_MAP(CMainDlg, CDialog)
    ON_BN_CLICKED(IDC_OPENFILE, OnOpenFile)
    ON_BN_CLICKED(IDC_SHOWFILE, OnShowFile)
    ON_BN_CLICKED(IDC_COPY, OnCopyFiles)
    ON_BN_CLICKED(IDC_PASTE, OnPasteFiles)
    ON_BN_CLICKED(IDC_REFRESH, OnRefresh)
    ON_WM_DESTROY()
    ON_WM_SIZE()
    ON_WM_GETMINMAXINFO()
    ON_MESSAGE(WM_DPICHANGED, OnDpiChanged)
    ON_MESSAGE(WM_APP_LAYOUT, OnAppLayout)
    ON_MESSAGE(WM_APP_READFOLDER, OnAppReadFolder)
    ON_MESSAGE(WM_APP_COPY, OnAppCopy)
END_MESSAGE_MAP()

BEGIN_EVENTSINK_MAP(CMainDlg, CDialog)
    ON_EVENT(CMainDlg, IDC_TREE, 4 /* ItemClick */, OnTreeItemClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 5 /* ItemDblClick */, OnTreeItemDblClick, VTS_I4 VTS_I2 VTS_I2 VTS_I2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 42 /* ItemExpanded */, OnTreeItemExpanded, VTS_I4)
    ON_EVENT(CMainDlg, IDC_TREE, 34 /* SelectionChange */, OnTreeSelectionChange, VTS_NONE)
    ON_EVENT(CMainDlg, IDC_TREE, 8 /* SortCompare */, OnTreeSortCompare, VTS_BSTR VTS_BSTR VTS_I4 VTS_I4 VTS_PI2)
    ON_EVENT(CMainDlg, IDC_TREE, DISPID_KEYDOWN, OnTreeKeyDown, VTS_PI2 VTS_I2)
    ON_EVENT(CMainDlg, IDC_TREE, 35 /* ContextMenu */, OnTreeContextMenu, VTS_I2 VTS_I2 VTS_XPOS_PIXELS VTS_YPOS_PIXELS)
    ON_EVENT(CMainDlg, IDC_TREE, 24 /* OLEStartDrag */, OnTreeOLEStartDrag, VTS_PDISPATCH VTS_PI4)
    ON_EVENT(CMainDlg, IDC_TREE, 22 /* OLEDragOver */, OnTreeOLEDragOver, VTS_PDISPATCH VTS_PI4 VTS_PI2 VTS_PI2 VTS_PR4 VTS_PR4 VTS_PI2)
    ON_EVENT(CMainDlg, IDC_TREE, 23 /* OLEDragDrop */, OnTreeOLEDragDrop, VTS_PDISPATCH VTS_PI4 VTS_PI2 VTS_PI2 VTS_PR4 VTS_PR4)
    ON_EVENT(CMainDlg, IDC_TREE, 54 /* DPIChanged */, OnTreeDPIChanged, VTS_I4)
END_EVENTSINK_MAP()

CMainDlg::CMainDlg(CWnd* pParent) : CDialog(CMainDlg::IDD, pParent)
{
    m_hIcon = AfxGetApp()->LoadIcon(IDR_MAINFRAME);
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
    LoadRoots();
    SftDarkMode_ApplyToDialog(m_hWnd);
    m_Layout.Init(this, g_anchors, m_Tree->DPI);
    CenterWindow();
    GetDlgItem(IDC_TREE)->SetFocus();
    return FALSE;                       // the focus is set
}

void CMainDlg::OnOK()
{
    // the Enter key doesn't close the dialog
}

void CMainDlg::OnDestroy()
{
    m_Tree = NULL;
    CDialog::OnDestroy();
}

void CMainDlg::OnSize(UINT type, int cx, int cy)
{
    CDialog::OnSize(type, cx, cy);
    if (m_Tree)
        m_Layout.Apply(m_Tree->DPI);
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

// The dialog moved to a monitor with another DPI. The event also occurs while the dialog is created.
void CMainDlg::OnTreeDPIChanged(long DPI)
{
    if (m_Tree && m_Images.GetSafeHandle()) {
        LoadImages();
        m_Tree->Item[m_Tree->Items->Current]->MakeVisible();
    }
}
