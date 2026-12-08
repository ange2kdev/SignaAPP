using System;
using UnityEngine;

public class ThemeManager : MonoBehaviour
{
    public static ThemeManager I;
    public static event Action<Theme> OnThemeChanged;

    [SerializeField] Theme light, dark;
    public Theme Current { get; private set; }
    public bool IsDark => Current == dark;

    void Awake()
    {
        if (I != null && I != this) { Destroy(gameObject); return; }
        I = this;
        DontDestroyOnLoad(gameObject);
        SetDark(PlayerPrefs.GetInt("dark", 1) == 1);
    }

    public void SetDark(bool isDark)
    {
        Current = isDark ? dark : light;
        PlayerPrefs.SetInt("dark", isDark ? 1 : 0);
        OnThemeChanged?.Invoke(Current);
    }
}