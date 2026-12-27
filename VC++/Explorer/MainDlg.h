/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include <map>
#include "resource.h"
#include "DialogLayout.h"

struct FILEITEM {
    CString strPath;
    BOOL fFolder;
    ULONGLONG size;
    FILETIME modified;
};

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

class CMainDlg : public CDialog
{
public:
    CMainDlg(CWnd* pParent = NULL);

    enum { IDD = IDD_MAIN };
    ISftTreePtr m_Tree;

protected:
    HICON m_hIcon;
    CDialogLayout m_Layout;
    std::map<long, FILEITEM> m_Files;   // by the ID the control gives each item
    CImageList m_Images;                // the icons in the size for the monitor
    CMap<int, int, int, int> m_ImageOf; // the index in the image list by Windows' number for the icon
    CStringArray m_Dropped;             // files dropped on the tree control
    CString m_strDropFolder;            // the folder they go into

    void InitTree();
    void LoadRoots();
    void LoadImages();
    int GetImage(const CString& strPath, BOOL fFolder, CString& strType);
    FILEITEM& FileOf(long index);
    long FolderOf(long index);
    void AddItem(long index, short level, LPCTSTR lpszName, const FILEITEM& file);
    void ReadFolder(long index);
    void ShowMessage(LPCTSTR lpszText);
    void SelectOnly(long index);
    void ShowSelection();
    void GetSelectedFiles(CStringArray& files);
    void OpenItem(long index);
    void SortFolder(long index);
    void SortAll();
    void CopyTo(const CStringArray& files, const CString& strFolder);
    long GetDropFolder(float x, float y);

    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnOpenFile();
    afx_msg void OnShowFile();
    afx_msg void OnCopyFiles();
    afx_msg void OnPasteFiles();
    afx_msg void OnRefresh();
    afx_msg void OnDestroy();
    afx_msg void OnSize(UINT type, int cx, int cy);
    afx_msg void OnGetMinMaxInfo(MINMAXINFO* lpInfo);
    afx_msg LRESULT OnDpiChanged(WPARAM wParam, LPARAM lParam);
    afx_msg LRESULT OnAppLayout(WPARAM wParam, LPARAM lParam);
    afx_msg LRESULT OnAppReadFolder(WPARAM wParam, LPARAM lParam);
    afx_msg LRESULT OnAppCopy(WPARAM wParam, LPARAM lParam);
    DECLARE_MESSAGE_MAP()

    void OnTreeItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnTreeItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnTreeItemExpanded(long ItemIndex);
    void OnTreeSelectionChange();
    void OnTreeSortCompare(LPCTSTR StringVal1, LPCTSTR StringVal2, long ItemData1, long ItemData2, short* RetVal);
    void OnTreeKeyDown(short* KeyCode, short Shift);
    void OnTreeContextMenu(short Button, short Shift, OLE_XPOS_PIXELS x, OLE_YPOS_PIXELS y);
    void OnTreeOLEStartDrag(LPDISPATCH* Data, long* AllowedEffects);
    void OnTreeOLEDragOver(LPDISPATCH* Data, long* Effect, short* Button, short* Shift, float* x, float* y, short* State);
    void OnTreeOLEDragDrop(LPDISPATCH* Data, long* Effect, short* Button, short* Shift, float* x, float* y);
    void OnTreeDPIChanged(long DPI);
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
