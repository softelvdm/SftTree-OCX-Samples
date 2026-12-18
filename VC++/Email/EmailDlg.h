// EmailDlg.h : header file
//
//{{AFX_INCLUDES()
#include "sfttree.h"
//}}AFX_INCLUDES

#if !defined(AFX_EMAILDLG_H__612CDB72_0893_4479_8D8B_FE8A7BF05586__INCLUDED_)
#define AFX_EMAILDLG_H__612CDB72_0893_4479_8D8B_FE8A7BF05586__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CEmailDlg dialog

class CEmailDlg : public CDialog
{
// Construction
public:
    CEmailDlg(CWnd* pParent = NULL);    // standard constructor

    ISftTreePtr m_vTree;    // The tree control

    long m_InboxFolder;       // Item IDs of main folders
    long m_OutboxFolder;
    long m_SavedFolder;
    long m_DeletedFolder;

    CBitmap m_Attach;
    IFontPtr m_pBoldCellFont;

    long AddFolder(LPCTSTR lpszFolder, LPCTSTR lpszDescription, int Count);
    long AddMessage(int Level, LPCTSTR lpszEmail, LPCTSTR lpszDesc, LPCTSTR lpszDt, int Size, BOOL Attachment);


// Dialog Data
    //{{AFX_DATA(CEmailDlg)
    enum { IDD = IDD_EMAIL_DIALOG };
    CEdit   m_Edit1;
    CSftTree    m_Tree;
    //}}AFX_DATA

    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CEmailDlg)
    protected:
    virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    //}}AFX_VIRTUAL
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
    HICON m_hIcon;

    // Generated message map functions
    //{{AFX_MSG(CEmailDlg)
    virtual BOOL OnInitDialog();
    afx_msg void OnPaint();
    afx_msg HCURSOR OnQueryDragIcon();
    afx_msg void OnCaretChangeSftTree1(long ItemIndex);
    afx_msg void OnItemClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnItemDblClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnEditAllowedSftTree1(long ItemIndex, short ColIndex, BOOL FAR* Allowed);
    afx_msg void OnEditInitializingSftTree1(long FAR* Window, VARIANT FAR* vData, long EditIndex, short EditCol, long FAR* LeftPix, long FAR* TopPix, long FAR* WidthPix, long FAR* HeightPix);
    afx_msg void OnEditNavigatingSftTree1(long Key, short Shift, long ItemIndex, short ColIndex);
    afx_msg void OnEditValidateSftTree1(long Window, const VARIANT FAR& vData, long EditIndex, short EditCol, BOOL FAR* InputValid);
    afx_msg void OnEditEndingSftTree1(long Window, const VARIANT FAR& vData, long EditIndex, short EditCol, BOOL SaveInput);
    DECLARE_EVENTSINK_MAP()
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_EMAILDLG_H__612CDB72_0893_4479_8D8B_FE8A7BF05586__INCLUDED_)
