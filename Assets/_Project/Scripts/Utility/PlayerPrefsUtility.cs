using System;
using System.Linq;
using UnityEngine;

public enum EPlayerPrefType
{
    Int,
    Float,
    String,
    Bool,
    Long
}

public static class PlayerPrefsUtility
{
    public static void SetValue<T>(string key, T value, EPlayerPrefType type)
    {
        switch (type)
        {
            case EPlayerPrefType.Int:
                PlayerPrefs.SetInt(key, Convert.ToInt32(value));
                break;
            case EPlayerPrefType.Float:
                PlayerPrefs.SetFloat(key, Convert.ToSingle(value));
                break;
            case EPlayerPrefType.String:
                PlayerPrefs.SetString(key, Convert.ToString(value));
                break;
            case EPlayerPrefType.Bool:
                PlayerPrefs.SetInt(key, Convert.ToBoolean(value) ? 1 : 0);
                break;
            case EPlayerPrefType.Long:
                PlayerPrefs.SetString(key, value.ToString());
                break;
        }
        PlayerPrefs.Save();
    }

    public static T GetValue<T>(string key, EPlayerPrefType type, T defaultValue = default)
    {
        if (!PlayerPrefs.HasKey(key)) return defaultValue;

        object val = defaultValue;
        switch (type)
        {
            case EPlayerPrefType.Int:
                val = PlayerPrefs.GetInt(key);
                break;
            case EPlayerPrefType.Float:
                val = PlayerPrefs.GetFloat(key);
                break;
            case EPlayerPrefType.String:
                val = PlayerPrefs.GetString(key);
                break;
            case EPlayerPrefType.Bool:
                val = PlayerPrefs.GetInt(key) == 1;
                break;
            case EPlayerPrefType.Long:
                if (long.TryParse(PlayerPrefs.GetString(key), out long result))
                    val = result;
                break;
        }
        return (T)val;
    }

    public static void SetArray<T>(string key, T[] array, EPlayerPrefType type)
    {
        char separator = type == EPlayerPrefType.Int ? ',' : '|';
        PlayerPrefs.SetString(key, string.Join(separator.ToString(), array));
        PlayerPrefs.Save();
    }

    public static void AddInArray<T>(string key, T value, EPlayerPrefType type)
    {
        T[] array = GetArray<T>(key, type);
        array = array.Append(value).ToArray();
        SetArray(key, array, type);
    }

    public static void RemoveInArray<T>(string key, T value, EPlayerPrefType type)
    {
        T[] array = GetArray<T>(key, type);
        array = array.Where(x => !x.Equals(value)).ToArray();
        SetArray(key, array, type);
    }

    public static T[] GetArray<T>(string key, EPlayerPrefType type, int defaultLength = 0)
    {
        T[] defaultArray = new T[defaultLength];
        string data = PlayerPrefs.GetString(key, "");
        if (string.IsNullOrEmpty(data)) return defaultArray;

        char separator = type == EPlayerPrefType.Int ? ',' : '|';
        string[] parts = data.Split(separator);
        T[] result = new T[parts.Length];

        for (int i = 0; i < parts.Length; i++)
        {
            object val = default(T);
            switch (type)
            {
                case EPlayerPrefType.Int:
                    if (int.TryParse(parts[i], out int iVal)) val = iVal;
                    break;
                case EPlayerPrefType.Float:
                    if (float.TryParse(parts[i], out float fVal)) val = fVal;
                    break;
                case EPlayerPrefType.Bool:
                    if (bool.TryParse(parts[i], out bool bVal)) val = bVal;
                    break;
                case EPlayerPrefType.String:
                    val = parts[i];
                    break;
                case EPlayerPrefType.Long:
                    if (long.TryParse(parts[i], out long lVal)) val = lVal;
                    break;
            }
            if (val != null) result[i] = (T)val;
        }
        return result;
    }

    public static bool HasValueInKey<T>(string key, T value, EPlayerPrefType type)
    {
        return GetArray<T>(key, type).Contains(value);
    }

    public static void Remove(string key)
    {
        PlayerPrefs.DeleteKey(key);
        PlayerPrefs.Save();
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
    }

    public static bool HasKey(string key)
    {
        return PlayerPrefs.HasKey(key);
    }
}