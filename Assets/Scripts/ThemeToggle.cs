using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Toggle))]
public class ThemeToggle : MonoBehaviour
{
    Toggle toggle;

    void Awake() => toggle = GetComponent<Toggle>();

    void OnEnable()
    {
        if (ThemeManager.I != null)
            toggle.SetIsOnWithoutNotify(ThemeManager.I.IsDark);
        toggle.onValueChanged.AddListener(OnChanged);
    }

    void OnDisable() => toggle.onValueChanged.RemoveListener(OnChanged);

    void OnChanged(bool isOn)
    {
        if (ThemeManager.I != null) ThemeManager.I.SetDark(isOn);
    }
}