using System;
using UnityEngine;
public enum EGameState
{
    Loading,
    MainMenu,
    InGame,
    Pause,
    EndGame,
    Exit
}
public static class EGameStateHelper
{
    public static string GetName(EGameState gameState) => gameState switch
    {
        EGameState.Loading => "Loading",
        EGameState.MainMenu => "Main Menu",
        EGameState.InGame => "In Game",
        EGameState.Pause => "Pause",
        EGameState.EndGame => "End Game",
        EGameState.Exit => "Exit",
        _ => "Unknown",
    };
    public static EGameState ToEnum(string value) => value switch
    {
        "Loading" => EGameState.Loading,
        "Main Menu" => EGameState.MainMenu,
        "In Game" => EGameState.InGame,
        "Pause" => EGameState.Pause,
        "End Game" => EGameState.EndGame,
        "Exit" => EGameState.Exit,
        _ => EGameState.Loading,
    };
    public static T ToEnum<T>(this string value) where T : Enum
    {
        return (T)Enum.Parse(typeof(T), value);
    }
}