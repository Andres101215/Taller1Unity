using UnityEngine;

/// <summary>
/// A collectible crystal. Detects the player through its trigger and reports
/// it to the GameManager. The crystal hides itself once collected.
/// </summary>
[RequireComponent(typeof(Collider))]
public class Collectible : MonoBehaviour
{
    /// <summary>
    /// True once this crystal has been counted. The guard is required: the
    /// enter and the stay callbacks are both raised for the same overlap in the
    /// same physics step, and deactivating the object does not cancel the
    /// callback that is already queued. Without the guard the crystal is worth
    /// two points and the HUD shows more crystals than the level contains.
    /// </summary>
    private bool collected;

    void OnTriggerEnter(Collider other)
    {
        TryCollect(other);
    }

    /// <summary>
    /// The pickup is also checked while the overlap lasts. The enter event is
    /// raised once, and it can be swallowed when it happens during the Intro
    /// state (the game has not started yet), leaving the crystal uncollectable
    /// for the rest of the run.
    /// </summary>
    void OnTriggerStay(Collider other)
    {
        TryCollect(other);
    }

    void TryCollect(Collider other)
    {
        if (collected || other == null || !TagUtil.HasTagInHierarchy(other.transform, "Jugador"))
        {
            return;
        }

        GameManager game = GameManager.Instance;
        if (game == null || !game.IsPlaying)
        {
            return;
        }

        collected = true;

        game.CollectCrystal();
        AudioDirector.Instance?.PlayPickup();

        gameObject.SetActive(false);
    }
}
