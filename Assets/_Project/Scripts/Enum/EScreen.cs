using System;
using UnityEngine;

public enum EScreen
{
    NullScreen,
    UISplashScreen,
    UIMainMenuScreen,
    UIIngameScreen,


}
public static class EScreenHelper
{
    public static string GetPath(EScreen screen) => screen switch
    {
        EScreen.UISplashScreen => "UI/Screens/UISplashScreen",
        EScreen.UIMainMenuScreen => "UI/Screens/UIMainMenuScreen",
        EScreen.UIIngameScreen => "UI/Screens/UIIngameScreen",
        _ => null,
    };
    public static T ToEnum<T>(this string value) where T : Enum
    {
        return (T)Enum.Parse(typeof(T), value);
    }
}