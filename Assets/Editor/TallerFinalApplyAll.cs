using UnityEditor;
using UnityEngine;

/// <summary>
/// One-click entry point for the remaining fixes. Run it from
/// Taller Final > 14. Aplicar correcciones pendientes, or headless with
/// -executeMethod TallerFinalApplyAll.Batch after closing the editor.
///
/// It only touches the Animator Controller, the GameHUD prefab and MainScene;
/// the audio clips are assigned by filename when they exist.
/// </summary>
public static class TallerFinalApplyAll
{
    [MenuItem("Taller Final/14. Aplicar correcciones pendientes")]
    public static void Run()
    {
        bool ok = Apply();
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log(ok
            ? "[ApplyAll] correcciones aplicadas correctamente."
            : "[ApplyAll] termino con errores; revisar la consola.");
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
            Debug.LogError("[ApplyAll] EXCEPTION: " + exception);
            exitCode = 1;
        }

        EditorApplication.Exit(exitCode);
    }

    private static bool Apply()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("[ApplyAll] salir de Play Mode antes de aplicar los cambios.");
            return false;
        }

        bool ok = true;

        TallerFinalJumpFix.Run();
        ok &= System.IO.File.Exists("Assets/Animations/Player.controller") &&
              AssetDatabase.LoadAssetAtPath<UnityEditor.Animations.AnimatorController>(
                  "Assets/Animations/Player.controller") != null;

        TallerFinalHUDMessageFix.Run();
        ok &= AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/UI/GameHUD.prefab") != null;

        TallerFinalLevelFix.Run();
        TallerFinalAudioFix.Run();

        return ok;
    }
}
