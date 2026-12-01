using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Read-only diagnostic for the ground under the player: which surface the
/// character actually stands on, how high the model's feet are, and where the
/// terrain sits relative to the maze.
///
///   Taller Final > 9. Diagnostico del suelo
///
/// It only reads and logs; it never modifies the project.
/// </summary>
public static class TallerFinalDiagnostics
{
    [MenuItem("Taller Final/9. Diagnostico del suelo")]
    public static void Run()
    {
        Debug.Log("[Diag] ===== DIAGNOSTICO DEL SUELO =====");

        PlayerController controller = Object.FindFirstObjectByType<PlayerController>();
        if (controller == null)
        {
            Debug.LogError("[Diag] no hay PlayerController en la escena");
            return;
        }

        Transform player = controller.transform;
        CharacterController cc = controller.GetComponent<CharacterController>();

        Debug.Log("[Diag] player=" + player.name +
                  " worldPos=" + player.position +
                  " layer=" + LayerMask.LayerToName(player.gameObject.layer));

        if (cc != null)
        {
            Vector3 bottom = player.position + cc.center - Vector3.up * cc.height * 0.5f;
            Vector3 top = player.position + cc.center + Vector3.up * cc.height * 0.5f;
            Debug.Log("[Diag] characterController height=" + cc.height +
                      " radius=" + cc.radius +
                      " stepOffset=" + cc.stepOffset +
                      " slopeLimit=" + cc.slopeLimit +
                      " isGrounded=" + cc.isGrounded +
                      " bottomWorld=" + bottom +
                      " topWorld=" + top);
        }

        // Where the model's feet really are.
        float lowest = float.MaxValue;
        float highest = float.MinHeight;
        string lowestName = "<none>";
        foreach (Renderer renderer in player.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer == null)
            {
                continue;
            }

            if (renderer.bounds.min.y < lowest)
            {
                lowest = renderer.bounds.min.y;
                lowestName = renderer.name;
            }

            if (renderer.bounds.max.y > highest)
            {
                highest = renderer.bounds.max.y;
            }
        }

        if (lowest != float.MaxValue)
        {
            Debug.Log("[Diag] modelo: render mas bajo='" + lowestName + "' pieEnY=" + lowest +
                      " cabezaEnY=" + highest +
                      " alturaVisual=" + (highest - lowest) +
                      " huecoSobreElOrigen=" + (lowest - player.position.y));
        }

        // What is under the character.
        ReportRay("desde el origen del player", player.position + Vector3.up * 0.2f);
        ReportRay("desde la cabeza", player.position + Vector3.up * 1.6f);

        // The terrain.
        Terrain terrain = Object.FindFirstObjectByType<Terrain>();
        if (terrain == null)
        {
            Debug.Log("[Diag] no hay Terrain en la escena");
        }
        else
        {
            Bounds local = terrain.terrainData.bounds;
            Vector3 worldMin = terrain.transform.TransformPoint(local.min);
            Vector3 worldMax = terrain.transform.TransformPoint(local.max);
            float surface = terrain.transform.position.y + terrain.SampleHeight(player.position);
            bool inside = player.position.x >= worldMin.x && player.position.x <= worldMax.x &&
                          player.position.z >= worldMin.z && player.position.z <= worldMax.z;

            Debug.Log("[Diag] terrain pos=" + terrain.transform.position +
                      " size(local)=" + local.size +
                      " boundsMundo min=" + worldMin + " max=" + worldMax +
                      " superficieEnElPlayer=" + surface +
                      " playerDentroDelTerreno=" + inside);
        }

        // Every collider close to the player.
        Debug.Log("[Diag] colliders cerca del player:");
        Collider[] colliders = Object.FindObjectsByType<Collider>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        var rows = new List<string>();
        foreach (Collider collider in colliders)
        {
            if (collider == null)
            {
                continue;
            }

            Bounds bounds = collider.bounds;
            float distance = Vector3.Distance(new Vector3(bounds.center.x, player.position.y, bounds.center.z),
                                             new Vector3(player.position.x, player.position.y, player.position.z));
            if (distance > 12f)
            {
                continue;
            }

            rows.Add("    " + collider.name +
                     " layer=" + LayerMask.LayerToName(collider.gameObject.layer) +
                     " tag=" + collider.gameObject.tag +
                     " centro=" + bounds.center +
                     " top=" + bounds.max.y +
                     " distXZ=" + distance.ToString("0.00"));
        }

        rows.Sort();
        foreach (string row in rows)
        {
            Debug.Log(row);
        }

        Debug.Log("[Diag] ===== FIN DEL DIAGNOSTICO =====");
    }

    private static void ReportRay(string label, Vector3 origin)
    {
        if (Physics.Raycast(origin, Vector3.down, out RaycastHit hit, 60f,
                             Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
        {
            Debug.Log("[Diag] rayo " + label + " -> " + hit.collider.name +
                      " layer=" + LayerMask.LayerToName(hit.collider.gameObject.layer) +
                      " tag=" + hit.collider.gameObject.tag +
                      " puntoImpacto=" + hit.point +
                      " distancia=" + hit.distance.ToString("0.000") +
                      " normal=" + hit.normal);
        }
        else
        {
            Debug.Log("[Diag] rayo " + label + " -> NADA en 60 m");
        }
    }
}
