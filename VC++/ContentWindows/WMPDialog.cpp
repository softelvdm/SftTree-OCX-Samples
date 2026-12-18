// WMPDialog.cpp : implementation file
//

#include "stdafx.h"
#include "contentwindows.h"
#include "WMPDialog.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CWMPDialog dialog


CWMPDialog::CWMPDialog(CWnd* pParent /*=NULL*/)
    : CDialog(CWMPDialog::IDD, pParent)
{
    //{{AFX_DATA_INIT(CWMPDialog)
        // NOTE: the ClassWizard will add member initialization here
    //}}AFX_DATA_INIT
    m_pCtlWMP1 = NULL;
}


void CWMPDialog::DoDataExchange(CDataExchange* pDX)
{
    CDialog::DoDataExchange(pDX);
    //{{AFX_DATA_MAP(CWMPDialog)
    DDX_Control(pDX, IDC_WMP1, m_CtlWMP1);
    //}}AFX_DATA_MAP
}


BEGIN_MESSAGE_MAP(CWMPDialog, CDialog)
    //{{AFX_MSG_MAP(CWMPDialog)
    //}}AFX_MSG_MAP
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CWMPDialog message handlers

BOOL CWMPDialog::OnInitDialog() 
{
    CDialog::OnInitDialog();

    SftDarkMode_ApplyToDialog(m_hWnd);

    m_pCtlWMP1 = m_CtlWMP1.GetControlUnknown();
    _ASSERT(m_pCtlWMP1 != NULL);
    if (m_pCtlWMP1 == NULL)
        return TRUE;

    CString strFilename;

    GetModuleFileName(NULL, strFilename.GetBuffer(_MAX_PATH+1), _MAX_PATH);
    strFilename.ReleaseBuffer();

    // the video is in the sample's folder, two levels above the executable (x64\Release)
    for (int i = 0; i < 3; ++i)
        strFilename = strFilename.Left(strFilename.ReverseFind(_T('\\')));
    strFilename += _T("\\intermission.wmv");

    m_pCtlWMP1->URL = _bstr_t(strFilename);

    return TRUE;
}

BOOL CWMPDialog::OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult)
{
    INT_PTR dmResult;
    if (SftDarkMode_HandleDialogMessage(m_hWnd, message, wParam, lParam, &dmResult)) {
        if (pResult) *pResult = dmResult;
        return TRUE;
    }
    return CDialog::OnWndMsg(message, wParam, lParam, pResult);
}
