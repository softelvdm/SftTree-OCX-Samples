// SimpleDialog.cpp : implementation file
//

#include "stdafx.h"
#include "contentwindows.h"
#include "SimpleDialog.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSimpleDialog dialog


CSimpleDialog::CSimpleDialog(CWnd* pParent /*=NULL*/)
    : CDialog(CSimpleDialog::IDD, pParent)
{
    //{{AFX_DATA_INIT(CSimpleDialog)
        // NOTE: the ClassWizard will add member initialization here
    //}}AFX_DATA_INIT
}


void CSimpleDialog::DoDataExchange(CDataExchange* pDX)
{
    CDialog::DoDataExchange(pDX);
    //{{AFX_DATA_MAP(CSimpleDialog)
    DDX_Control(pDX, IDC_EDIT1, m_CtlEdit);
    //}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CSimpleDialog, CDialog)
    //{{AFX_MSG_MAP(CSimpleDialog)
    ON_BN_CLICKED(IDC_CLOSEBUTTON, OnCloseButtonClicked)
    //}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSimpleDialog message handlers

void CSimpleDialog::OnCloseButtonClicked() 
{
    CDialog* pMainWindow = STATIC_DOWNCAST(CDialog, AfxGetMainWnd());
    ASSERT_VALID(pMainWindow);

    pMainWindow->SendMessage(WM_CLOSE, NULL, NULL);
}

BOOL CSimpleDialog::OnInitDialog() 
{
    CDialog::OnInitDialog();

    SftDarkMode_ApplyToDialog(m_hWnd);
    
    m_CtlEdit.SetWindowText(_T("A Sample Edit Control"));
    
    return TRUE;
}

BOOL CSimpleDialog::OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
    INT_PTR dmResult;
    if (SftDarkMode_HandleDialogMessage(m_hWnd, message, wParam, lParam, &dmResult)) {
        if (pResult) *pResult = dmResult;
        return TRUE;
    }
    return CDialog::OnWndMsg(message, wParam, lParam, pResult);
}
