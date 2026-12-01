using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Read-only post-fix verification. Open MainScene and log the key values.</summary>
public static class TallerFinalVerify
{
    private const string ScenePath = "Assets/Scenes/MainScene.unity";

    [MenuItem("Taller Final/16. Verificar correcciones")]
    public static void Run()
    {
        Verify();
    }

    public static void Batch()
    {
        try
        {
            Verify();
        }
        catch (System.Exception exception)
        {
            Debug.LogError("[Verify] EXCEPTION: " + exception);
        }

        EditorApplication.Exit(0);
    }

    private static void Verify()
    {
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("[Verify] ===== VERIFICACION =====");

        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        GoalZone portal = Object.FindFirstObjectByType<GoalZone>();
        AudioDirector audio = Object.FindFirstObjectByType<AudioDirector>();
        HUDController hud = Object.FindFirstObjectByType<HUDController>();

        sb.AppendLine("[Verify] Terrain: " + (terrain != null) + " | Player: " + (player != null) +
                      " | Portal: " + (portal != null) + " | Audio: " + (audio != null) +
                      " | HUD: " + (hud != null));

        if (player != null)
        {
            Vector3 p = player.transform.position;
            sb.AppendLine("[Verify] Player pos=" + p.ToString("F3") +
                          " | layer=" + player.gameObject.layer +
                          " | controllerBottom=" + player.GetComponent<CharacterController>().bounds.min.y.ToString("F3"));
            sb.AppendLine("[Verify] Terrain ray at player: " + RayY(p.x, p.z).ToString("F3"));

            Collider[] overlaps = Physics.OverlapCapsule(
                p + Vector3.up * 0.1f,
                p + Vector3.up * 1.7f,
                0.3f,
                ~0,
                QueryTriggerInteraction.Ignore);
            foreach (Collider overlap in overlaps)
            {
                sb.AppendLine("[Verify] Overlap player: " + PathOf(overlap.transform) +
                              " | layer=" + overlap.gameObject.layer);
            }

            Physics.SyncTransforms();
            RaycastHit[] hits = Physics.RaycastAll(new Vector3(p.x, 100f, p.z), Vector3.down, 300f, ~0, QueryTriggerInteraction.Ignore);
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (RaycastHit hit in hits)
            {
                sb.AppendLine("[Verify] Ray player: " + PathOf(hit.collider.transform) +
                              " | y=" + hit.point.y.ToString("F3") +
                              " | layer=" + hit.collider.gameObject.layer);
            }
        }

        if (terrain != null)
        {
            sb.AppendLine("[Verify] Terrain y=" + terrain.transform.position.y.ToString("F3") +
                          " | size=" + terrain.terrainData.size.ToString("F3"));
            if (player != null)
            {
                float raw = terrain.SampleHeight(player.transform.position);
                sb.AppendLine("[Verify] Terrain sample raw=" + raw.ToString("F3") +
                              " | raw+terrainY=" + (raw + terrain.transform.position.y).ToString("F3"));
            }
        }

        if (portal != null)
        {
            Renderer portalRenderer = portal.GetComponentInChildren<Renderer>();
            string bottom = portalRenderer != null ? portalRenderer.bounds.min.y.ToString("F3") : "sin renderer";
            sb.AppendLine("[Verify] Portal pos=" + portal.transform.position.ToString("F3") +
                          " | rendererBottom=" + bottom);
        }

        int crystals = 0;
        foreach (Collectible crystal in Object.FindObjectsByType<Collectible>(FindObjectsSortMode.None))
        {
            crystals++;
            Renderer renderer = crystal.GetComponentInChildren<Renderer>();
            string bottom = renderer != null ? renderer.bounds.min.y.ToString("F3") : "sin renderer";
            sb.AppendLine("[Verify] Cristal " + crystal.name + " pos=" + crystal.transform.position.ToString("F3") +
                          " | rendererBottom=" + bottom);
        }

        sb.AppendLine("[Verify] Cristales: " + crystals);

        sb.AppendLine("[Verify] Audio clips: ambiente=" + (audio != null && audio.ambientClip != null) +
                      " pickup=" + (audio != null && audio.pickupClip != null) +
                      " goal=" + (audio != null && audio.goalClip != null) +
                      " jump=" + (audio != null && audio.jumpClip != null) +
                      " impact=" + (audio != null && audio.impactClip != null) +
                      " locked=" + (audio != null && audio.lockedClip != null));

        sb.AppendLine("[Verify] HUD messageText=" + (hud != null && hud.messageText != null));

        GameObject piso = FindInScene(scene, "Piso General");
        GameObject meta = FindInScene(scene, "Meta");
        sb.AppendLine("[Verify] Piso General activo=" + (piso != null && piso.activeSelf) +
                      " | Meta viejo activo=" + (meta != null && meta.activeSelf));

        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>("Assets/Animations/Player.controller");
        if (controller != null)
        {
            AnimatorStateMachine machine = controller.layers[0].stateMachine;
            int anyJump = 0;
            foreach (AnimatorStateTransition transition in machine.anyStateTransitions)
            {
                if (transition.destinationState != null && transition.destinationState.name == "Jump")
                {
                    anyJump++;
                }
            }

            sb.AppendLine("[Verify] Animator AnyState->Jump: " + anyJump);
        }

        sb.AppendLine("[Verify] Build scenes: " + EditorBuildSettings.scenes.Length +
                      " | first=" + (EditorBuildSettings.scenes.Length > 0 ? EditorBuildSettings.scenes[0].path : "-"));

        Debug.Log(sb.ToString());
    }

    private static GameObject FindInScene(Scene scene, string name)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Transform transform in root.GetComponentsInChildren<Transform>(true))
            {
                if (transform.name == name)
                {
                    return transform.gameObject;
                }
            }
        }

        return null;
    }

    private static string PathOf(Transform transform)
    {
        string path = transform.name;
        while (transform.parent != null)
        {
            transform = transform.parent;
            path = transform.name + "/" + path;
        }

        return path;
    }

    private static float RayY(float x, float z)
    {
        Physics.SyncTransforms();
        if (Physics.Raycast(new Vector3(x, 100f, z), Vector3.down, out RaycastHit hit, 300f, ~0, QueryTriggerInteraction.Ignore))
        {
            return hit.point.y;
        }

        return float.NaN;
    }
}
