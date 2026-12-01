using TMPro;
using UnityEngine;

/// <summary>
/// Heads-up display. Subscribes to the GameManager events instead of polling,
/// so the values on screen always match the game logic.
/// </summary>
public class HUDController : MonoBehaviour
{
    [Header("Text")]
    public TMP_Text scoreText;
    public TMP_Text crystalsText;
    public TMP_Text timeText;

    [Header("Optional")]
    public TMP_Text impactsText;

    [Header("Format")]
    public string scoreFormat = "Puntaje: {0}";
    public string crystalsFormat = "Cristales: {0} / {1}";
    public string timeFormat = "Tiempo: {0}";
    public string impactsFormat = "Impactos: {0}";

    GameManager game;

    void OnEnable()
    {
        TrySubscribe();
    }

    void OnDisable()
    {
        if (game == null)
        {
            return;
        }

        game.OnScoreChanged -= HandleScoreChanged;
        game.OnCrystalCollected -= HandleCrystalCollected;
        game.OnGameFinished -= HandleGameFinished;
        game = null;
    }

    void Update()
    {
        // Script execution order is not guaranteed, so OnEnable can run before
        // the GameManager has executed its Awake and set the Instance. When
        // that happens the HUD would stay frozen at its initial values for the
        // whole session, because the subscription is the only thing that
        // refreshes the score and the crystal counter.
        TrySubscribe();

        if (game == null)
        {
            return;
        }

        if (timeText != null)
        {
            timeText.text = string.Format(timeFormat, FormatTime(game.ElapsedTime));
        }

        if (impactsText != null)
        {
            impactsText.text = string.Format(impactsFormat, game.ImpactCount);
        }
    }

    /// <summary>
    /// Subscribes to the GameManager events as soon as the instance exists.
    /// Safe to call every frame: it does nothing when already subscribed.
    /// </summary>
    void TrySubscribe()
    {
        GameManager instance = GameManager.Instance;
        if (instance == null || instance == game)
        {
            return;
        }

        if (game != null)
        {
            game.OnScoreChanged -= HandleScoreChanged;
            game.OnCrystalCollected -= HandleCrystalCollected;
            game.OnGameFinished -= HandleGameFinished;
        }

        game = instance;
        game.OnScoreChanged += HandleScoreChanged;
        game.OnCrystalCollected += HandleCrystalCollected;
        game.OnGameFinished += HandleGameFinished;

        HandleScoreChanged(game.Score);
        HandleCrystalCollected(game.CrystalsCollected, game.totalCrystals);
    }

    void HandleScoreChanged(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = string.Format(scoreFormat, score);
        }
    }

    void HandleCrystalCollected(int collected, int total)
    {
        if (crystalsText != null)
        {
            crystalsText.text = string.Format(crystalsFormat, collected, total);
        }
    }

    void HandleGameFinished()
    {
        // The HUD stays visible but frozen: the GameManager already stopped
        // accepting score changes.
    }

    public static string FormatTime(float seconds)
    {
        int total = Mathf.Max(0, Mathf.FloorToInt(seconds));
        return $"{total / 60:00}:{total % 60:00}";
    }
}
