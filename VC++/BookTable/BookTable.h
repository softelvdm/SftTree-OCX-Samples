// BookTable.h : main header file for the BOOKTABLE application
//

#if !defined(AFX_BOOKTABLE_H__07D10FAD_8A4B_4D1F_B1A2_35B15A2F34B1__INCLUDED_)
#define AFX_BOOKTABLE_H__07D10FAD_8A4B_4D1F_B1A2_35B15A2F34B1__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
    #error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols

/////////////////////////////////////////////////////////////////////////////
// CBookTableApp:
// See BookTable.cpp for the implementation of this class
//

class CBookTableApp : public CWinApp
{
public:
    CBookTableApp();

// Overrides
    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CBookTableApp)
    public:
    virtual BOOL InitInstance();
    //}}AFX_VIRTUAL

// Implementation

    //{{AFX_MSG(CBookTableApp)
        // NOTE - the ClassWizard will add and remove member functions here.
        //    DO NOT EDIT what you see in these blocks of generated code !
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_BOOKTABLE_H__07D10FAD_8A4B_4D1F_B1A2_35B15A2F34B1__INCLUDED_)
