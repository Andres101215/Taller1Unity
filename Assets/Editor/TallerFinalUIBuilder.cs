using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builds the whole UI of the workshop as a prefab: the start screen, the HUD
/// with live values and the end screen.
///
/// The three behaviours (StartScreen, HUDController, EndScreen) live on the
/// canvas root, never on the panels they toggle: a behaviour on a disabled
/// panel stops receiving Update and the game would never start.
///
/// Menu: "Taller Final" in the Unity toolbar.
/// </summary>
public static class TallerFinalUIBuilder
{
    const string UIPrefabPath = "Assets/Prefabs/UI/GameHUD.prefab";

    static readonly Color PanelColor = new Color(0.04f, 0.05f, 0.07f, 0.88f);
    static readonly Color TitleColor = new Color(0.92f, 0.85f, 0.62f);
    static readonly Color TextColor = new Color(0.9f, 0.92f, 0.95f);
    static readonly Color AccentColor = new Color(0.45f, 0.85f, 0.95f);

    // ------------------------------------------------------------------ menu

    [MenuItem("Taller Final/8. Reconstruir el prefab de UI")]
    public static void RebuildUIPrefab()
    {
        GameObject ui = Build(UIPrefabPath);
        if (ui != null)
        {
            Debug.Log("[Taller Final] Prefab de UI reconstruido en " + UIPrefabPath);
        }
    }

    // ------------------------------------------------------------------ build

    /// <summary>Builds the prefab and puts an instance of it in the scene.</summary>
    public static GameObject BuildAndInstantiate(string prefabPath)
    {
        GameObject prefab = Build(prefabPath);
        if (prefab == null)
        {
            return null;
        }

        GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        instance.name = "GameHUD";

        // No duplicate HUDs. Collected first: destroying one takes its
        // children with it and the snapshot would hold dead references.
        List<GameObject> duplicates = new List<GameObject>();

        foreach (GameObject go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include))
        {
            if (go == null || go == instance || go.name != "GameHUD")
            {
                continue;
            }

            duplicates.Add(go);
        }

        foreach (GameObject go in duplicates)
        {
            if (go != null)
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        return instance;
    }

    /// <summary>Builds the UI hierarchy and saves it as a prefab.</summary>
    public static GameObject Build(string prefabPath)
    {
        TMP_FontAsset font = ResolveFont();
        if (font == null)
        {
            Debug.LogError("[Taller Final] No hay fuente TMP. Importa las TMP Essential Resources " +
                           "(Window > TextMeshPro > Import TMP Essential Resources) y vuelve a correr este menu.");
            return null;
        }

        Directory.CreateDirectory(Path.GetDirectoryName(prefabPath));

        GameObject root = new GameObject("GameHUD", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));

        Canvas canvas = root.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;

        CanvasScaler scaler = root.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        // ---------------------------------------------------------- start screen
        GameObject startPanel = CreatePanel(root.transform, "StartScreenPanel", PanelColor);

        CreateText(startPanel.transform, "Title", "EL LABERINTO DE LA GARGOLA", 68f, font, TitleColor,
            TextAlignmentOptions.Center, new Vector2(0f, 0.62f), new Vector2(1f, 0.92f),
            new Vector2(0f, 0f), new Vector2(0f, 0f));

        CreateText(startPanel.transform, "Objective", "Objetivo: encuentra los 5 cristales y llega al portal", 34f, font, TextColor,
            TextAlignmentOptions.Center, new Vector2(0f, 0.48f), new Vector2(1f, 0.62f),
            new Vector2(0f, 0f), new Vector2(0f, 0f));

        CreateText(startPanel.transform, "Controls",
            "WASD o flechas: moverte\nRaton: camara\nEspacio: saltar", 30f, font, AccentColor,
            TextAlignmentOptions.Center, new Vector2(0f, 0.26f), new Vector2(1f, 0.48f),
            new Vector2(0f, 0f), new Vector2(0f, 0f));

        CreateText(startPanel.transform, "Prompt", "Presione una tecla para comenzar", 40f, font, TitleColor,
            TextAlignmentOptions.Center, new Vector2(0f, 0.1f), new Vector2(1f, 0.24f),
            new Vector2(0f, 0f), new Vector2(0f, 0f));

        // ---------------------------------------------------------- hud
        GameObject hudPanel = CreatePanel(root.transform, "HUDPanel", new Color(0f, 0f, 0f, 0f));

        TMP_Text scoreText = CreateText(hudPanel.transform, "ScoreText", "Puntaje: 0", 34f, font, TextColor,
            TextAlignmentOptions.TopLeft, new Vector2(0f, 0.86f), new Vector2(0.3f, 1f),
            new Vector2(40f, 0f), new Vector2(0f, -30f));

        TMP_Text crystalsText = CreateText(hudPanel.transform, "CrystalsText", "Cristales: 0 / 5", 34f, font, AccentColor,
            TextAlignmentOptions.TopLeft, new Vector2(0f, 0.78f), new Vector2(0.3f, 0.87f),
            new Vector2(40f, 0f), new Vector2(0f, 0f));

        TMP_Text timeText = CreateText(hudPanel.transform, "TimeText", "Tiempo: 00:00", 30f, font, TextColor,
            TextAlignmentOptions.TopLeft, new Vector2(0f, 0.7f), new Vector2(0.3f, 0.79f),
            new Vector2(40f, 0f), new Vector2(0f, 0f));

        TMP_Text impactsText = CreateText(hudPanel.transform, "ImpactsText", "Impactos: 0", 26f, font, new Color(0.7f, 0.7f, 0.72f),
            TextAlignmentOptions.TopRight, new Vector2(0.7f, 0.9f), new Vector2(1f, 1f),
            new Vector2(0f, -30f), new Vector2(-40f, 0f));

        // ---------------------------------------------------------- end screen
        GameObject endPanel = CreatePanel(root.transform, "EndScreenPanel", PanelColor);

        TMP_Text endTitle = CreateText(endPanel.transform, "Title", "MISION COMPLETADA", 62f, font, TitleColor,
            TextAlignmentOptions.Center, new Vector2(0f, 0.58f), new Vector2(1f, 0.78f),
            new Vector2(0f, 0f), new Vector2(0f, 0f));

        TMP_Text endCrystals = CreateText(endPanel.transform, "CrystalsText", "Cristales encontrados: 0 / 5", 36f, font, AccentColor,
            TextAlignmentOptions.Center, new Vector2(0f, 0.44f), new Vector2(1f, 0.56f),
            new Vector2(0f, 0f), new Vector2(0f, 0f));

        TMP_Text endScore = CreateText(endPanel.transform, "ScoreText", "Puntaje final: 0", 36f, font, TextColor,
            TextAlignmentOptions.Center, new Vector2(0f, 0.34f), new Vector2(1f, 0.44f),
            new Vector2(0f, 0f), new Vector2(0f, 0f));

        TMP_Text endTime = CreateText(endPanel.transform, "TimeText", "Tiempo: 00:00", 36f, font, TextColor,
            TextAlignmentOptions.Center, new Vector2(0f, 0.24f), new Vector2(1f, 0.34f),
            new Vector2(0f, 0f), new Vector2(0f, 0f));

        endPanel.SetActive(false);

        // ---------------------------------------------------------- behaviours
        StartScreen startScreen = root.AddComponent<StartScreen>();
        startScreen.panel = startPanel;

        HUDController hud = root.AddComponent<HUDController>();
        hud.scoreText = scoreText;
        hud.crystalsText = crystalsText;
        hud.timeText = timeText;
        hud.impactsText = impactsText;

        EndScreen endScreen = root.AddComponent<EndScreen>();
        endScreen.panel = endPanel;
        endScreen.titleText = endTitle;
        endScreen.crystalsText = endCrystals;
        endScreen.scoreText = endScore;
        endScreen.timeText = endTime;

        // ---------------------------------------------------------- save
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        UnityEngine.Object.DestroyImmediate(root);
        AssetDatabase.Refresh();

        if (prefab == null)
        {
            Debug.LogError("[Taller Final] No se pudo guardar el prefab de UI en " + prefabPath);
            return null;
        }

        return AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
    }

    // ------------------------------------------------------------------ helpers

    static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        GameObject panel = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        panel.transform.SetParent(parent, false);

        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        Image image = panel.GetComponent<Image>();
        image.color = color;
        image.raycastTarget = color.a > 0.01f;

        return panel;
    }

    static TMP_Text CreateText(Transform parent, string name, string content, float fontSize,
        TMP_FontAsset font, Color color, TextAlignmentOptions alignment,
        Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
    {
        // TMP_Text is abstract: AddComponent would fail silently and leave the
        // object without a text component. TextMeshProUGUI is the concrete one.
        GameObject go = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        go.transform.SetParent(parent, false);

        RectTransform rect = go.GetComponent<RectTransform>();
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.offsetMin = offsetMin;
        rect.offsetMax = offsetMax;

        TextMeshProUGUI text = go.GetComponent<TextMeshProUGUI>();
        if (text == null)
        {
            Debug.LogError("[Taller Final] No se pudo crear el texto '" + name + "'.");
            return null;
        }

        text.text = content;
        text.font = font;
        text.fontSize = fontSize;
        text.color = color;
        text.alignment = alignment;
        text.raycastTarget = false;
        text.textWrappingMode = TextWrappingModes.Normal;

        return text;
    }

    /// <summary>
    /// The font comes from the TMP Essential Resources. If they are not
    /// imported yet, any TMP font in the project is used as a fallback.
    /// </summary>
    static TMP_FontAsset ResolveFont()
    {
        try
        {
            TMP_FontAsset font = TMP_Settings.defaultFontAsset;
            if (font != null)
            {
                Debug.Log("[Taller Final] Fuente TMP: " + font.name + " (TMP Settings).");
                return font;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("[Taller Final] TMP Settings no disponible: " + e.Message);
        }

        string[] guids = AssetDatabase.FindAssets("t:TMP_FontAsset");
        foreach (string guid in guids)
        {
            TMP_FontAsset font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
            if (font != null)
            {
                Debug.Log("[Taller Final] Fuente TMP: " + font.name + " (buscada en el proyecto).");
                return font;
            }
        }

        return null;
    }
}
