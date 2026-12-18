// ListFont.cpp : Defines the class behaviors for the application.
//

#include "stdafx.h"
#include "ListFont.h"
#include "ListFontDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CListFontApp

BEGIN_MESSAGE_MAP(CListFontApp, CWinApp)
    //{{AFX_MSG_MAP(CListFontApp)
        // NOTE - the ClassWizard will add and remove mapping macros here.
        //    DO NOT EDIT what you see in these blocks of generated code!
    //}}AFX_MSG
    ON_COMMAND(ID_HELP, CWinApp::OnHelp)
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CListFontApp construction

CListFontApp::CListFontApp()
{
    // TODO: add construction code here,
    // Place all significant initialization in InitInstance
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CListFontApp object

CListFontApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CListFontApp initialization

BOOL CListFontApp::InitInstance()
{
    AfxEnableControlContainer();

    SftDarkMode_Init();             // Dark mode support

    // Standard initialization
    // If you are not using these features and wish to reduce the size
    //  of your final executable, you should remove from the following
    //  the specific initialization routines you do not need.

    CListFontDlg dlg;
    m_pMainWnd = &dlg;
    int nResponse = (int) dlg.DoModal();
    if (nResponse == IDOK)
    {
        // TODO: Place code here to handle when the dialog is
        //  dismissed with OK
    }
    else if (nResponse == IDCANCEL)
    {
        // TODO: Place code here to handle when the dialog is
        //  dismissed with Cancel
    }

    // Since the dialog has been closed, return FALSE so that we exit the
    //  application, rather than start the application's message pump.
    return FALSE;
}
