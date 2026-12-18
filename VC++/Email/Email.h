// Email.h : main header file for the EMAIL application
//

#if !defined(AFX_EMAIL_H__1F0EBC95_CF1F_4323_B9AC_151A8A4379A0__INCLUDED_)
#define AFX_EMAIL_H__1F0EBC95_CF1F_4323_B9AC_151A8A4379A0__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
    #error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols

/////////////////////////////////////////////////////////////////////////////
// CEmailApp:
// See Email.cpp for the implementation of this class
//

class CEmailApp : public CWinApp
{
public:
    CEmailApp();

// Overrides
    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CEmailApp)
    public:
    virtual BOOL InitInstance();
    //}}AFX_VIRTUAL

// Implementation

    //{{AFX_MSG(CEmailApp)
        // NOTE - the ClassWizard will add and remove member functions here.
        //    DO NOT EDIT what you see in these blocks of generated code !
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_EMAIL_H__1F0EBC95_CF1F_4323_B9AC_151A8A4379A0__INCLUDED_)
