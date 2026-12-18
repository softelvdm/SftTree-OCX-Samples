/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control for Windows                       */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#if !defined(AFX_SPEEDDLG_H__99287006_983B_11D3_8C0B_0040332EC366__INCLUDED_)
#define AFX_SPEEDDLG_H__99287006_983B_11D3_8C0B_0040332EC366__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CSpeedDlg dialog

class CSpeedDlg : public CDialog
{
// Construction
public:
    CSpeedDlg(CWnd* pParent = NULL);    // standard constructor

    CBitmap m_BitmapExpanded, m_BitmapExpandable, m_BitmapLeaf;

// Dialog Data
    //{{AFX_DATA(CSpeedDlg)
    enum { IDD = IDD_SPEED_DIALOG };
    CSftTree    m_Tree1;
    //}}AFX_DATA

    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CSpeedDlg)
    protected:
    virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    //}}AFX_VIRTUAL
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
    HICON m_hIcon;

    long m_ItemTotal;
    void AddItems(long count);

    // Generated message map functions
    //{{AFX_MSG(CSpeedDlg)
    virtual BOOL OnInitDialog();
    afx_msg void OnPaint();
    afx_msg HCURSOR OnQueryDragIcon();
    afx_msg void OnAdd100();
    afx_msg void OnAdd1000();
    afx_msg void OnAdd10000();
    afx_msg void OnAdd20000();
    afx_msg void OnAdd5000();
    afx_msg void OnClear();
    afx_msg void OnItemClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    DECLARE_EVENTSINK_MAP()
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_SPEEDDLG_H__99287006_983B_11D3_8C0B_0040332EC366__INCLUDED_)
