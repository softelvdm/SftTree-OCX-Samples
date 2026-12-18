/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control for Windows                       */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include "stdafx.h"
#include "Speed.h"
#include "SpeedDlg.h"

#ifdef _DEBUG
#define new DEBUG_NEW
#undef THIS_FILE
static char THIS_FILE[] = __FILE__;
#endif

/////////////////////////////////////////////////////////////////////////////
// CSpeedApp

BEGIN_MESSAGE_MAP(CSpeedApp, CWinApp)
    //{{AFX_MSG_MAP(CSpeedApp)
        // NOTE - the ClassWizard will add and remove mapping macros here.
        //    DO NOT EDIT what you see in these blocks of generated code!
    //}}AFX_MSG
END_MESSAGE_MAP()

/////////////////////////////////////////////////////////////////////////////
// CSpeedApp construction

CSpeedApp::CSpeedApp()
{
    // TODO: add construction code here,
    // Place all significant initialization in InitInstance
}

/////////////////////////////////////////////////////////////////////////////
// The one and only CSpeedApp object

CSpeedApp theApp;

/////////////////////////////////////////////////////////////////////////////
// CSpeedApp initialization

BOOL CSpeedApp::InitInstance()
{
    CWinApp::InitInstance();

    AfxEnableControlContainer();

    SftDarkMode_Init();             // Dark mode support

    // Standard initialization
    // If you are not using these features and wish to reduce the size
    //  of your final executable, you should remove from the following
    //  the specific initialization routines you do not need.

    CSpeedDlg dlg;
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

int CSpeedApp::ExitInstance()
{
    return CWinApp::ExitInstance();
}

