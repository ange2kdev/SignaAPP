using UnityEngine;

[CreateAssetMenu(menuName = "UI/Theme")]
public class Theme : ScriptableObject
{
    public Color background, surface, text;
    public Color primary, secondary, accent1, accent2, divider;
}

public enum ThemeSlot { Background, Surface, Text, Primary, Secondary, Accent1, Accent2, Divider }