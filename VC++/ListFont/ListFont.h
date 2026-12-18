// ListFont.h : main header file for the LISTFONT application
//

#if !defined(AFX_LISTFONT_H__20E8F85F_C851_4BCB_9C47_65B08BF1FC1D__INCLUDED_)
#define AFX_LISTFONT_H__20E8F85F_C851_4BCB_9C47_65B08BF1FC1D__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#ifndef __AFXWIN_H__
    #error include 'stdafx.h' before including this file for PCH
#endif

#include "resource.h"       // main symbols

/////////////////////////////////////////////////////////////////////////////
// CListFontApp:
// See ListFont.cpp for the implementation of this class
//

class CListFontApp : public CWinApp
{
public:
    CListFontApp();

// Overrides
    // ClassWizard generated virtual function overrides
    //{{AFX_VIRTUAL(CListFontApp)
    public:
    virtual BOOL InitInstance();
    //}}AFX_VIRTUAL

// Implementation

    //{{AFX_MSG(CListFontApp)
        // NOTE - the ClassWizard will add and remove member functions here.
        //    DO NOT EDIT what you see in these blocks of generated code !
    //}}AFX_MSG
    DECLARE_MESSAGE_MAP()
};


/////////////////////////////////////////////////////////////////////////////

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_LISTFONT_H__20E8F85F_C851_4BCB_9C47_65B08BF1FC1D__INCLUDED_)
