// CellEditingDlg.h : header file
//
//{{AFX_INCLUDES()
#include "sfttree.h"
//}}AFX_INCLUDES

#if !defined(AFX_CELLEDITINGDLG_H__AB2A8273_0E37_462C_98B1_999BB939F181__INCLUDED_)
#define AFX_CELLEDITINGDLG_H__AB2A8273_0E37_462C_98B1_999BB939F181__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CCellEditingDlg dialog

class CCellEditingDlg : public CDialog
{
// Construction
public:
    CCellEditingDlg(CWnd* pParent = NULL);  // standard constructor

    ISftTreePtr m_vTree; // tree control

// Dialog Data
    //{{AFX_DATA(CCellEditingDlg)
    enum { IDD = IDD_CELLEDITING_DIALOG };
    CComboBox   m_Combo1;
    CEdit   m_Edit1;
    CSftTree    m_Tree;
    //}}AFX_DATA

    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CCellEditingDlg)
    protected:
    virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    //}}AFX_VIRTUAL
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
    HICON m_hIcon;

    // Generated message map functions
    //{{AFX_MSG(CCellEditingDlg)
    virtual BOOL OnInitDialog();
    afx_msg void OnPaint();
    afx_msg HCURSOR OnQueryDragIcon();
    afx_msg void OnItemClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnItemDblClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnToolTipVScrollSftTree1(BSTR FAR* Text, long ItemIndex, short ColIndex);
    afx_msg void OnEditAllowedSftTree1(long ItemIndex, short ColIndex, BOOL FAR* Allowed);
    afx_msg void OnEditInitializingSftTree1(long FAR* Window, VARIANT FAR* vData, long EditIndex, short EditCol, long FAR* LeftPix, long FAR* TopPix, long FAR* WidthPix, long FAR* HeightPix);
    afx_msg void OnEditInitializedSftTree1(long Window, const VARIANT FAR& vData, long EditIndex, short EditCol, long ParentWindow, long LeftPix, long TopPix, long WidthPix, long HeightPix, BOOL FAR* Positioned);
    afx_msg void OnEditNavigatingSftTree1(long Key, short Shift, long ItemIndex, short ColIndex);
    afx_msg void OnEditValidateSftTree1(long Window, const VARIANT FAR& vData, long EditIndex, short EditCol, BOOL FAR* InputValid);
    afx_msg void OnEditEndingSftTree1(long Window, const VARIANT FAR& vData, long EditIndex, short EditCol, BOOL SaveInput);
    DECLARE_EVENTSINK_MAP()
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CELLEDITINGDLG_H__AB2A8273_0E37_462C_98B1_999BB939F181__INCLUDED_)
