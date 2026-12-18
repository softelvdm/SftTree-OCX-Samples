// ListFontDlg.h : header file
//
//{{AFX_INCLUDES()
#include "sfttree.h"
//}}AFX_INCLUDES

#if !defined(AFX_LISTFONTDLG_H__D297325E_1406_4385_96DD_80B6597DA15E__INCLUDED_)
#define AFX_LISTFONTDLG_H__D297325E_1406_4385_96DD_80B6597DA15E__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CListFontDlg dialog

#define MAXFONTS 40

class CListFontDlg : public CDialog
{
// Construction
public:
    CListFontDlg(CWnd* pParent = NULL); // standard constructor

    ISftTreePtr m_vTree;  // The tree control

// Dialog Data
    //{{AFX_DATA(CListFontDlg)
    enum { IDD = IDD_LISTFONT_DIALOG };
    CSftTree    m_Tree;
    //}}AFX_DATA

    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CListFontDlg)
    protected:
    virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    //}}AFX_VIRTUAL
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
    HICON m_hIcon;

    static int CALLBACK FontEnumeratorProc(ENUMLOGFONTEX *lpelfe, NEWTEXTMETRICEX *lpntme, DWORD FontType, LPARAM lParam);
    void AddFont(LPCTSTR lpszFontName, LPLOGFONT lplf);
    int m_FontCounter;

    // Generated message map functions
    //{{AFX_MSG(CListFontDlg)
    virtual BOOL OnInitDialog();
    afx_msg void OnPaint();
    afx_msg HCURSOR OnQueryDragIcon();
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LISTFONTDLG_H__D297325E_1406_4385_96DD_80B6597DA15E__INCLUDED_)
