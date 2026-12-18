// VirtualDlg.h : header file
//
//{{AFX_INCLUDES()
#include "sfttree.h"
//}}AFX_INCLUDES

#if !defined(AFX_VIRTUALDLG_H__21D17331_9D4A_4441_AC91_99CA4AE84CF2__INCLUDED_)
#define AFX_VIRTUALDLG_H__21D17331_9D4A_4441_AC91_99CA4AE84CF2__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CVirtualDlg dialog

#define TIMER_ID   100

class CVirtualDlg : public CDialog
{
// Construction
public:
    CVirtualDlg(CWnd* pParent = NULL);  // standard constructor

    ISftTreePtr m_vTree;

    CImageList m_Bitmaps, m_Worlds;

// Dialog Data
    //{{AFX_DATA(CVirtualDlg)
    enum { IDD = IDD_VIRTUAL_DIALOG };
    CEdit   m_Edit1;
    CSftTree    m_Tree;
    //}}AFX_DATA

    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CVirtualDlg)
    protected:
    virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    //}}AFX_VIRTUAL
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
    HICON m_hIcon;

    int m_PicCount;


    // Generated message map functions
    //{{AFX_MSG(CVirtualDlg)
    virtual BOOL OnInitDialog();
    afx_msg void OnPaint();
    afx_msg HCURSOR OnQueryDragIcon();
    afx_msg void OnItemClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnItemDblClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnVirtualItemSftTree1(long RowIndex, LPDISPATCH ItemObject);
    afx_msg void OnDestroy();
    afx_msg void OnTimer(UINT_PTR nIDEvent);
    afx_msg void OnEditInitializingSftTree1(long FAR* Window, VARIANT FAR* vData, long EditIndex, short EditCol, long FAR* LeftPix, long FAR* TopPix, long FAR* WidthPix, long FAR* HeightPix);
    afx_msg void OnEditNavigatingSftTree1(long Key, short Shift, long ItemIndex, short ColIndex);
    afx_msg void OnEditValidateSftTree1(long Window, const VARIANT FAR& vData, long EditIndex, short EditCol, BOOL FAR* InputValid);
    afx_msg void OnEditEndedSftTree1(BOOL Accepted, long ItemIndex, short ColIndex);
    DECLARE_EVENTSINK_MAP()
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIRTUALDLG_H__21D17331_9D4A_4441_AC91_99CA4AE84CF2__INCLUDED_)
