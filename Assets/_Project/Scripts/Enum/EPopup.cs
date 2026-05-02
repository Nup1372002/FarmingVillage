using System;
using UnityEngine;

public enum EPopup
{
    NullPopup,
    UISettingPopup,
    UIPausePopup,
    UIShopPopup,
    UIInventoryPopup,
}
public static class EPopupHelper
{
    public static string GetPath(EPopup popup) => popup switch
    {
        EPopup.UISettingPopup => "UI/Popups/UISettingPopup",
        EPopup.UIPausePopup => "UI/Popups/UIPausePopup",
        EPopup.UIShopPopup => "UI/Popups/UIShopPopup",
        EPopup.UIInventoryPopup => "UI/Popups/UIInventoryPopup",
        _ => null,
    };
    public static T ToEnum<T>(this string value) where T : Enum
    {
        return (T)Enum.Parse(typeof(T), value);
    }
}