// CellEditing.h : main header file for the CELLEDITING application
//

#if !defined(AFX_CELLEDITING_H__F4567E63_70CA_46EB_B52D_295F3CCA492D__INCLUDED_)
#define AFX_CELLEDITING_H__F4567E63_70CA_46EB_B52D_295F3CCA492D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
    #error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"        // main symbols

/////////////////////////////////////////////////////////////////////////////
// CCellEditingApp:
// See CellEditing.cpp for the implementation of this class
//

class CCellEditingApp : public CWinApp
{
public:
    CCellEditingApp();

// Overrides
    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CCellEditingApp)
    public:
    virtual BOOL InitInstance();
    //}}AFX_VIRTUAL

// Implementation

    //{{AFX_MSG(CCellEditingApp)
        // NOTE - the ClassWizard will add and remove member functions here.
        //    DO NOT EDIT what you see in these blocks of generated code !
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_CELLEDITING_H__F4567E63_70CA_46EB_B52D_295F3CCA492D__INCLUDED_)
