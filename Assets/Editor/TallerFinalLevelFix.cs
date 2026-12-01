using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Flattens the terrain under the maze to the base of the wall cubes, disables
/// the old oversized "Piso General" plane and aligns the player, crystals and
/// portal to that floor.
///
/// The terrain was about 16 cm above the wall bases, so the player floated and
/// the entrance had a step. Flattening only the maze footprint (plus a small
/// spawn apron) keeps the rest of the 1000x1000 terrain intact.
///
/// Headless:
///   Unity.exe -batchmode -nographics -quit -projectPath &lt;repo&gt; \
///             -executeMethod TallerFinalLevelFix.Batch
/// </summary>
public static class TallerFinalLevelFix
{
    private const string ScenePath = "Assets/Scenes/MainScene.unity";
    private const float SpawnApron = 10f;
    private const float BlendWidth = 3f;

    [MenuItem("Taller Final/13. Aplanar y alinear nivel")]
    public static void Run()
    {
        if (Apply())
        {
            EditorSceneManager.SaveOpenScenes();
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
            Debug.LogError("[LevelFix] EXCEPTION: " + exception);
            exitCode = 1;
        }

        EditorApplication.Exit(exitCode);
    }

    private static bool Apply()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            Debug.LogWarning("[LevelFix] el usuario cancelo el guardado de la escena.");
            return false;
        }

        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null || terrain.terrainData == null)
        {
            Debug.LogError("[LevelFix] no se encontro Terrain en MainScene.");
            return false;
        }

        List<float> bottoms = new List<float>();
        List<Collider> walls = new List<Collider>();
        Dictionary<int, int> baseCounts = new Dictionary<int, int>();
        Bounds footprint = new Bounds();
        bool hasFootprint = false;

        Collider[] colliders = Object.FindObjectsByType<Collider>(FindObjectsSortMode.None);
        foreach (Collider collider in colliders)
        {
            if (collider == null || !collider.CompareTag("Muro"))
            {
                continue;
            }

            // Entrada/Salida are markers with empty colliders; including them
            // skewed the old median. Only the actual maze cubes define the floor.
            if (!collider.gameObject.name.StartsWith("Cube"))
            {
                continue;
            }

            Bounds bounds = collider.bounds;
            float bottom = bounds.min.y;
            bottoms.Add(bottom);
            walls.Add(collider);

            int key = Mathf.RoundToInt(bottom * 100f);
            baseCounts[key] = baseCounts.TryGetValue(key, out int count) ? count + 1 : 1;

            if (!hasFootprint)
            {
                footprint = bounds;
                hasFootprint = true;
            }
            else
            {
                footprint.Encapsulate(bounds);
            }
        }

        if (!hasFootprint || bottoms.Count == 0)
        {
            Debug.LogError("[LevelFix] no se encontraron muros Cube con tag Muro.");
            return false;
        }

        int bestKey = 0;
        int bestCount = -1;
        foreach (KeyValuePair<int, int> pair in baseCounts)
        {
            if (pair.Value > bestCount || (pair.Value == bestCount && pair.Key < bestKey))
            {
                bestKey = pair.Key;
                bestCount = pair.Value;
            }
        }

        float floorY = bestKey / 100f;
        bottoms.Sort();
        Debug.Log("[LevelFix] muros: " + bottoms.Count +
                  " | base min/modo/max: " + bottoms[0].ToString("F3") +
                  " / " + floorY.ToString("F3") +
                  " / " + bottoms[bottoms.Count - 1].ToString("F3") +
                  " | cubos en el modo: " + bestCount);

        // Terrain heights are normalized and cannot be negative. The terrain
        // origin was at -0.900, so trying to flatten to -1.060 clamped to 0 and
        // the surface stayed at -0.900. Move the terrain origin to the floor
        // first; the flat samples are then height 0.
        Vector3 terrainPosition = terrain.transform.position;
        terrainPosition.y = floorY;
        terrain.transform.position = terrainPosition;
        Debug.Log("[LevelFix] Terrain y ajustado a " + floorY.ToString("F3"));

        Bounds flatArea = footprint;
        flatArea.Expand(new Vector3(SpawnApron * 2f, 0f, SpawnApron * 2f));

        FlattenTerrain(terrain, flatArea, floorY);

        // The maze cubes were placed at slightly different heights. Align the
        // bottom of each wall to the same floor instead of leaving some floating
        // and others buried. Only Y changes; the maze layout is untouched.
        int movedWalls = 0;
        foreach (Collider wall in walls)
        {
            if (wall == null)
            {
                continue;
            }

            float delta = floorY - wall.bounds.min.y;
            if (Mathf.Abs(delta) <= 0.001f)
            {
                continue;
            }

            Vector3 position = wall.transform.position;
            position.y += delta;
            wall.transform.position = position;
            movedWalls++;
        }

        Debug.Log("[LevelFix] muros alineados en Y: " + movedWalls + " / " + walls.Count);

        GameObject pisoGeneral = GameObject.Find("Piso General");
        if (pisoGeneral != null)
        {
            pisoGeneral.SetActive(false);
            Debug.Log("[LevelFix] 'Piso General' desactivado; el Terrain es el piso.");
        }

        GameObject oldMeta = GameObject.Find("Meta");
        if (oldMeta != null && oldMeta.GetComponentInChildren<GoalZone>(true) == null)
        {
            oldMeta.SetActive(false);
            Debug.Log("[LevelFix] grupo viejo 'Meta' desactivado.");
        }

        PlayerController player = Object.FindFirstObjectByType<PlayerController>();
        if (player != null)
        {
            Vector3 position = player.transform.position;
            position.y = floorY + 0.02f;
            player.transform.position = position;
            Debug.Log("[LevelFix] Player en y=" + position.y.ToString("F3"));
        }
        else
        {
            Debug.LogWarning("[LevelFix] no se encontro PlayerController.");
        }

        Collectible[] crystals = Object.FindObjectsByType<Collectible>(FindObjectsSortMode.None);
        foreach (Collectible crystal in crystals)
        {
            AlignRendererBottom(crystal.transform, floorY + 0.05f, "cristal " + crystal.name);
        }

        GoalZone portal = Object.FindFirstObjectByType<GoalZone>();
        if (portal != null)
        {
            AlignRendererBottom(portal.transform, floorY + 0.02f, "portal");
        }
        else
        {
            Debug.LogWarning("[LevelFix] no se encontro GoalZone.");
        }

        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        Debug.Log("[LevelFix] nivel aplanado y alineado.");
        return true;
    }

    private static void FlattenTerrain(Terrain terrain, Bounds area, float floorY)
    {
        TerrainData data = terrain.terrainData;
        int resolution = data.heightmapResolution;
        float[,] heights = data.GetHeights(0, 0, resolution, resolution);

        Vector3 terrainPosition = terrain.transform.position;
        Vector3 size = data.size;
        float floorHeight = (floorY - terrainPosition.y) / size.y;

        int changed = 0;
        for (int z = 0; z < resolution; z++)
        {
            float worldZ = terrainPosition.z + (z / (resolution - 1f)) * size.z;

            for (int x = 0; x < resolution; x++)
            {
                float worldX = terrainPosition.x + (x / (resolution - 1f)) * size.x;

                float dx = Mathf.Max(area.min.x - worldX, 0f, worldX - area.max.x);
                float dz = Mathf.Max(area.min.z - worldZ, 0f, worldZ - area.max.z);
                float distance = Mathf.Sqrt(dx * dx + dz * dz);

                if (distance >= BlendWidth)
                {
                    continue;
                }

                float blend = Mathf.SmoothStep(0f, 1f, distance / BlendWidth);
                heights[z, x] = Mathf.Lerp(floorHeight, heights[z, x], blend);
                changed++;
            }
        }

        Undo.RegisterCompleteObjectUndo(data, "Flatten maze terrain");
        data.SetHeights(0, 0, heights);
        EditorUtility.SetDirty(data);
        Debug.Log("[LevelFix] heightmap samples modificados: " + changed +
                  " | area x=" + area.min.x.ToString("F1") + ".." + area.max.x.ToString("F1") +
                  " z=" + area.min.z.ToString("F1") + ".." + area.max.z.ToString("F1"));
    }

    private static void AlignRendererBottom(Transform root, float targetBottom, string label)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        bool hasBounds = false;
        Bounds bounds = new Bounds();

        foreach (Renderer renderer in renderers)
        {
            if (renderer == null || renderer is ParticleSystemRenderer || renderer is TrailRenderer)
            {
                continue;
            }

            if (!hasBounds)
            {
                bounds = renderer.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderer.bounds);
            }
        }

        if (!hasBounds)
        {
            Debug.LogWarning("[LevelFix] " + label + " no tiene renderers; no se alineo.");
            return;
        }

        float delta = targetBottom - bounds.min.y;
        Vector3 position = root.position;
        position.y += delta;
        root.position = position;
        Debug.Log("[LevelFix] " + label + " ajustado " + delta.ToString("F3") + " m.");
    }
}
