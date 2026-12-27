/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#include "resource.h"
#include "DialogLayout.h"
#include "EventList.h"

/////////////////////////////////////////////////////////////////////////////
// CMainDlg dialog

class CMainDlg : public CDialog
{
public:
    CMainDlg(CWnd* pParent = NULL);

    enum { IDD = IDD_MAIN };
    ISftTreePtr m_Tree;
    CEventList m_Events;
    CEdit m_Name;                       // edits a name in the tree

protected:
    HICON m_hIcon;
    CDialogLayout m_Layout;
    HICON m_hIcons[3];                  // one for each kind of item

    void InitTree();
    int ForDpi(int pixels);
    void SetPictures();
    void ShowShared(long index);
    int GetKind(long index);
    CString ItemName(long index);
    void EditName(long index);
    void ToggleShared(long index);
    long DropFolder(long index);
    void MoveToFolder(long index, long folder);
    void LogEvent(LPCTSTR lpszEvent, const CString& strData = CString(), const CString& strItem = CString(), LPCTSTR lpszNote = _T(""));

    virtual void DoDataExchange(CDataExchange* pDX);
    virtual BOOL OnInitDialog();
    virtual void OnOK();
    virtual BOOL OnWndMsg(UINT message, WPARAM wParam, LPARAM lParam, LRESULT* pResult);

    afx_msg void OnClear();
    afx_msg void OnDestroy();
    afx_msg void OnSize(UINT type, int cx, int cy);
    afx_msg void OnGetMinMaxInfo(MINMAXINFO* lpInfo);
    afx_msg LRESULT OnDpiChanged(WPARAM wParam, LPARAM lParam);
    afx_msg LRESULT OnAppLayout(WPARAM wParam, LPARAM lParam);
    DECLARE_MESSAGE_MAP()

    void OnFocusIn();
    void OnFocusOut();
    void OnCaretChange(long ItemIndex);
    void OnSelectionChange();
    void OnTopChange(long ItemIndex);
    void OnOffsetChange(float Offset);
    void OnItemClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnItemDblClick(long ItemIndex, short ColIndex, short AreaType, short Button, short Shift);
    void OnItemClickAgain(long ItemIndex, short ColIndex, short Button);
    void OnItemExpanded(long ItemIndex);
    void OnItemCollapsed(long ItemIndex);
    void OnFlybyHighlight(long ItemIndex);
    void OnEditAllowed(long ItemIndex, short ColIndex, VARIANT_BOOL* Allowed);
    void OnEditInitializing(long* Window, VARIANT* vData, long EditIndex, short EditCol, long* LeftPix, long* TopPix, long* WidthPix, long* HeightPix);
    void OnEditInitialized(long Window, const VARIANT& vData, long EditIndex, short EditCol, long ParentWindow, long LeftPix, long TopPix, long WidthPix, long HeightPix, VARIANT_BOOL* Positioned);
    void OnEditNavigating(long Key, short Shift, long ItemIndex, short ColIndex);
    void OnEditValidate(long Window, const VARIANT& vData, long EditIndex, short EditCol, VARIANT_BOOL* InputValid);
    void OnEditEnding(long Window, const VARIANT& vData, long EditIndex, short EditCol, VARIANT_BOOL SaveInput);
    void OnEditEnded(VARIANT_BOOL Accepted, long ItemIndex, short ColIndex);
    void OnAutoDragging(long ItemIndex, short Button, short Shift, VARIANT_BOOL* Allowed);
    void OnAutoEndDragging(long ItemIndex, short Button, short Shift, VARIANT_BOOL Allowed);
    void OnAutoCancelDragging();
    void OnColumnSizeStarted();
    void OnColumnSize();
    void OnColumnSizeEnded();
    void OnColumnsReordered();
    void OnKeyDown(short* KeyCode, short Shift);
    void OnKeyPress(short* KeyAscii);
    void OnKeyUp(short* KeyCode, short Shift);
    void OnMouseDown(short Button, short Shift, long x, long y);
    void OnMouseUp(short Button, short Shift, long x, long y);
    void OnMouseMove(short Button, short Shift, long x, long y);
    void OnMouseEnterControl();
    void OnMouseLeaveControl();
    void OnContextMenu(short Button, short Shift, long x, long y);
    void OnToolTipCell(BSTR* Text, long ItemIndex, short ColIndex);
    void OnToolTipVScroll(BSTR* Text, long ItemIndex, short ColIndex);
    void OnDarkModeChange(VARIANT_BOOL Active);
    void OnHighContrastChange(VARIANT_BOOL Active);
    void OnDPIChanged(long DPI);
    DECLARE_EVENTSINK_MAP()
};

/////////////////////////////////////////////////////////////////////////////
