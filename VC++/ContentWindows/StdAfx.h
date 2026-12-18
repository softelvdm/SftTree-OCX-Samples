// stdafx.h : include file for standard system include files,
//  or project specific include files that are used frequently, but
//      are changed infrequently
//

#if !defined(AFX_STDAFX_H__F0EAA88D_4D59_40CE_8970_9FBAADC29C53__INCLUDED_)
#define AFX_STDAFX_H__F0EAA88D_4D59_40CE_8970_9FBAADC29C53__INCLUDED_

#if _MSC_VER > 1000
#pragma once
#endif // _MSC_VER > 1000

#define VC_EXTRALEAN        // Exclude rarely-used stuff from Windows headers

#include <afxwin.h>         // MFC core and standard components
#include <afxext.h>         // MFC extensions
#include <afxdisp.h>        // MFC Automation classes
#include <afxdtctl.h>       // MFC support for Internet Explorer 4 Common Controls
#ifndef _AFX_NO_AFXCMN_SUPPORT
#include <afxcmn.h>         // MFC support for Windows Common Controls
#endif // _AFX_NO_AFXCMN_SUPPORT

#include "SftDarkMode.h"    // Dark mode support (declarations)

#include <gdiplus.h>

#pragma warning(disable : 4192)   // automatically excluding 'Ixxx' while importing type library 'stdole2.tlb'
// For information about the following construct, please see Microsoft's
// KnowledgeBase entry Q224610
#import <stdole2.tlb> rename_namespace("SftTreeNameSpace") exclude("OLE_HANDLE", "OLE_COLOR", "IFontDisp", "IPictureDisp", "FONTSIZE")
#ifdef _WIN64
#import <SftTree_x64_U_80.ocx> rename_namespace("SftTreeNameSpace") rename("LoadImage", "LoadImageSftTree")
#else
#import <SftTree_IX86_U_80.ocx> rename_namespace("SftTreeNameSpace") rename("LoadImage", "LoadImageSftTree")
#endif
#if _MSC_VER >= 1400 // need at least Visual Studio 2005
# pragma comment(lib, "comsuppw.lib") // avoid link error in VS2005
#endif
#pragma warning(default : 4192)

#pragma warning(disable : 4192)

#import <wmp.dll> rename_namespace("WMPNameSpace") exclude("ULONG_PTR", "IUPnPService_IWMPUPnPBinaryControlDual")
#import <shdocvw.dll> rename_namespace("WebBrowserNameSpace") rename("FindText","shdocvwFindText") \
                                exclude("ULONG_PTR", "IUPnPService_IWMPUPnPBinaryControlDual")

#pragma warning(disable : 4192)

using namespace WMPNameSpace;
using namespace WebBrowserNameSpace;

using namespace SftTreeNameSpace;

#include "resource.h"

#include "IEDialog.h"
#include "WMPDialog.h"
#include "SimpleDialog.h"

//{{AFX_INSERT_LOCATION}}
// Microsoft Visual C++ will insert additional declarations immediately before the previous line.

#endif // !defined(AFX_STDAFX_H__F0EAA88D_4D59_40CE_8970_9FBAADC29C53__INCLUDED_)
