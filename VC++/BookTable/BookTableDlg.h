// BookTableDlg.h : header file
//

#if !defined(AFX_BOOKTABLEDLG_H__7BADB96E_014A_420C_89D4_1E24243570B5__INCLUDED_)
#define AFX_BOOKTABLEDLG_H__7BADB96E_014A_420C_89D4_1E24243570B5__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CBookTableDlg dialog

#define ITEMMENU_ENTRY      1998
#define HEADERMENU_SHOWALL  1999
#define HEADERMENU_IDS      2000 // command ids for header menu entries


class CBookTableDlg : public CDialog
{
// Construction
public:
    CBookTableDlg(CWnd* pParent = NULL);    // standard constructor

    ISftTreePtr m_vTree;                    // The tree control

    CBitmap m_BookClosed;
    CBitmap m_BookOpen;
    CBitmap m_Topic;
    CBitmap m_Plus;
    CBitmap m_Minus;
    CBitmap m_Plain;

    CMenu m_HeaderMenu;
    CMenu m_ItemMenu;

    void SortHeader(short colIndex);
    void HeaderMenu(CPoint pt);
    void ItemMenu(CPoint pt);

// Dialog Data
    //{{AFX_DATA(CBookTableDlg)
    enum { IDD = IDD_BOOKTABLE_DIALOG };
    CButton m_CheckUsePlain;
    CButton m_CheckPlusMin;
    //}}AFX_DATA

    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CBookTableDlg)
    protected:
    virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    //}}AFX_VIRTUAL
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
    HICON m_hIcon;

    afx_msg void OnMenu_ItemMenu_Entry();
    afx_msg void OnMenu_HeaderMenu_ShowAll();
    afx_msg void OnMenu_HeaderMenu_Entry(UINT nID);

    // Generated message map functions
    //{{AFX_MSG(CBookTableDlg)
    virtual BOOL OnInitDialog();
    afx_msg void OnPaint();
    afx_msg HCURSOR OnQueryDragIcon();
    virtual void OnCancel();
    afx_msg void OnCheckShowPlusMinClicked();
    afx_msg void OnContextMenuSftTree1(short Button, short Shift, long x, long y);
    afx_msg void OnItemClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnItemDblClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnCheckUsePlainClicked();
    afx_msg void OnSortCompareSfttree1(LPCTSTR StringVal1, LPCTSTR StringVal2, long ItemData1, long ItemData2, short FAR* RetVal);
    DECLARE_EVENTSINK_MAP()
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_BOOKTABLEDLG_H__7BADB96E_014A_420C_89D4_1E24243570B5__INCLUDED_)
