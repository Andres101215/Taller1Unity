using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Creates the AudioDirector in MainScene, adds its two AudioSources and
/// assigns the clips found in Assets/Audio. Missing clips are reported, not
/// invented: the script is safe to run before the audio files are placed.
///
/// Headless:
///   Unity.exe -batchmode -nographics -quit -projectPath &lt;repo&gt; \
///             -executeMethod TallerFinalAudioFix.Batch
/// </summary>
public static class TallerFinalAudioFix
{
    private const string ScenePath = "Assets/Scenes/MainScene.unity";
    private const string MusicFolder = "Assets/Audio/Music";
    private const string SfxFolder = "Assets/Audio/SFX";

    [MenuItem("Taller Final/12. Crear AudioDirector y asignar clips")]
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
            Debug.LogError("[AudioFix] EXCEPTION: " + exception);
            exitCode = 1;
        }

        EditorApplication.Exit(exitCode);
    }

    private static bool Apply()
    {
        EnsureFolder("Assets/Audio");
        EnsureFolder(MusicFolder);
        EnsureFolder(SfxFolder);

        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            Debug.LogWarning("[AudioFix] el usuario cancelo el guardado de la escena.");
            return false;
        }

        EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        AudioDirector director = Object.FindFirstObjectByType<AudioDirector>();
        if (director == null)
        {
            GameObject go = new GameObject("AudioDirector");
            director = go.AddComponent<AudioDirector>();
            Undo.RegisterCreatedObjectUndo(go, "Create AudioDirector");
        }

        AudioSource music = director.musicSource;
        if (music == null)
        {
            music = director.gameObject.AddComponent<AudioSource>();
        }

        AudioSource effects = director.effectsSource;
        if (effects == null)
        {
            effects = director.gameObject.AddComponent<AudioSource>();
        }

        music.playOnAwake = false;
        music.loop = true;
        music.spatialBlend = 0f;
        music.volume = 0.35f;

        effects.playOnAwake = false;
        effects.loop = false;
        effects.spatialBlend = 0f;
        effects.volume = 0.85f;

        director.musicSource = music;
        director.effectsSource = effects;

        director.ambientClip = FindClip(MusicFolder, out string ambientPath,
            "ambient_bosque", "ambient", "ambiente", "bosque", "forest", "music", "musica");

        director.pickupClip = FindClip(SfxFolder, out string pickupPath,
            "pickup", "pick", "recog", "collect", "cristal");

        director.goalClip = FindClip(SfxFolder, out string goalPath,
            "goal", "meta", "win", "victoria", "victory");

        director.jumpClip = FindClip(SfxFolder, out string jumpPath,
            "jump", "salto");

        director.impactClip = FindClip(SfxFolder, out string impactPath,
            "impact", "golpe", "choque", "hit");

        director.lockedClip = FindClip(SfxFolder, out string lockedPath,
            "locked", "lock", "sellado", "cerrado", "portal");

        EditorUtility.SetDirty(director);
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

        LogAssignment("ambiente", ambientPath);
        LogAssignment("pickup", pickupPath);
        LogAssignment("meta", goalPath);
        LogAssignment("salto", jumpPath);
        LogAssignment("impacto", impactPath);
        LogAssignment("portal sellado", lockedPath);

        Debug.Log("[AudioFix] AudioDirector listo en MainScene.");
        return true;
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
        {
            return;
        }

        string parent = System.IO.Path.GetDirectoryName(path).Replace('\\', '/');
        string name = System.IO.Path.GetFileName(path);
        AssetDatabase.CreateFolder(parent, name);
    }

    private static AudioClip FindClip(string folder, out string chosenPath, params string[] tokens)
    {
        chosenPath = null;
        string[] guids = AssetDatabase.FindAssets("t:AudioClip", new[] { folder });

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            string fileName = System.IO.Path.GetFileNameWithoutExtension(path).ToLowerInvariant();

            foreach (string token in tokens)
            {
                if (fileName.Contains(token))
                {
                    chosenPath = path;
                    return AssetDatabase.LoadAssetAtPath<AudioClip>(path);
                }
            }
        }

        return null;
    }

    private static void LogAssignment(string label, string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            Debug.LogWarning("[AudioFix] " + label + ": NO se encontro clip.");
            return;
        }

        Debug.Log("[AudioFix] " + label + ": " + path);
    }
}
