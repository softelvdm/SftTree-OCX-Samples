// PicturesDlg.h : header file
//
//{{AFX_INCLUDES()
#include "sfttree.h"
//}}AFX_INCLUDES

#if !defined(AFX_PICTURESDLG_H__88C83DC1_6B79_4861_8544_6891A999B372__INCLUDED_)
#define AFX_PICTURESDLG_H__88C83DC1_6B79_4861_8544_6891A999B372__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

/////////////////////////////////////////////////////////////////////////////
// CPicturesDlg dialog

#define TIMERID                 10      /* Timer ID */

class CPicturesDlg : public CDialog
{
// Construction
public:
    CPicturesDlg(CWnd* pParent = NULL); // standard constructor
    ~CPicturesDlg();

    ISftTreePtr m_vTree; // The tree control
    BOOL m_fSortDirection; // True=Ascending

// Dialog Data
    //{{AFX_DATA(CPicturesDlg)
    enum { IDD = IDD_PICTURES_DIALOG };
    CSftTree    m_Tree;
    //}}AFX_DATA

    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CPicturesDlg)
    protected:
    virtual void DoDataExchange(CDataExchange* pDX);    // DDX/DDV support
    //}}AFX_VIRTUAL
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);   // Dark mode message routing

// Implementation
protected:
    void UpdateBitmap(long ItemIndex, const CBitmap& bmp, SftTreeHAlignConstants Align);
    void UpdateImage(long ItemIndex, int id, SftTreeHAlignConstants Align);
    void UpdateIcon(long ItemIndex, HICON hIcon, SftTreeHAlignConstants Align);
    void UpdateImageList(long ItemIndex, HIMAGELIST hImgList, short iImage, SftTreeHAlignConstants Align);
    void UpdateColorSample(long ItemIndex, COLORREF Clr, SftTreeHAlignConstants Align);
    void AddBuiltinImage(LPCTSTR lpszName, SftPictureImageConstants Appearance, long Width, long Height);
    void PropagateImage(long ItemIndex, ISftPictureObjectPtr Img);
    void ShowSortDirection(BOOL fAscending);
    void SetSortDirection(BOOL fNewDirection);
    void ToggleImage(ISftPictureObjectPtr pImg);
    void CopyImageFromCurrentItem();

    CBitmap m_Logo, m_SmallBitmap;
    HICON m_hIcon, m_hIconSmall;
    CImageList m_ImgList;                /* Imagelist control */

    // Generated message map functions
    //{{AFX_MSG(CPicturesDlg)
    virtual BOOL OnInitDialog();
    afx_msg void OnPaint();
    afx_msg HCURSOR OnQueryDragIcon();
    afx_msg void OnSize(UINT nType, int cx, int cy);
    afx_msg void OnItemClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnItemDblClickSftTree1(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    afx_msg void OnSelectionChangeSftTree1();
    afx_msg void OnTimer( UINT_PTR );
    DECLARE_EVENTSINK_MAP()
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_PICTURESDLG_H__88C83DC1_6B79_4861_8544_6891A999B372__INCLUDED_)
