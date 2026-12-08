using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Graphic))]
public class ThemedGraphic : MonoBehaviour
{
    public ThemeSlot slot;
    Graphic g;

    void Awake() => g = GetComponent<Graphic>();

    void OnEnable()
    {
        ThemeManager.OnThemeChanged += Apply;
        if (ThemeManager.I != null && ThemeManager.I.Current != null)
            Apply(ThemeManager.I.Current);
    }

    void OnDisable() => ThemeManager.OnThemeChanged -= Apply;

    void Apply(Theme t)
    {
        g.color = slot switch
        {
            ThemeSlot.Background => t.background,
            ThemeSlot.Surface    => t.surface,
            ThemeSlot.Text       => t.text,
            ThemeSlot.Primary    => t.primary,
            ThemeSlot.Secondary  => t.secondary,
            ThemeSlot.Accent1    => t.accent1,
            ThemeSlot.Accent2    => t.accent2,
            _                    => t.divider
        };
    }
}