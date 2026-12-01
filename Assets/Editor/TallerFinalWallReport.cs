using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Read-only report used to verify the wall bases before/after the level fix.</summary>
public static class TallerFinalWallReport
{
    private const string ScenePath = "Assets/Scenes/MainScene.unity";

    [MenuItem("Taller Final/15. Reporte de bases de muros")]
    public static void Run()
    {
        Report();
    }

    public static void Batch()
    {
        try
        {
            Report();
        }
        catch (System.Exception exception)
        {
            Debug.LogError("[WallReport] EXCEPTION: " + exception);
        }

        EditorApplication.Exit(0);
    }

    private static void Report()
    {
        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        Collider[] colliders = Object.FindObjectsByType<Collider>(FindObjectsSortMode.None);
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("[WallReport] muros encontrados:");

        foreach (Collider collider in colliders)
        {
            if (collider == null || !collider.CompareTag("Muro"))
            {
                continue;
            }

            string name = collider.gameObject.name;
            bool isWall = name.StartsWith("Cube") || name == "Entrada" || name == "Salida";
            if (!isWall)
            {
                continue;
            }

            Bounds bounds = collider.bounds;
            sb.AppendLine(name +
                          " | padre=" + (collider.transform.parent != null ? collider.transform.parent.name : "-") +
                          " | minY=" + bounds.min.y.ToString("F3") +
                          " | size=" + bounds.size.ToString("F3") +
                          " | go=" + GetPath(collider.transform));
        }

        Debug.Log(sb.ToString());
    }

    private static string GetPath(Transform transform)
    {
        string path = transform.name;
        while (transform.parent != null)
        {
            transform = transform.parent;
            path = transform.name + "/" + path;
        }

        return path;
    }
}
