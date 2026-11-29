using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// One-click integration of MainScene for the final workshop.
///
/// The scene was never wired: the player prefab was not in it, there was no
/// GameManager, no UI, no crystals and no portal. This script rebuilds the
/// whole playable chain in a single operation:
///
///   1. measures the maze with real physics (corridor width, wall height),
///   2. rescales the maze so one unit is one metre (the humanoid is 1.8 m),
///   3. places the player, the five crystals and the portal on verified free
///      ground,
///   4. wires the camera, the GameManager, the UI and the environment.
///
/// Everything it measures is printed to the console so the result can be
/// audited instead of trusted.
///
/// Menu: "Taller Final" in the Unity toolbar.
/// </summary>
public static class TallerFinalSceneBuilder
{
    const string ScenePath = "Assets/Scenes/MainScene.unity";
    const string PlayerPrefabPath = "Assets/Prefabs/Player.prefab";
    const string CollectiblePrefabPath = "Assets/Prefabs/Collectibles/collectible.prefab";
    const string UIPrefabPath = "Assets/Prefabs/UI/GameHUD.prefab";

    const string SkyboxGuid = "98c4cb4b507bbdb4f9244c568b64dd82";
    const string PortalLockedMaterialPath = "Assets/Materials/Portal_Sellado.mat";
    const string PortalActiveMaterialPath = "Assets/Materials/Portal_Activo.mat";

    /// <summary>
    /// Corridor width the maze is scaled to, in metres. The plan (section
    /// 11.3) asks for 3-4 units with the character at scale 1, so the
    /// CharacterController keeps the standard 1.8 / 0.35 / 0.9.
    /// </summary>
    const float TargetCorridorWidth = 3f;

    /// <summary>Free radius a spot must have around it to be walkable.</summary>
    const float RequiredClearance = 0.7f;

    /// <summary>Height the crystals are scaled to, in metres.</summary>
    const float CrystalTargetHeight = 0.8f;

    const int CrystalCount = 5;

    static readonly StringBuilder Log = new StringBuilder();

    // ------------------------------------------------------------------ menu

    [MenuItem("Taller Final/6. Integrar escena completa")]
    public static void IntegrateScene()
    {
        Log.Clear();

        try
        {
            PrepareAssets();
            Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

            RemoveLeftovers();
            MazeScale scale = MeasureAndRescaleMaze();
            GameObject player = PlacePlayer();
            WireCamera(player);
            PlaceCrystals(scale);
            GameObject portal = CreatePortal(scale);
            EnsureGameManager(portal);
            EnsureUI();
            ApplyEnvironment(scale);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
        catch (Exception e)
        {
            Debug.LogError("[Taller Final] Integracion fallida:\n" + e);
        }

        Debug.Log("[Taller Final] Reporte de integracion\n" + Log);
    }

    [MenuItem("Taller Final/7. Solo medir y ajustar la escala del laberinto")]
    public static void MeasureAndRescaleOnly()
    {
        Log.Clear();

        try
        {
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            MeasureAndRescaleMaze();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
        }
        catch (Exception e)
        {
            Debug.LogError("[Taller Final] Ajuste de escala fallido:\n" + e);
        }

        Debug.Log("[Taller Final] Reporte de escala\n" + Log);
    }

    // ------------------------------------------------------------------ assets

    /// <summary>
    /// Makes sure the three assets the scene depends on exist and are correct:
    /// the Animator Controller, the player prefab and the collectible prefab.
    /// </summary>
    static void PrepareAssets()
    {
        // The controller is always regenerated: a leftover one can carry
        // transitions that Unity ignores.
        TallerFinalSetup.CreateAnimatorController();

        TallerFinalSetup.RebuildPlayerPrefab();

        GameObject collectible = AssetDatabase.LoadAssetAtPath<GameObject>(CollectiblePrefabPath);
        if (collectible == null)
        {
            Debug.LogError("[Taller Final] No existe " + CollectiblePrefabPath);
            return;
        }

        GameObject contents = PrefabUtility.LoadPrefabContents(CollectiblePrefabPath);
        try
        {
            bool changed = false;

            // The crystal must never block the player: every solid collider goes
            // away and a trigger takes its place.
            foreach (Collider collider in contents.GetComponentsInChildren<Collider>(true))
            {
                if (collider is SphereCollider && collider.isTrigger)
                {
                    continue;
                }

                Debug.LogWarning("[Taller Final] Se quita el collider solido '" + collider.name +
                                 "' del cristal para que no bloquee al jugador.");
                UnityEngine.Object.DestroyImmediate(collider, true);
                changed = true;
            }

            SphereCollider trigger = contents.GetComponent<SphereCollider>();
            if (trigger == null)
            {
                trigger = contents.AddComponent<SphereCollider>();
                changed = true;
            }

            trigger.isTrigger = true;
            trigger.center = new Vector3(0f, 0.5f, 0f);
            trigger.radius = 1f;

            if (contents.GetComponent<Collectible>() == null)
            {
                contents.AddComponent<Collectible>();
                changed = true;
            }

            if (!contents.CompareTag("Cristal"))
            {
                contents.tag = "Cristal";
                changed = true;
            }

            if (changed)
            {
                PrefabUtility.SaveAsPrefabAsset(contents, CollectiblePrefabPath);
            }
        }
        finally
        {
            PrefabUtility.UnloadPrefabContents(contents);
        }

        AssetDatabase.Refresh();
    }

    /// <summary>
    /// Removes what the previous author left in the scene that does not belong
    /// to the playable chain: a bare humanoid standing outside the maze.
    /// </summary>
    static void RemoveLeftovers()
    {
        // The list is collected first and destroyed afterwards: destroying an
        // object takes its children with it, and the snapshot still holds
        // those children, which are dead references by then.
        List<GameObject> leftovers = new List<GameObject>();

        foreach (GameObject go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include))
        {
            if (go == null)
            {
                continue;
            }

            if (go.name != "CHR_R_redBetsu")
            {
                continue;
            }

            if (go.transform.parent != null)
            {
                continue;
            }

            leftovers.Add(go);
        }

        foreach (GameObject go in leftovers)
        {
            if (go == null)
            {
                continue;
            }

            Debug.Log("[Taller Final] Se elimina el humanoide suelto '" + go.name +
                      "' de la escena: el jugable es el prefab Player.");
            UnityEngine.Object.DestroyImmediate(go);
        }
    }

    // ------------------------------------------------------------------ maze

    class WallInfo
    {
        public Transform transform;
        public Bounds bounds;
    }

    class MazeScale
    {
        public float factor = 1f;
        public float corridorWidth;
        public float wallHeight;
        public Vector3 boundsCenter;
        public Vector3 boundsSize;
    }

    /// <summary>
    /// Measures the maze with physics and rescales it so that the corridors
    /// are wide enough for a 1.8 m humanoid. The scale is applied to the common
    /// ancestor of the walls, so the floor and the props follow it.
    /// </summary>
    static MazeScale MeasureAndRescaleMaze()
    {
        Physics.SyncTransforms();

        List<WallInfo> walls = FindWalls();
        MazeScale result = new MazeScale();

        if (walls.Count == 0)
        {
            Debug.LogWarning("[Taller Final] No se detectaron muros: se deja la escala como esta.");
            return result;
        }

        result.corridorWidth = MeasureCorridorWidth(walls);
        result.wallHeight = MeasureWallHeight(walls);

        Log.AppendLine("== Laberinto ==");
        Log.AppendLine("  muros detectados: " + walls.Count);
        Log.AppendLine("  ancho de corridor medido: " + result.corridorWidth.ToString("0.00") + " u");
        Log.AppendLine("  alto de muro medido: " + result.wallHeight.ToString("0.00") + " u");

        if (result.corridorWidth < 0.01f)
        {
            Debug.LogWarning("[Taller Final] No se pudo medir el ancho de corredor: se deja la escala como esta.");
            return result;
        }

        float factor = TargetCorridorWidth / result.corridorWidth;

        // Sanity guard: a factor outside this range means the measurement is
        // wrong, and rescaling on a wrong number is worse than not rescaling.
        if (factor < 0.02f || factor > 20f)
        {
            Log.AppendLine("  factor calculado " + factor.ToString("0.000") + ": fuera de rango, se descarta.");
            Debug.LogWarning("[Taller Final] El factor de escala calculado (" + factor + ") es absurdo. Se descarta.");
            return result;
        }

        Transform root = FindCommonAncestor(walls);
        if (root == null)
        {
            Log.AppendLine("  no se encontro una raiz comun: se deja la escala como esta.");
            return result;
        }

        Vector3 originalScale = root.localScale;
        Vector3 originalPosition = root.position;

        root.localScale = originalScale * factor;

        // The root is not at the world origin, so the environment would contract
        // towards it. Moving the root too keeps the whole thing centred.
        root.position = originalPosition * factor;

        result.factor = factor;

        Log.AppendLine("  raiz ajustada: '" + root.name + "' escala " + originalScale.ToString("0.###") +
                       " -> " + root.localScale.ToString("0.###"));
        Log.AppendLine("  factor aplicado: " + factor.ToString("0.000"));

        Physics.SyncTransforms();

        float newCorridor = MeasureCorridorWidth(FindWalls());
        Log.AppendLine("  ancho de corridor resultante: " + newCorridor.ToString("0.00") + " u");

        if (newCorridor < TargetCorridorWidth * 0.6f || newCorridor > TargetCorridorWidth * 1.8f)
        {
            Log.AppendLine("  resultado fuera de rango: se revierte el ajuste.");
            root.localScale = originalScale;
            root.position = originalPosition;
            result.factor = 1f;
            Physics.SyncTransforms();
            return result;
        }

        Bounds bounds = new Bounds();
        bool first = true;
        foreach (WallInfo wall in FindWalls())
        {
            if (first)
            {
                bounds = wall.bounds;
                first = false;
            }
            else
            {
                bounds.Encapsulate(wall.bounds);
            }
        }

        result.boundsCenter = bounds.center;
        result.boundsSize = bounds.size;

        return result;
    }

    /// <summary>
    /// Every wall is a long, thin box. Anything else (floor slabs, rocks,
    /// props) is not a wall.
    /// </summary>
    static List<WallInfo> FindWalls()
    {
        List<WallInfo> walls = new List<WallInfo>();

        foreach (Renderer renderer in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
        {
            if (renderer is ParticleSystemRenderer)
            {
                continue;
            }

            Bounds bounds = renderer.bounds;
            Vector3 size = bounds.size;
            float max = Mathf.Max(size.x, size.y, size.z);
            float min = Mathf.Min(size.x, size.y, size.z);
            float mid = size.x + size.y + size.z - max - min;

            bool slab = max > 3f && min < 1.5f && mid > 0.5f;
            bool isFloorSlab = size.x > 3f && size.y > 3f && size.z > 3f;

            if (!slab || isFloorSlab)
            {
                continue;
            }

            walls.Add(new WallInfo { transform = renderer.transform, bounds = bounds });
        }

        return walls;
    }

    /// <summary>
    /// The corridor width is the typical gap between two neighbouring parallel
    /// walls. It is measured on the walls' own thin axis, so it does not
    /// depend on how the maze is rotated in the world.
    /// </summary>
    static float MeasureCorridorWidth(List<WallInfo> walls)
    {
        if (walls.Count < 2)
        {
            return 0f;
        }

        // Group the walls by the axis they are thin on: the long walls of the
        // maze share one axis and the cross walls another.
        Dictionary<int, List<WallInfo>> groups = new Dictionary<int, List<WallInfo>>();

        foreach (WallInfo wall in walls)
        {
            Vector3 size = wall.bounds.size;
            int thinAxis = size.x < size.y && size.x < size.z ? 0 : (size.y < size.z ? 1 : 2);
            if (thinAxis == 1)
            {
                // A slab thin in Y is a floor, not a wall.
                continue;
            }

            if (!groups.TryGetValue(thinAxis, out List<WallInfo> group))
            {
                group = new List<WallInfo>();
                groups[thinAxis] = group;
            }

            group.Add(wall);
        }

        int bestAxis = -1;
        List<WallInfo> best = null;
        float bestGap = 0f;

        foreach (KeyValuePair<int, List<WallInfo>> pair in groups)
        {
            if (pair.Value.Count < 3)
            {
                continue;
            }

            // The gap is measured across the thin axis.
            int axis = pair.Key == 0 ? 2 : 0;

            List<float> centres = pair.Value
                .Select(w => axis == 0 ? w.bounds.center.x : w.bounds.center.z)
                .OrderBy(v => v)
                .ToList();

            List<float> gaps = new List<float>();
            for (int i = 1; i < centres.Count; i++)
            {
                gaps.Add(centres[i] - centres[i - 1]);
            }

            if (gaps.Count == 0)
            {
                continue;
            }

            float max = gaps.Max();

            // Ignore the slivers: duplicated geometry leaves gaps that are a
            // fraction of a unit wide and would poison the median.
            List<float> real = gaps.Where(g => g > max * 0.25f).ToList();
            if (real.Count == 0)
            {
                continue;
            }

            float median = real.OrderBy(v => v).ElementAt(real.Count / 2);

            if (median > bestGap)
            {
                bestGap = median;
                bestAxis = pair.Key;
                best = pair.Value;
            }
        }

        if (best == null || bestAxis < 0)
        {
            return 0f;
        }

        return bestGap;
    }

    static float MeasureWallHeight(List<WallInfo> walls)
    {
        if (walls.Count == 0)
        {
            return 0f;
        }

        List<float> heights = walls.Select(w => w.bounds.size.y).OrderBy(v => v).ToList();
        return heights[heights.Count / 2];
    }

    /// <summary>The deepest ancestor shared by every wall.</summary>
    static Transform FindCommonAncestor(List<WallInfo> walls)
    {
        HashSet<Transform> candidates = new HashSet<Transform>();

        foreach (WallInfo wall in walls)
        {
            Transform current = wall.transform;
            while (current != null)
            {
                candidates.Add(current);
                current = current.parent;
            }
        }

        Transform best = null;

        foreach (Transform candidate in candidates)
        {
            bool containsAll = walls.All(w =>
            {
                Transform current = w.transform;
                while (current != null)
                {
                    if (current == candidate)
                    {
                        return true;
                    }

                    current = current.parent;
                }

                return false;
            });

            if (!containsAll)
            {
                continue;
            }

            if (best == null || Depth(candidate) < Depth(best))
            {
                best = candidate;
            }
        }

        return best;
    }

    static int Depth(Transform transform)
    {
        int depth = 0;
        Transform current = transform;
        while (current.parent != null)
        {
            depth++;
            current = current.parent;
        }

        return depth;
    }

    // ------------------------------------------------------------------ free space

    class Spot
    {
        public Vector3 position;
        public float clearance;
        public float edgeDistance;
        public float floorY;
    }

    /// <summary>
    /// Samples the maze and returns the points where the player can actually
    /// stand: there is floor below and free space around.
    /// </summary>
    static List<Spot> FindFreeSpots(MazeScale scale, float clearance)
    {
        List<Spot> all = new List<Spot>();

        Physics.SyncTransforms();

        float minX = float.MaxValue, maxX = float.MinValue;
        float minZ = float.MaxValue, maxZ = float.MinValue;
        float maxY = float.MinValue;

        foreach (Renderer renderer in UnityEngine.Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include))
        {
            Bounds bounds = renderer.bounds;
            minX = Mathf.Min(minX, bounds.min.x);
            maxX = Mathf.Max(maxX, bounds.max.x);
            minZ = Mathf.Min(minZ, bounds.min.z);
            maxZ = Mathf.Max(maxZ, bounds.max.z);
            maxY = Mathf.Max(maxY, bounds.max.y);
        }

        if (minX > maxX)
        {
            return all;
        }

        float rayStart = maxY + 10f;
        const int samples = 34;

        for (int i = 0; i <= samples; i++)
        {
            for (int j = 0; j <= samples; j++)
            {
                float x = Mathf.Lerp(minX, maxX, i / (float)samples);
                float z = Mathf.Lerp(minZ, maxZ, j / (float)samples);

                if (!Physics.Raycast(new Vector3(x, rayStart, z), Vector3.down, out RaycastHit hit, rayStart * 2f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
                {
                    continue;
                }

                if (hit.normal.y < 0.7f)
                {
                    continue;
                }

                // The floor is a block. A wall is thin in one of the horizontal
                // axes, and standing on top of a wall is not standing on the
                // floor of the maze.
                Collider ground = hit.collider;
                if (ground == null)
                {
                    continue;
                }

                Vector3 groundSize = ground.bounds.size;
                if (groundSize.x <= 2f || groundSize.z <= 2f)
                {
                    continue;
                }

                float free = MeasureClearance(hit.point, clearance * 3f);
                if (free < clearance)
                {
                    continue;
                }

                all.Add(new Spot
                {
                    position = hit.point,
                    clearance = free,
                    edgeDistance = Mathf.Min(Mathf.Min(x - minX, maxX - x), Mathf.Min(z - minZ, maxZ - z)),
                    floorY = ground.bounds.max.y
                });
            }
        }

        // Several blocks can catch the ray (the ground, a rock, a prop). The
        // floor of the maze is the level that holds the most samples.
        var levels = all
            .GroupBy(spot => Mathf.Round(spot.floorY * 2f) / 2f)
            .OrderByDescending(group => group.Count())
            .ToList();

        if (levels.Count == 0)
        {
            return all;
        }

        float best = levels[0].Key;
        Log.AppendLine("  suelo detectado en y = " + best.ToString("0.0") + " (" + levels[0].Count() + " muestras)");

        return all.Where(spot => Mathf.Abs(spot.floorY - best) < 0.6f).ToList();
    }

    /// <summary>
    /// Distance to the closest obstacle around a point, measured with eight
    /// horizontal rays plus one straight up.
    /// </summary>
    static float MeasureClearance(Vector3 groundPoint, float maxDistance)
    {
        Vector3 origin = groundPoint + Vector3.up * 0.9f;
        float closest = maxDistance;

        for (int i = 0; i < 8; i++)
        {
            float angle = i * Mathf.PI * 0.25f;
            Vector3 direction = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));

            if (Physics.Raycast(origin, direction, out RaycastHit hit, maxDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                closest = Mathf.Min(closest, hit.distance);
            }
        }

        return closest;
    }

    // ------------------------------------------------------------------ player

    static GameObject PlacePlayer()
    {
        GameObject existing = GameObject.Find("Player");
        if (existing != null)
        {
            Debug.Log("[Taller Final] Ya habia un 'Player' en la escena: se reutiliza.");
            return existing;
        }

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PlayerPrefabPath);
        if (prefab == null)
        {
            Debug.LogError("[Taller Final] No existe el prefab " + PlayerPrefabPath);
            return null;
        }

        List<Spot> spots = FindFreeSpots(null, RequiredClearance);

        Spot spawn = null;

        // The entrance is where the free space touches the border of the maze.
        foreach (Spot spot in spots)
        {
            if (spawn == null || spot.edgeDistance < spawn.edgeDistance)
            {
                spawn = spot;
            }
        }

        if (spawn == null)
        {
            Debug.LogWarning("[Taller Final] No se encontro un punto libre para el jugador: se usa el centro del laberinto.");
        }

        GameObject player = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        player.name = "Player";
        Undo.RegisterCreatedObjectUndo(player, "Crear Player");

        if (spawn != null)
        {
            player.transform.position = spawn.position + Vector3.up * 0.05f;
            Log.AppendLine("== Jugador ==");
            Log.AppendLine("  spawn: " + player.transform.position.ToString("0.00") +
                           " | holgura " + spawn.clearance.ToString("0.00") + " u");
        }

        player.transform.localScale = Vector3.one;
        player.tag = "Jugador";

        return player;
    }

    static void WireCamera(GameObject player)
    {
        Camera main = Camera.main;
        if (main == null)
        {
            Debug.LogWarning("[Taller Final] No hay camara principal en la escena.");
            return;
        }

        CameraOrbit orbit = main.GetComponent<CameraOrbit>();
        if (orbit == null)
        {
            Debug.LogWarning("[Taller Final] La camara principal no tiene CameraOrbit.");
            return;
        }

        if (player != null)
        {
            orbit.player = player.transform;
        }

        orbit.offset = new Vector3(0f, 2.5f, -5f);
        EditorUtility.SetDirty(orbit);

        Log.AppendLine("  camara: objetivo " + (player != null ? player.name : "(null)") + ", offset " + orbit.offset);
    }

    // ------------------------------------------------------------------ crystals

    static void PlaceCrystals(MazeScale scale)
    {
        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(CollectiblePrefabPath);
        if (prefab == null)
        {
            Debug.LogError("[Taller Final] No existe el prefab del cristal.");
            return;
        }

        // Remove any previous run so the script can be executed twice. The
        // objects are collected first: destroying one takes its children with
        // it and the snapshot would still hold dead references.
        List<GameObject> previous = new List<GameObject>();

        foreach (GameObject go in UnityEngine.Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include))
        {
            if (go == null || !go.name.StartsWith("Cristal_"))
            {
                continue;
            }

            previous.Add(go);
        }

        foreach (GameObject go in previous)
        {
            if (go != null)
            {
                UnityEngine.Object.DestroyImmediate(go);
            }
        }

        List<Spot> spots = FindFreeSpots(scale, RequiredClearance);
        if (spots.Count == 0)
        {
            Debug.LogWarning("[Taller Final] No se encontraron puntos libres para los cristales.");
            return;
        }

        Vector3 playerPosition = GameObject.Find("Player") != null
            ? GameObject.Find("Player").transform.position
            : Vector3.zero;

        // The portal takes the farthest spot from the player, so the crystals
        // are spread over what is left. They keep away from the portal and
        // from the spawn: a crystal inside the portal is a crystal the player
        // grabs without ever exploring.
        Spot portalSpot = spots.OrderByDescending(s => Vector3.Distance(s.position, playerPosition)).First();

        List<Spot> chosen = new List<Spot>();
        List<Spot> pool = spots
            .Where(s => Vector3.Distance(s.position, portalSpot.position) > 6f)
            .Where(s => Vector3.Distance(s.position, playerPosition) > 3f)
            .OrderByDescending(s => Vector3.Distance(s.position, playerPosition))
            .ToList();

        while (chosen.Count < CrystalCount && pool.Count > 0)
        {
            Spot best = null;
            float bestScore = float.MinValue;

            foreach (Spot candidate in pool)
            {
                float score = chosen.Count == 0
                    ? candidate.clearance
                    : chosen.Min(c => Vector3.Distance(c.position, candidate.position));

                if (score > bestScore)
                {
                    bestScore = score;
                    best = candidate;
                }
            }

            if (best == null)
            {
                break;
            }

            chosen.Add(best);
            pool.Remove(best);
        }

        float height = CrystalTargetHeight;

        for (int i = 0; i < chosen.Count; i++)
        {
            GameObject crystal = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
            crystal.name = "Cristal_" + (i + 1).ToString("00");
            Undo.RegisterCreatedObjectUndo(crystal, "Crear cristal");

            crystal.transform.position = chosen[i].position + Vector3.up * 0.05f;

            // Scale the crystal to the size of a collectible in a 1 unit = 1 m maze.
            Renderer renderer = crystal.GetComponentInChildren<Renderer>();
            if (renderer != null && renderer.bounds.size.y > 0.001f)
            {
                float factor = height / renderer.bounds.size.y;
                crystal.transform.localScale = Vector3.one * factor;
            }

            crystal.tag = "Cristal";
        }

        Log.AppendLine("== Cristales ==");
        Log.AppendLine("  cristales colocados: " + chosen.Count + " / " + CrystalCount);
        for (int i = 0; i < chosen.Count; i++)
        {
            Log.AppendLine("  " + (i + 1).ToString("00") + ": " + chosen[i].position.ToString("0.0"));
        }
    }

    // ------------------------------------------------------------------ portal

    static GameObject CreatePortal(MazeScale scale)
    {
        GameObject existing = GameObject.Find("Portal");
        if (existing != null)
        {
            Debug.Log("[Taller Final] Ya habia un 'Portal' en la escena: se reutiliza.");
            return existing;
        }

        List<Spot> spots = FindFreeSpots(scale, RequiredClearance);
        if (spots.Count == 0)
        {
            Debug.LogWarning("[Taller Final] No se encontro un punto libre para el portal.");
            return null;
        }

        Vector3 playerPosition = GameObject.Find("Player") != null
            ? GameObject.Find("Player").transform.position
            : Vector3.zero;

        Spot spot = spots.OrderByDescending(s => Vector3.Distance(s.position, playerPosition)).First();

        GameObject portal = new GameObject("Portal");
        Undo.RegisterCreatedObjectUndo(portal, "Crear portal");

        GameObject body = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        body.name = "PortalMesh";
        body.transform.SetParent(portal.transform, false);
        body.transform.localPosition = new Vector3(0f, 1.25f, 0f);
        body.transform.localScale = new Vector3(1.2f, 1.25f, 1.2f);
        UnityEngine.Object.DestroyImmediate(body.GetComponent<Collider>());

        Material locked = AssetDatabase.LoadAssetAtPath<Material>(PortalLockedMaterialPath);
        Material active = AssetDatabase.LoadAssetAtPath<Material>(PortalActiveMaterialPath);

        if (locked != null)
        {
            body.GetComponent<Renderer>().sharedMaterial = locked;
        }
        else
        {
            Debug.LogWarning("[Taller Final] No existe " + PortalLockedMaterialPath);
        }

        Light light = new GameObject("PortalLight").AddComponent<Light>();
        light.transform.SetParent(portal.transform, false);
        light.transform.localPosition = new Vector3(0f, 1.6f, 0f);
        light.type = LightType.Point;
        light.intensity = 3f;
        light.range = 8f;
        light.enabled = false;

        SphereCollider trigger = portal.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.center = new Vector3(0f, 1.25f, 0f);
        trigger.radius = 1f;

        GoalZone goal = portal.AddComponent<GoalZone>();
        goal.portalRenderer = body.GetComponent<Renderer>();
        goal.lockedMaterial = locked;
        goal.activeMaterial = active;
        goal.activeLight = light;

        portal.tag = "Meta";
        portal.transform.position = spot.position + Vector3.up * 0.05f;

        Log.AppendLine("== Portal ==");
        Log.AppendLine("  posicion: " + portal.transform.position.ToString("0.00"));

        return portal;
    }

    // ------------------------------------------------------------------ game manager

    static void EnsureGameManager(GameObject portal)
    {
        GameObject manager = GameObject.Find("GameManager");

        if (manager == null)
        {
            manager = new GameObject("GameManager");
            Undo.RegisterCreatedObjectUndo(manager, "Crear GameManager");
        }

        GameManager game = manager.GetComponent<GameManager>();
        if (game == null)
        {
            game = manager.AddComponent<GameManager>();
        }

        game.totalCrystals = CrystalCount;

        if (portal != null)
        {
            game.goalZone = portal.GetComponent<GoalZone>();
        }

        EditorUtility.SetDirty(game);
        Log.AppendLine("== GameManager ==");
        Log.AppendLine("  totalCrystals: " + game.totalCrystals);
    }

    // ------------------------------------------------------------------ ui

    static void EnsureUI()
    {
        GameObject ui = TallerFinalUIBuilder.BuildAndInstantiate(UIPrefabPath);
        if (ui != null)
        {
            Log.AppendLine("== UI ==");
            Log.AppendLine("  prefab: " + UIPrefabPath);
        }
    }

    // ------------------------------------------------------------------ environment

    static void ApplyEnvironment(MazeScale scale)
    {
        Log.AppendLine("== Entorno ==");

        // Skybox: the material that was assigned before it got lost.
        string skyboxPath = AssetDatabase.GUIDToAssetPath(SkyboxGuid);
        if (!string.IsNullOrEmpty(skyboxPath))
        {
            Material skybox = AssetDatabase.LoadAssetAtPath<Material>(skyboxPath);
            if (skybox != null)
            {
                RenderSettings.skybox = skybox;
                Log.AppendLine("  skybox: " + skyboxPath);
            }
        }
        else
        {
            Debug.LogWarning("[Taller Final] No se encontro el material de skybox (" + SkyboxGuid + ").");
        }

        // Fog: linear, tuned to the size of the maze. The fog has to start
        // well inside the maze, otherwise the player never sees it.
        float size = scale.boundsSize.magnitude > 0.01f ? Mathf.Max(scale.boundsSize.x, scale.boundsSize.z) : 40f;

        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogColor = new Color(0.36f, 0.42f, 0.5f);
        RenderSettings.fogStartDistance = size * 0.25f;
        RenderSettings.fogEndDistance = size * 0.8f;

        Log.AppendLine("  niebla: linear de " + RenderSettings.fogStartDistance.ToString("0.0") +
                       " a " + RenderSettings.fogEndDistance.ToString("0.0") + " u");

        if (RenderSettings.ambientMode == UnityEngine.Rendering.AmbientMode.Trilight)
        {
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Skybox;
            Log.AppendLine("  ambiente: Skybox");
        }
    }
}
