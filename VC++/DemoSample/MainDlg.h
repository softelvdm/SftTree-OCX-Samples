/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include "resource.h"
#include "DialogLayout.h"

struct TASK {
    short level;
    LPCTSTR lpszTask;
    LPCTSTR lpszOwner;
    int due;                            // days from today; parent items show the latest date of their tasks
    int progress;                       // percent; parent items show the average of their tasks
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
    HICON m_hIcons[3];                  // expandable, expanded and leaf items
    IFontDispPtr m_BoldFont;            // parent items
    OLE_COLOR m_DefaultOddColor;        // the control's own color for odd rows

    TASK& GetTask(long index);
    void LoadResources();
    void ShowPictures(BOOL fShow);
    void ShowTask(long index);
    void UpdateItems();
    void UpdateColors();
    void ToggleDone(long index);
    void ShowSelection();
    void SortTasks(long parent, short col, SftTreeSortTypeConstants order);
    void SortByColumn();
    void InitTree();
    int ForDpi(int pixels);
    void InitOptions();
    void FillCombo(int id, LPCTSTR* lpszItems, int count, int sel);

    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnOption(UINT id);
    afx_msg void OnExpandAll();
    afx_msg void OnCollapseAll();
    afx_msg void OnFitColumns();
    afx_msg void OnDestroy();
    afx_msg void OnSize(UINT type, int cx, int cy);
    afx_msg void OnGetMinMaxInfo(MINMAXINFO* lpInfo);
    afx_msg LRESULT OnDpiChanged(WPARAM wParam, LPARAM lParam);
    afx_msg LRESULT OnAppLayout(WPARAM wParam, LPARAM lParam);
    DECLARE_MESSAGE_MAP()

    void OnTreeSelectionChange();
    void OnTreeItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnTreeItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnTreeKeyPress(short* KeyAscii);
    void OnTreeColorsChange(BOOL Active);
    void OnTreeDPIChanged(long DPI);
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
