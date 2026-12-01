using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Adds the temporary "portal locked" message to the GameHUD prefab and wires
/// it to HUDController. The message is only shown after the player reaches the
/// portal without all the crystals.
/// </summary>
public static class TallerFinalHUDMessageFix
{
    private const string PrefabPath = "Assets/Prefabs/UI/GameHUD.prefab";
    private const string MessageName = "PortalMessage";

    [MenuItem("Taller Final/11. Agregar mensaje de portal al HUD")]
    public static void Run()
    {
        if (Apply())
        {
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }

    public static void Batch()
    {
        int exitCode;
        try
        {
            exitCode = Apply() ? 0 : 1;
        }
        catch (System.Exception exception)
        {
            Debug.LogError("[HUDMessageFix] EXCEPTION: " + exception);
            exitCode = 1;
        }

        EditorApplication.Exit(exitCode);
    }

    private static bool Apply()
    {
        GameObject root = PrefabUtility.LoadPrefabContents(PrefabPath);
        if (root == null)
        {
            Debug.LogError("[HUDMessageFix] no se pudo abrir " + PrefabPath);
            return false;
        }

        try
        {
            HUDController hud = root.GetComponent<HUDController>();
            if (hud == null)
            {
                hud = root.GetComponentInChildren<HUDController>(true);
            }

            if (hud == null)
            {
                Debug.LogError("[HUDMessageFix] el prefab no tiene HUDController");
                return false;
            }

            Transform hudPanel = FindChild(root.transform, "HUDPanel");
            if (hudPanel == null)
            {
                hudPanel = root.transform;
            }

            TMP_Text reference = hud.scoreText != null ? hud.scoreText : root.GetComponentInChildren<TMP_Text>(true);
            if (reference == null)
            {
                Debug.LogError("[HUDMessageFix] no hay ningun TMP_Text para copiar la fuente");
                return false;
            }

            Transform existing = FindChild(hudPanel, MessageName);
            GameObject messageObject;

            if (existing != null)
            {
                messageObject = existing.gameObject;
            }
            else
            {
                messageObject = new GameObject(MessageName, typeof(RectTransform), typeof(TextMeshProUGUI));
                messageObject.transform.SetParent(hudPanel, false);
            }

            RectTransform rect = messageObject.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 150f);
            rect.sizeDelta = new Vector2(900f, 64f);

            TextMeshProUGUI message = messageObject.GetComponent<TextMeshProUGUI>();
            if (message == null)
            {
                message = messageObject.AddComponent<TextMeshProUGUI>();
            }

            message.font = reference.font;
            message.fontSize = 28f;
            message.alignment = TextAlignmentOptions.Center;
            message.color = Color.white;
            message.text = string.Empty;
            message.raycastTarget = false;

            hud.messageText = message;
            hud.messageDuration = 2.5f;

            EditorUtility.SetDirty(hud);
            EditorUtility.SetDirty(message);

            PrefabUtility.SaveAsPrefabAsset(root, PrefabPath);
            Debug.Log("[HUDMessageFix] mensaje '" + MessageName + "' agregado y asignado.");
            return true;
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(root);
        }
    }

    private static Transform FindChild(Transform parent, string name)
    {
        foreach (Transform child in parent)
        {
            if (child.name == name)
            {
                return child;
            }

            Transform nested = FindChild(child, name);
            if (nested != null)
            {
                return nested;
            }
        }

        return null;
    }
}
