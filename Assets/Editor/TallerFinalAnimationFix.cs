using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Repairs the locomotion animation of the player.
///
/// The Mixamo source FBXs were imported with Rig > Copy From Other Avatar and
/// no avatar assigned, so Unity imported their clips as GENERIC clips. A
/// generic clip animates transform paths, and the humanoid avatar already owns
/// those transforms, so Unity discards every curve: the character keeps the
/// bind pose no matter what the Animator does. The Idle clip was the only one
/// imported as a proper humanoid clip, and it ended up inside the blend tree
/// while the Idle state itself had no motion at all.
///
/// This script:
///   1. reimports the walk, run and jump FBXs as humanoids (Create From This
///      Model) with the take names and frame ranges Unity detected,
///   2. extracts the resulting humanoid clips into the team's .anim files,
///   3. rewires the Animator Controller so the Idle and Jump states have a
///      motion and the blend tree only holds humanoid clips.
///
/// Run headless:
///   Unity.exe -batchmode -nographics -quit -projectPath &lt;repo&gt; \
///             -executeMethod TallerFinalAnimationFix.Run -logFile &lt;log&gt;
/// </summary>
public static class TallerFinalAnimationFix
{
    private const string ControllerPath = "Assets/Animations/Player.controller";
    private const string AnimFolder = "Assets/Animations";

    private struct Source
    {
        public string Fbx;
        public string ClipName;
        public bool Loop;
    }

    private static readonly Source[] Sources =
    {
        new Source { Fbx = "Assets/Animations/Untitled@Walking.fbx", ClipName = "Walk", Loop = true },
        new Source { Fbx = "Assets/Animations/Untitled@Fast Run.fbx", ClipName = "Run", Loop = true },
        new Source { Fbx = "Assets/Animations/Untitled@Jump.fbx", ClipName = "Jump", Loop = false },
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
            Debug.LogError("[AnimationFix] EXCEPTION: " + exception);
            exitCode = 1;
        }

        EditorApplication.Exit(exitCode);
    }

    private static int Execute()
    {
        int problems = 0;
        var clips = new Dictionary<string, AnimationClip>();

        foreach (Source source in Sources)
        {
            AnimationClip imported = ReimportAsHumanoid(source);
            if (imported == null)
            {
                problems++;
                continue;
            }

            if (!imported.isHumanMotion)
            {
                Debug.LogError("[AnimationFix] " + source.ClipName + " sigue siendo un clip generico");
                problems++;
                continue;
            }

            AnimationClip saved = SaveAsClip(imported, source.ClipName);
            if (saved == null || !saved.isHumanMotion)
            {
                Debug.LogError("[AnimationFix] no se pudo guardar el clip humanoide " + source.ClipName);
                problems++;
                continue;
            }

            clips[source.ClipName] = saved;
            Debug.Log("[AnimationFix] " + source.ClipName + " <- " + source.Fbx + " humanoid=" + saved.isHumanMotion);
        }

        AnimationClip idle = AssetDatabase.LoadAssetAtPath<AnimationClip>(AnimFolder + "/Idle.anim");
        if (idle == null || !idle.isHumanMotion)
        {
            Debug.LogError("[AnimationFix] Idle.anim no es un clip humanoide");
            problems++;
        }
        else
        {
            clips["Idle"] = idle;
        }

        if (problems == 0)
        {
            problems += FixController(clips);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[AnimationFix] DONE problems=" + problems);
        return problems == 0 ? 0 : 1;
    }

    /// <summary>
    /// Imports the FBX as a humanoid with its own avatar and returns the
    /// imported clip.
    /// </summary>
    private static AnimationClip ReimportAsHumanoid(Source source)
    {
        ModelImporter importer = AssetImporter.GetAtPath(source.Fbx) as ModelImporter;
        if (importer == null)
        {
            Debug.LogError("[AnimationFix] no se encontro el importer de " + source.Fbx);
            return null;
        }

        // Pass 1: give the model its own avatar. While the importer was set to
        // "Copy From Other Avatar" without an avatar assigned, Unity imported
        // the model with no animation clip at all.
        importer.animationType = ModelImporterAnimationType.Human;
        importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
        importer.SaveAndReimport();

        Object[] afterAvatar = AssetDatabase.LoadAllAssetsAtPath(source.Fbx);
        AnimationClip existing = afterAvatar.OfType<AnimationClip>().FirstOrDefault();
        if (existing == null)
        {
            Debug.LogError("[AnimationFix] " + source.Fbx + " sigue sin importar ningun clip tras darle avatar");
            return null;
        }

        string takeName = existing.name;
        int lastFrame = Mathf.Max(1, Mathf.RoundToInt(existing.length * existing.frameRate));

        // Pass 2: name the clip after the team contract and make it loop.
        importer.clipAnimations = new[]
        {
            new ModelImporterClipAnimation
            {
                name = source.ClipName,
                takeName = takeName,
                firstFrame = 0,
                lastFrame = lastFrame,
                loop = source.Loop,
                loopTime = source.Loop,
                wrapMode = existing.wrapMode,
            }
        };
        importer.SaveAndReimport();

        Object[] assets = AssetDatabase.LoadAllAssetsAtPath(source.Fbx);
        AnimationClip imported = assets.OfType<AnimationClip>()
            .FirstOrDefault(candidate => candidate.name == source.ClipName);

        if (imported == null)
        {
            imported = assets.OfType<AnimationClip>().FirstOrDefault();
        }

        if (imported != null)
        {
            Debug.Log("[AnimationFix] " + source.Fbx + " take='" + takeName + "' frames=0-" + lastFrame +
                      " clip='" + imported.name + "' humanoid=" + imported.isHumanMotion +
                      " length=" + imported.length);
        }

        return imported;
    }

    /// <summary>
    /// Writes the clip as a standalone .anim with the team's file name.
    /// </summary>
    private static AnimationClip SaveAsClip(AnimationClip clip, string name)
    {
        string path = AnimFolder + "/" + name + ".anim";
        AssetDatabase.DeleteAsset(path);

        AnimationClip copy = Object.Instantiate(clip);
        copy.name = name;
        AssetDatabase.CreateAsset(copy, path);
        AssetDatabase.ImportAsset(path);

        return AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
    }

    private static int FixController(Dictionary<string, AnimationClip> clips)
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            Debug.LogError("[AnimationFix] no se encontro " + ControllerPath);
            return 1;
        }

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState idle = null;
        AnimatorState locomotion = null;
        AnimatorState jump = null;

        foreach (ChildAnimatorState child in machine.states)
        {
            if (child.state == null)
            {
                continue;
            }

            if (child.state.name == "Idle") idle = child.state;
            if (child.state.name == "Locomotion") locomotion = child.state;
            if (child.state.name == "Jump") jump = child.state;
        }

        int problems = 0;

        if (idle == null || locomotion == null || jump == null)
        {
            Debug.LogError("[AnimationFix] el controller no tiene los estados Idle/Locomotion/Jump");
            return 1;
        }

        idle.motion = clips["Idle"];
        jump.motion = clips["Jump"];

        BlendTree blend = locomotion.motion as BlendTree;
        if (blend == null)
        {
            Debug.LogError("[AnimationFix] el estado Locomotion no tiene un BlendTree");
            return 1;
        }

        ChildMotion[] children = blend.children;
        for (int i = 0; i < children.Length; i++)
        {
            float threshold = children[i].threshold;
            string wanted = threshold <= 0f ? "Idle" : (threshold < 1f ? "Walk" : "Run");

            if (!clips.ContainsKey(wanted))
            {
                continue;
            }

            children[i].motion = clips[wanted];
        }

        blend.children = children;
        EditorUtility.SetDirty(controller);

        Debug.Log("[AnimationFix] controller reescrito:");
        Debug.Log("[AnimationFix]   Idle motion=" + Describe(idle.motion));
        Debug.Log("[AnimationFix]   Locomotion motion=" + Describe(locomotion.motion));
        Debug.Log("[AnimationFix]   Jump motion=" + Describe(jump.motion));

        BlendTree verify = locomotion.motion as BlendTree;
        if (verify != null)
        {
            foreach (ChildMotion child in verify.children)
            {
                Debug.Log("[AnimationFix]   blend child thr=" + child.threshold + " motion=" + Describe(child.motion));
            }
        }

        if (idle.motion == null || jump.motion == null)
        {
            problems++;
        }

        return problems;
    }

    private static string Describe(Object motion)
    {
        AnimationClip clip = motion as AnimationClip;
        if (clip == null)
        {
            return motion == null ? "<null>" : motion.name;
        }

        return clip.name + " (humanoid=" + clip.isHumanMotion + ")";
    }
}
