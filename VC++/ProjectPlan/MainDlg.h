/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include "resource.h"
#include "DialogLayout.h"

struct PLANITEM {
    short level;
    CString strName;
    int owner;
    long start, days;                   // the date as a day number and the days from the start to the finish
    long work;                          // days of work, the sum of the tasks for a phase or project
    int done;                           // percent
    long GetFinish() const { return start + days - 1; }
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
    CArray<PLANITEM> m_Plan;            // an item's Data property is the index of its entry
    CEdit m_Value;                      // these controls edit the cells
    CComboBox m_Owner;
    CDateTimeCtrl m_Start;
    CWnd* m_pEditor;                    // the one in use
    short m_EditColumn;                 // the column clicked last, F2 edits it
    BOOL m_fChanged;                    // the phases and projects need new values
    OLE_COLOR m_DefaultColor;           // the control's own text color
    HICON m_hIcons[3];                  // expandable, expanded and leaf items
    IFontDispPtr m_BoldFont;            // projects and phases

    void InitTree();
    int ForDpi(int pixels);
    void LoadPlan();
    void LoadResources();
    PLANITEM& GetData(long index);
    void ShowItem(long index);
    void UpdatePlan();
    void SelectItem(long index);
    void EditCell(long index, short col);
    void ShowMessage(LPCTSTR lpszText);
    BOOL CanDrop(long index);

    virtual void DoDataExchange(CDataExchange* pDX);
    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnNewTask();
    afx_msg void OnDeleteTask();
    afx_msg void OnExpandAll();
    afx_msg void OnCollapseAll();
    afx_msg void OnDestroy();
    afx_msg void OnSize(UINT type, int cx, int cy);
    afx_msg void OnGetMinMaxInfo(MINMAXINFO* lpInfo);
    afx_msg LRESULT OnDpiChanged(WPARAM wParam, LPARAM lParam);
    afx_msg LRESULT OnAppLayout(WPARAM wParam, LPARAM lParam);
    DECLARE_MESSAGE_MAP()

    void OnTreeItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnTreeItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnTreeItemClickAgain(long ItemIndex, short ColIndex, short Button);
    void OnTreeKeyDown(short* KeyCode, short Shift);
    void OnTreeAutoDragging(long ItemIndex, short Button, short Shift, VARIANT_BOOL* Allowed);
    void OnTreeAutoEndDragging(long ItemIndex, short Button, short Shift, VARIANT_BOOL Allowed);
    void OnTreeEditAllowed(long ItemIndex, short ColIndex, VARIANT_BOOL* Allowed);
    void OnTreeEditInitializing(long* Window, VARIANT* vData, long EditIndex, short EditCol, long* LeftPix, long* TopPix, long* WidthPix, long* HeightPix);
    void OnTreeEditNavigating(long Key, short Shift, long ItemIndex, short ColIndex);
    void OnTreeEditValidate(long Window, const VARIANT& vData, long EditIndex, short EditCol, VARIANT_BOOL* InputValid);
    void OnTreeEditEnding(long Window, const VARIANT& vData, long EditIndex, short EditCol, VARIANT_BOOL SaveInput);
    void OnTreeEditEnded(VARIANT_BOOL Accepted, long ItemIndex, short ColIndex);
    void OnTreeColorsChange(BOOL Active);
    void OnTreeDPIChanged(long DPI);
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
