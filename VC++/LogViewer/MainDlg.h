/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include "resource.h"
#include "DialogLayout.h"

struct RECORD {
    int message;                        // index of the message text, which has its level and source
    int number;                         // the number in the text
    int duration;                       // milliseconds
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
    HICON m_hIcons[4];                  // by level
    ULONGLONG m_startTime;              // local time of the first record in milliseconds
    int m_records;                      // records in the log
    int m_shown;                        // the ones the tree control shows
    int m_levelFilter, m_sourceFilter;  // a bit for every level and source shown
    BOOL m_fFiltered;                   // some levels or sources are hidden
    int m_filtered;                     // records the filter was applied to
    CArray<int> m_Items;                // the records it shows

    void InitTree();
    void LoadIcons();
    CString FormatTime(int record);
    int RecordOfItem(int index);
    int ItemOfRecord(int record);
    void FilterRecords();
    void SetFilter(int levels, int sources);
    void UpdateCount(int record);
    void SelectItem(int index);
    void ShowDetails();
    void ShowStatus();
    void FillWindow();
    BOOL GetSelectedRecord(RECORD& record);

    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnFindNext();
    afx_msg void OnOnlyLevel();
    afx_msg void OnOnlySource();
    afx_msg void OnShowAll();
    afx_msg void OnLevel(UINT id);
    afx_msg void OnSource(UINT id);
    afx_msg void OnTimer(UINT_PTR id);
    afx_msg void OnDestroy();
    afx_msg void OnSize(UINT type, int cx, int cy);
    afx_msg void OnGetMinMaxInfo(MINMAXINFO* lpInfo);
    afx_msg LRESULT OnDpiChanged(WPARAM wParam, LPARAM lParam);
    afx_msg LRESULT OnAppLayout(WPARAM wParam, LPARAM lParam);
    DECLARE_MESSAGE_MAP()

    void OnTreeVirtualItem(long RowIndex, LPDISPATCH ItemObject);
    void OnTreeSelectionChange();
    void OnTreeItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnTreeItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnTreeToolTipVScroll(BSTR* Text, long ItemIndex, short ColIndex);
    void OnTreeKeyDown(short* KeyCode, short Shift);
    void OnTreeContextMenu(short Button, short Shift, OLE_XPOS_PIXELS x, OLE_YPOS_PIXELS y);
    void OnTreeColorsChange(BOOL Active);
    void OnTreeDPIChanged(long DPI);
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
