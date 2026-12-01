using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Adds the missing AnyState -> Jump transition. The original controller only
/// allowed Locomotion -> Jump, so jumping while standing still played no
/// animation and left the trigger queued for the next movement.
///
/// Run headless:
///   Unity.exe -batchmode -nographics -quit -projectPath &lt;repo&gt; \
///             -executeMethod TallerFinalJumpFix.Batch
/// </summary>
public static class TallerFinalJumpFix
{
    private const string ControllerPath = "Assets/Animations/Player.controller";

    [MenuItem("Taller Final/10. Corregir salto desde Idle")]
    public static void Run()
    {
        if (Apply())
        {
            TallerFinalSetup.RegenerateDiagram();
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
            Debug.LogError("[JumpFix] EXCEPTION: " + exception);
            exitCode = 1;
        }

        EditorApplication.Exit(exitCode);
    }

    private static bool Apply()
    {
        AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(ControllerPath);
        if (controller == null)
        {
            Debug.LogError("[JumpFix] no se encontro " + ControllerPath);
            return false;
        }

        AnimatorStateMachine machine = controller.layers[0].stateMachine;
        AnimatorState jump = null;

        foreach (ChildAnimatorState child in machine.states)
        {
            if (child.state != null && child.state.name == "Jump")
            {
                jump = child.state;
                break;
            }
        }

        if (jump == null)
        {
            Debug.LogError("[JumpFix] el controller no tiene el estado Jump");
            return false;
        }

        foreach (AnimatorStateTransition existing in machine.anyStateTransitions)
        {
            if (existing.destinationState == jump && HasJumpCondition(existing))
            {
                existing.hasExitTime = false;
                existing.duration = 0.1f;
                existing.canTransitionToSelf = false;
                EditorUtility.SetDirty(controller);
                AssetDatabase.SaveAssets();
                Debug.Log("[JumpFix] AnyState -> Jump ya existia; se normalizo.");
                return true;
            }
        }

        AnimatorStateTransition transition = machine.AddAnyStateTransition(jump);
        transition.hasExitTime = false;
        transition.duration = 0.1f;
        transition.canTransitionToSelf = false;
        transition.AddCondition(AnimatorConditionMode.If, 0f, "Jump");

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("[JumpFix] AnyState -> Jump agregada con trigger Jump.");
        return true;
    }

    private static bool HasJumpCondition(AnimatorStateTransition transition)
    {
        foreach (AnimatorCondition condition in transition.conditions)
        {
            if (condition.parameter == "Jump" && condition.mode == AnimatorConditionMode.If)
            {
                return true;
            }
        }

        return false;
    }
}
