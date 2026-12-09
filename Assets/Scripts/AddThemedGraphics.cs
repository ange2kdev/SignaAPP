using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public static class AddThemedGraphics
{
    [MenuItem("Tools/Theme/Tag ALL in open scene")]
static void TagScene()
{
    var scene = EditorSceneManager.GetActiveScene();
    var list = new System.Collections.Generic.List<Graphic>();

    foreach (var root in scene.GetRootGameObjects())
        list.AddRange(root.GetComponentsInChildren<Graphic>(true));

    int n = Process(list.ToArray());
    EditorSceneManager.MarkSceneDirty(scene);
    Debug.Log($"ThemedGraphic: {n} elementos etiquetados en la escena.");
}

    [MenuItem("Tools/Theme/Tag selection")]
    static void TagSelection()
    {
        var list = new System.Collections.Generic.List<Graphic>();
        foreach (var go in Selection.gameObjects)
            list.AddRange(go.GetComponentsInChildren<Graphic>(true));
        int n = Process(list.ToArray());
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log($"ThemedGraphic: {n} elementos etiquetados en la selección.");
    }

    static int Process(Graphic[] graphics)
    {
        int count = 0;
        foreach (var g in graphics)
        {
            if (g.GetComponent<ThemedGraphic>() != null) continue;

            // Texto dentro de un botón: se deja como está (ver nota)
            bool isText = g is TMP_Text || g is Text;
            if (isText && g.GetComponentInParent<Button>() != null) continue;

            var t = Undo.AddComponent<ThemedGraphic>(g.gameObject);
            t.slot = Guess(g, isText);
            count++;
        }
        return count;
    }

    static ThemeSlot Guess(Graphic g, bool isText)
    {
        if (isText) return ThemeSlot.Text;

        string n = g.name.ToLower();

        if (g.GetComponent<Button>() != null) return ThemeSlot.Primary;
        if (g.GetComponent<TMP_InputField>() != null || g.GetComponent<InputField>() != null)
            return ThemeSlot.Surface;
        if (n.Contains("icon")) return ThemeSlot.Text;
        if (n.Contains("divider") || n.Contains("line")) return ThemeSlot.Divider;
        if (n.Contains("bg") || n.Contains("background") || n.Contains("fondo"))
            return ThemeSlot.Background;

        return ThemeSlot.Surface;
    }
}