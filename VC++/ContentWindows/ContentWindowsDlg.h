// ContentWindowsDlg.h : header file
//
//{{AFX_INCLUDES()
#include "sfttree.h"
//}}AFX_INCLUDES

#if !defined(AFX_CONTENTWINDOWSDLG_H__88C83DC1_6B79_4861_8544_6891A999B372__INCLUDED_)
#define AFX_CONTENTWINDOWSDLG_H__88C83DC1_6B79_4861_8544_6891A999B372__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CContentWindowsDlg dialog

class CContentWindowsDlg : public CDialog
{
// Construction
public:
    CContentWindowsDlg(CWnd* pParent = NULL);   // standard constructor
    ~CContentWindowsDlg();

    ISftTreePtr m_vTree; // The tree control

    CWMPDialog m_WMPDialog;              // Dialog with Windows Media Player
    CIEDialog m_IEDialog;                // Dialog with Internet Explorer
    CSimpleDialog m_SimpleDialog;        // Simple dialog

// Dialog Data
    //{{AFX_DATA(CContentWindowsDlg)
    enum { IDD = IDD_CONTENTWINDOWS_DIALOG };
    CSftTree    m_Tree;
    //}}AFX_DATA

    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CContentWindowsDlg)
    protected:
    virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    //}}AFX_VIRTUAL
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
    HICON m_hIcon, m_hIconSmall;

    // Generated message map functions
    //{{AFX_MSG(CContentWindowsDlg)
    virtual BOOL OnInitDialog();
    afx_msg void OnPaint();
    afx_msg HCURSOR OnQueryDragIcon();
    afx_msg void OnSize(UINT nType, int cx, int cy);
    afx_msg void OnItemExpandedSfttree1(long ItemIndex);
    afx_msg void OnItemCollapsedSfttree1(long ItemIndex);
    afx_msg void OnItemDblClickSfttree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    DECLARE_EVENTSINK_MAP()
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CONTENTWINDOWSDLG_H__88C83DC1_6B79_4861_8544_6891A999B372__INCLUDED_)
