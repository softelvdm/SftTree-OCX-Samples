/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include <afxwin.h>         // MFC core and standard components
#include <afxext.h>         // MFC extensions
#include <afxdisp.h>        // MFC Automation classes
#include <afxcmn.h>         // MFC common controls

#include <afxdtctl.h>

#include "SftDarkMode.h"    // Dark mode support (declarations)

#pragma warning(disable : 4192)   // automatically excluding 'Ixxx' while importing type library 'stdole2.tlb'
#ifdef _WIN64
#import <SftTree_x64_U_80.ocx> rename_namespace("SftTreeNameSpace") rename("LoadImage", "LoadImageSftTree")
#else
#import <SftTree_IX86_U_80.ocx> rename_namespace("SftTreeNameSpace") rename("LoadImage", "LoadImageSftTree")
#endif
#pragma comment(lib, "comsuppw.lib")
#pragma warning(default : 4192)

using namespace SftTreeNameSpace;
