// Virtual.h : main header file for the VIRTUAL application
//

#if !defined(AFX_VIRTUAL_H__A7D0C9B2_A3F5_4F6E_A0D5_1F881C265216__INCLUDED_)
#define AFX_VIRTUAL_H__A7D0C9B2_A3F5_4F6E_A0D5_1F881C265216__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
    #error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols

/////////////////////////////////////////////////////////////////////////////
// CVirtualApp:
// See Virtual.cpp for the implementation of this class
//

class CVirtualApp : public CWinApp
{
public:
    CVirtualApp();

// Overrides
    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CVirtualApp)
    public:
    virtual BOOL InitInstance();
    //}}AFX_VIRTUAL

// Implementation

    //{{AFX_MSG(CVirtualApp)
        // NOTE - the ClassWizard will add and remove member functions here.
        //    DO NOT EDIT what you see in these blocks of generated code !
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_VIRTUAL_H__A7D0C9B2_A3F5_4F6E_A0D5_1F881C265216__INCLUDED_)
