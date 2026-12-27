/****************************************************************************/
/* SftTree/OCX 8.0 - ActiveX Tree Control                                   */
/* Copyright (C) 1995, 2026  Softel vdm, Inc. All Rights Reserved.          */
/****************************************************************************/

#pragma once

// A list view that logs events. An event that repeats is listed twice only, the second time without its data.

class CEventList : public CListCtrl
{
public:
    CEventList() : m_fRepeated(FALSE) { }

    void Init()
    {
        SetExtendedStyle(LVS_EX_FULLROWSELECT | LVS_EX_DOUBLEBUFFER);
        InsertColumn(0, _T("Event"));
        InsertColumn(1, _T("Event Data"));
    }

    void AddEvent(const CString& strTitle, const CString& strData)
    {
        CString strText = strData;

        if (m_strLast == strTitle) {
            if (m_fRepeated)
                return;
            m_fRepeated = TRUE;
            strText = _T("Additional ") + strTitle + _T(" events ... now suppressed");
        } else {
            m_strLast = strTitle;
            m_fRepeated = FALSE;
        }

        int index = InsertItem(GetItemCount(), strTitle);
        SetItemText(index, 1, strText);
        SetItemState(-1, 0, LVIS_SELECTED);
        SetItemState(index, LVIS_SELECTED, LVIS_SELECTED);
        EnsureVisible(index, FALSE);
    }

    void Clear()
    {
        DeleteAllItems();
        m_strLast.Empty();
        m_fRepeated = FALSE;
    }

    void SizeColumns()
    {
        CRect rect;
        GetWindowRect(&rect);
        int width = rect.Width() - 3 * GetSystemMetrics(SM_CXVSCROLL) / 2;      // the scroll bar comes with the events
        SetColumnWidth(0, width * 45 / 100);
        SetColumnWidth(1, width - width * 45 / 100);
        if (GetItemCount() > 0)
            EnsureVisible(GetItemCount() - 1, FALSE);
    }

    // SftDarkMode doesn't change the colors of list views.
    void ApplyColors()
    {
        BOOL fDark = SftDarkMode_IsActive();
        COLORREF back = fDark ? SFTDARKMODE_BG_COLOR : GetSysColor(COLOR_WINDOW);
        SetBkColor(back);
        SetTextBkColor(back);
        SetTextColor(fDark ? SFTDARKMODE_TEXT_COLOR : GetSysColor(COLOR_WINDOWTEXT));
        SetWindowTheme(GetHeaderCtrl()->m_hWnd, fDark ? L"DarkMode_ItemsView" : NULL, NULL);
        Invalidate();
    }

protected:
    CString m_strLast;
    BOOL m_fRepeated;

    // The dark header keeps its dark text, so the text color is set when the header is drawn.
    virtual BOOL OnNotify(WPARAM wParam, LPARAM lParam, LRESULT* pResult)
    {
        LPNMCUSTOMDRAW lpDraw = (LPNMCUSTOMDRAW) lParam;
        if (lpDraw->hdr.code == NM_CUSTOMDRAW && SftDarkMode_IsActive()) {
            if (lpDraw->dwDrawStage == CDDS_PREPAINT) {
                *pResult = CDRF_NOTIFYITEMDRAW;
                return TRUE;
            }
            if (lpDraw->dwDrawStage == CDDS_ITEMPREPAINT)
                ::SetTextColor(lpDraw->hdc, SFTDARKMODE_TEXT_COLOR);
        }
        return CListCtrl::OnNotify(wParam, lParam, pResult);
    }
};
