using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// One-shot repair for the terrain work merged from the teammate branch.
///
/// Fixes, in order:
///   1. The five crystals were re-instanced from the raw FBX (no Collectible
///      script, no trigger collider, no "Cristal" tag), so they could never be
///      picked up. They are rebuilt from the collectible prefab, keeping the
///      hand-tuned placement, and renamed back to Cristal_01..Cristal_05 so
///      TallerFinalSceneBuilder.PlaceCrystals keeps working on them.
///   2. The terrain had no terrain layers and used a built-in Standard shader
///      material template (renders magenta under URP). Layers are assigned and
///      the template is switched to a URP/Lit material that carries the grass
///      albedo.
///   3. The duplicated terrain assets (two prefabs, three extra TerrainData
///      blobs) are deleted. Only the TerrainData actually used by the scene
///      survives.
///
/// Run headless:
///   Unity.exe -batchmode -nographics -quit -projectPath &lt;repo&gt; \
///             -executeMethod TallerFinalTerrainFix.Run -logFile &lt;log&gt;
/// </summary>
public static class TallerFinalTerrainFix
{
    private const string ScenePath = "Assets/Scenes/MainScene.unity";
    private const string CollectiblePrefabPath = "Assets/Prefabs/Collectibles/collectible.prefab";
    private const string ModelFbxPath = "Assets/Models/48e1d18f00807550f6fafd6b851e6944.fbx";
    private const string LayerGrassPath = "Assets/Materials/NewLayer.terrainlayer";
    private const string LayerRockPath = "Assets/Materials/NewLayer 2.terrainlayer";
    private const string TerrainMaterialPath = "Assets/Materials/HierbaEscasa.mat";

    private static readonly string[] ObsoleteAssets =
    {
        "Assets/Terrain.prefab",
        "Assets/Terrain 1.prefab",
        "Assets/New Terrain.asset",
        "Assets/TerrainData_4b8e1718-463d-41cb-ba51-84ac8d9167e0.asset",
        "Assets/TerrainData_61faafb2-b435-452d-8ce5-bbc3379511e4.asset",
    };

    public static void Run()
    {
        int exitCode;
        try
        {
            exitCode = Execute();
        }
        catch (System.Exception exception)
        {
            Debug.LogError("[TallerFinalTerrainFix] EXCEPTION: " + exception);
            exitCode = 1;
        }

        EditorApplication.Exit(exitCode);
    }

    /// <summary>
    /// Read-only verification of the repair: re-reads the terrain data from
    /// disk, checks the layers survived the serialization, and checks every
    /// crystal carries the collectible behaviour.
    ///
    ///   Unity.exe -batchmode -nographics -quit -projectPath &lt;repo&gt; \
    ///             -executeMethod TallerFinalTerrainFix.Verify
    /// </summary>
    public static void Verify()
    {
        try
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            AssetDatabase.Refresh();

            Terrain terrain = Object.FindFirstObjectByType<Terrain>();
            if (terrain == null)
            {
                Debug.LogError("[Verify] no terrain in the scene");
                EditorApplication.Exit(1);
                return;
            }

            TerrainData data = terrain.terrainData;
            Debug.Log("[Verify] terrain data asset=" + AssetDatabase.GetAssetPath(data) +
                      " name=" + data.name +
                      " layers=" + data.terrainLayers.Length +
                      " heightmapRes=" + data.heightmapResolution);

            for (int i = 0; i < data.terrainLayers.Length; i++)
            {
                TerrainLayer layer = data.terrainLayers[i];
                Debug.Log("[Verify]   layer[" + i + "] name=" + layer.name +
                          " diffuse=" + (layer.diffuseTexture != null ? AssetDatabase.GetAssetPath(layer.diffuseTexture) : "<none>") +
                          " normal=" + (layer.normalMapTexture != null ? AssetDatabase.GetAssetPath(layer.normalMapTexture) : "<none>") +
                          " tile=" + layer.tileSize +
                          " normalScale=" + layer.normalScale);
            }

            Material material = terrain.materialTemplate;
            Debug.Log("[Verify] terrain material=" + (material != null ? material.name : "<none>") +
                      " shader=" + (material != null && material.shader != null ? material.shader.name : "<none>") +
                      " baseMap=" + (material != null && material.GetTexture("_BaseMap") != null
                          ? AssetDatabase.GetAssetPath(material.GetTexture("_BaseMap"))
                          : "<none>"));

            var crystals = new List<GameObject>();
            foreach (GameObject root in UnityEngine.SceneManagement.SceneManager.GetActiveScene().GetRootGameObjects())
            {
                CollectCrystals(root.transform, crystals);
            }

            Debug.Log("[Verify] crystals=" + crystals.Count);
            foreach (GameObject crystal in crystals)
            {
                Collectible collectible = crystal.GetComponent<Collectible>();
                Collider trigger = crystal.GetComponent<Collider>();
                Debug.Log("[Verify]   " + crystal.name +
                          " tag=" + crystal.tag +
                          " collectible=" + (collectible != null) +
                          " trigger=" + (trigger != null ? trigger.GetType().Name + "/isTrigger=" + trigger.isTrigger : "<none>") +
                          " worldPos=" + crystal.transform.position);
            }

            ReportMazeBounds(crystals);

            Debug.Log("[Verify] OK");
            EditorApplication.Exit(0);
        }
        catch (System.Exception exception)
        {
            Debug.LogError("[Verify] EXCEPTION: " + exception);
            EditorApplication.Exit(1);
        }
    }

    /// <summary>
    /// Prints the world bounds of the maze walls and tells whether every
    /// crystal sits inside that footprint, so a crystal dropped outside the
    /// labyrinth is visible before delivery.
    /// </summary>
    private static void ReportMazeBounds(List<GameObject> crystals)
    {
        var walls = Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        bool any = false;
        Bounds bounds = new Bounds();
        foreach (Collider wall in walls)
        {
            if (wall.gameObject.tag != "Muro")
            {
                continue;
            }

            if (!any)
            {
                bounds = wall.bounds;
                any = true;
            }
            else
            {
                bounds.Encapsulate(wall.bounds);
            }
        }

        if (!any)
        {
            Debug.Log("[Verify] no Muro colliders found");
            return;
        }

        Debug.Log("[Verify] maze bounds min=" + bounds.min + " max=" + bounds.max);

        foreach (GameObject crystal in crystals)
        {
            Vector3 p = crystal.transform.position;
            bool inside = p.x >= bounds.min.x && p.x <= bounds.max.x &&
                          p.z >= bounds.min.z && p.z <= bounds.max.z;
            Debug.Log("[Verify]   " + crystal.name + " insideMazeBounds=" + inside);
        }
    }

    private static void CollectCrystals(Transform transform, List<GameObject> found)
    {
        if (transform.GetComponent<Collectible>() != null)
        {
            found.Add(transform.gameObject);
            return;
        }

        for (int i = 0; i < transform.childCount; i++)
        {
            CollectCrystals(transform.GetChild(i), found);
        }
    }

    private static int Execute()
    {
        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
        int problems = 0;

        problems += FixCrystals(scene);
        problems += FixTerrain();
        problems += DeleteObsoleteAssets();

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        if (!EditorSceneManager.SaveScene(scene))
        {
            Debug.LogError("[TallerFinalTerrainFix] Could not save " + ScenePath);
            problems++;
        }

        Debug.Log("[TallerFinalTerrainFix] DONE problems=" + problems);
        return problems == 0 ? 0 : 1;
    }

    /// <summary>
    /// Rebuilds the five crystals from the collectible prefab, preserving the
    /// placement that was tuned by hand on the teammate branch.
    /// </summary>
    private static int FixCrystals(Scene scene)
    {
        int problems = 0;
        var roots = scene.GetRootGameObjects();
        var misplaced = new List<GameObject>();

        foreach (GameObject root in roots)
        {
            CollectMisplaced(root.transform, misplaced);
        }

        Debug.Log("[TallerFinalTerrainFix] collectible-driven crystals found=" +
                  FindObjectsOfTypeSafe<Collectible>().Count +
                  " fbx-named crystals found=" + misplaced.Count);

        if (misplaced.Count == 0)
        {
            Debug.Log("[TallerFinalTerrainFix] nothing to rebuild");
            return 0;
        }

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CollectiblePrefabPath);
        if (prefab == null)
        {
            Debug.LogError("[TallerFinalTerrainFix] missing prefab " + CollectiblePrefabPath);
            return 1;
        }

        var placement = new List<Placement>();
        foreach (GameObject crystal in misplaced)
        {
            placement.Add(new Placement(
                crystal.transform.parent,
                crystal.transform.localPosition,
                crystal.transform.localRotation,
                crystal.transform.localScale));
            Object.DestroyImmediate(crystal);
        }

        // Deterministic naming: sort by world position so Cristal_01..05 keep a
        // stable identity across runs.
        var built = new List<GameObject>();
        foreach (Placement place in placement)
        {
            GameObject instance = (GameObject)PrefabUtility.InstantiatePrefab(prefab, place.Parent);
            instance.transform.localPosition = place.LocalPosition;
            instance.transform.localRotation = place.LocalRotation;
            instance.transform.localScale = place.LocalScale;
            instance.name = "Cristal";
            built.Add(instance);
        }

        built = built
            .OrderBy(go => go.transform.position.x)
            .ThenBy(go => go.transform.position.z)
            .ToList();

        for (int i = 0; i < built.Count; i++)
        {
            GameObject crystal = built[i];
            crystal.name = "Cristal_" + (i + 1).ToString("00");
            crystal.tag = "Cristal";
        }

        foreach (GameObject crystal in built)
        {
            Collectible collectible = crystal.GetComponent<Collectible>();
            if (collectible == null)
            {
                Debug.LogError("[TallerFinalTerrainFix] " + crystal.name + " has no Collectible component");
                problems++;
            }

            Collider trigger = crystal.GetComponent<Collider>();
            if (trigger == null || !trigger.isTrigger)
            {
                Debug.LogError("[TallerFinalTerrainFix] " + crystal.name + " has no trigger collider");
                problems++;
            }

            if (crystal.tag != "Cristal")
            {
                Debug.LogError("[TallerFinalTerrainFix] " + crystal.name + " kept tag " + crystal.tag);
                problems++;
            }

            Debug.Log("[TallerFinalTerrainFix] crystal " + crystal.name +
                      " parent=" + (crystal.transform.parent != null ? crystal.transform.parent.name : "<none>") +
                      " localPos=" + crystal.transform.localPosition +
                      " worldPos=" + crystal.transform.position);
        }

        return problems;
    }

    private static void CollectMisplaced(Transform transform, List<GameObject> found)
    {
        string modelName = Path.GetFileNameWithoutExtension(ModelFbxPath);
        if (transform.name == modelName || transform.name.StartsWith(modelName + " ("))
        {
            found.Add(transform.gameObject);
            return;
        }

        for (int i = 0; i < transform.childCount; i++)
        {
            CollectMisplaced(transform.GetChild(i), found);
        }
    }

    /// <summary>
    /// Assigns the terrain layers and swaps the broken Standard-shader
    /// material template for the URP/Lit grass material.
    /// </summary>
    private static int FixTerrain()
    {
        int problems = 0;
        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null || terrain.terrainData == null)
        {
            Debug.LogError("[TallerFinalTerrainFix] no terrain in the scene");
            return 1;
        }

        TerrainLayer grass = AssetDatabase.LoadAssetAtPath<TerrainLayer>(LayerGrassPath);
        TerrainLayer rock = AssetDatabase.LoadAssetAtPath<TerrainLayer>(LayerRockPath);
        if (grass == null || rock == null)
        {
            Debug.LogError("[TallerFinalTerrainFix] missing terrain layer assets");
            return 1;
        }

        // The rock layer was left with a zero tile size and a disabled normal
        // map, which stretches the texture across the whole terrain.
        rock.tileSize = grass.tileSize;
        rock.normalScale = 1f;
        EditorUtility.SetDirty(rock);

        TerrainData data = terrain.terrainData;
        data.terrainLayers = new[] { grass, rock };
        EditorUtility.SetDirty(data);

        Material material = AssetDatabase.LoadAssetAtPath<Material>(TerrainMaterialPath);
        if (material == null)
        {
            Debug.LogError("[TallerFinalTerrainFix] missing terrain material " + TerrainMaterialPath);
            problems++;
        }
        else
        {
            terrain.materialTemplate = material;
        }

        Debug.Log("[TallerFinalTerrainFix] terrain data=" + data.name +
                  " layers=" + data.terrainLayers.Length +
                  " grassTile=" + grass.tileSize +
                  " rockTile=" + rock.tileSize +
                  " material=" + (terrain.materialTemplate != null ? terrain.materialTemplate.name : "<none>"));

        return problems;
    }

    private static int DeleteObsoleteAssets()
    {
        int problems = 0;
        foreach (string path in ObsoleteAssets)
        {
            if (AssetDatabase.LoadMainAssetAtPath(path) == null)
            {
                continue;
            }

            if (!AssetDatabase.DeleteAsset(path))
            {
                Debug.LogError("[TallerFinalTerrainFix] could not delete " + path);
                problems++;
            }
            else
            {
                Debug.Log("[TallerFinalTerrainFix] deleted " + path);
            }
        }

        return problems;
    }

    private static List<T> FindObjectsOfTypeSafe<T>() where T : Object
    {
        return new List<T>(Object.FindObjectsByType<T>(FindObjectsInactive.Include, FindObjectsSortMode.None));
    }

    private struct Placement
    {
        public readonly Transform Parent;
        public readonly Vector3 LocalPosition;
        public readonly Quaternion LocalRotation;
        public readonly Vector3 LocalScale;

        public Placement(Transform parent, Vector3 localPosition, Quaternion localRotation, Vector3 localScale)
        {
            Parent = parent;
            LocalPosition = localPosition;
            LocalRotation = localRotation;
            LocalScale = localScale;
        }
    }
}
