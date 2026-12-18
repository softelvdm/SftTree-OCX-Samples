// DragDropDlg.h : header file
//

#if !defined(AFX_DRAGDROPDLG_H__F9B26D63_ECFC_48DD_877A_2688A5F65494__INCLUDED_)
#define AFX_DRAGDROPDLG_H__F9B26D63_ECFC_48DD_877A_2688A5F65494__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CDragDropDlg dialog

class CTextDropTarget : public COleDropTarget
{
    virtual DROPEFFECT OnDragEnter( CWnd* pWnd, COleDataObject* pDataObject, DWORD dwKeyState, CPoint point );
    virtual DROPEFFECT OnDragOver( CWnd* pWnd, COleDataObject* pDataObject, DWORD dwKeyState, CPoint point );
    virtual void OnDragLeave( CWnd* pWnd );
    virtual DROPEFFECT OnDropEx( CWnd* pWnd, COleDataObject* pDataObject, DROPEFFECT dropDefault, DROPEFFECT dropList, CPoint point );
};

class CDragDropDlg : public CDialog
{
// Construction
public:
    CDragDropDlg(CWnd* pParent = NULL); // standard constructor

    ISftTreePtr m_vTree;    // The tree control

    CFont m_TitleFont;
    CTextDropTarget m_textDropTarget;

// Dialog Data
    //{{AFX_DATA(CDragDropDlg)
    enum { IDD = IDD_DRAGDROP_DIALOG };
    CEdit   m_DropTarget;
    CStatic m_Title2;
    //}}AFX_DATA

    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CDragDropDlg)
    protected:
    virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    //}}AFX_VIRTUAL
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
    HICON m_hIcon;

    // Generated message map functions
    //{{AFX_MSG(CDragDropDlg)
    virtual BOOL OnInitDialog();
    afx_msg void OnPaint();
    afx_msg HCURSOR OnQueryDragIcon();
    afx_msg void OnOLEStartDragSftTree1(LPDISPATCH FAR* Data, long FAR* AllowedEffects);
    afx_msg void OnOLEDragDropSftTree(LPDISPATCH FAR* Data, long FAR* Effect, short FAR* Button, short FAR* Shift, float FAR* x, float FAR* y);
    DECLARE_EVENTSINK_MAP()
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_DRAGDROPDLG_H__F9B26D63_ECFC_48DD_877A_2688A5F65494__INCLUDED_)
