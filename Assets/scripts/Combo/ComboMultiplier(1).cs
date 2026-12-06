using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Tracks quick-succession slices, raises a score multiplier, shows a popup at the slice
/// position, and drains the multiplier back down over a configurable time.
///
/// Put one on an empty GameObject in your gameplay scene.
/// </summary>
public class ComboMultiplier : MonoBehaviour
{
    public static ComboMultiplier Instance { get; private set; }

    [Header("Combo rules")]
    [Tooltip("Max seconds between slices for the combo to keep building.")]
    [SerializeField, Min(0.05f)] private float comboWindow = 1.0f;

    [Tooltip("Extra slices needed for each multiplier level. The first slice is always x1. " +
             "1 = 2nd slice gives x2, 3rd gives x3. 2 = 3rd slice gives x2, 5th gives x3.")]
    [SerializeField, Min(1)] private int slicesPerLevel = 1;

    [SerializeField, Min(1)] private int maxMultiplier = 10;

    [Header("Depletion")]
    [Tooltip("Seconds taken to lose ONE multiplier level once the combo window has run out. " +
             "0 = lose the whole multiplier instantly.")]
    [SerializeField, Min(0f)] private float depleteTimePerLevel = 0.75f;

    [Header("Popup")]
    [SerializeField] private MultiplierPopup popupPrefab;

    [Tooltip("Base seconds the popup stays on screen.")]
    [SerializeField, Min(0.1f)] private float popupDuration = 0.8f;

    [Tooltip("Extra seconds added to the popup per multiplier level above the minimum.")]
    [SerializeField, Min(0f)] private float popupDurationPerLevel = 0.05f;

    [Tooltip("Random +/- seconds added to each popup so they don't all feel identical.")]
    [SerializeField, Min(0f)] private float popupDurationJitter = 0f;

    [Tooltip("Popups only show once the multiplier is at least this high.")]
    [SerializeField, Min(2)] private int minMultiplierForPopup = 2;

    [Tooltip("On: popup on every slice while the combo is active. Off: only when the multiplier goes up.")]
    [SerializeField] private bool popupOnEverySlice = true;

    [SerializeField, Min(0)] private int poolPrewarm = 6;

    // ---- Events (hook up a HUD bar / text to these) ----
    /// <summary>Fired when the multiplier value changes (new multiplier).</summary>
    public event Action<int> MultiplierChanged;
    /// <summary>Fired every frame while a combo is active. 1 = full, 0 = about to drop a level.</summary>
    public event Action<float> TimerChanged;

    // ---- Runtime-tweakable settings ----
    public float ComboWindow { get => comboWindow; set => comboWindow = Mathf.Max(0.05f, value); }
    public float DepleteTimePerLevel { get => depleteTimePerLevel; set => depleteTimePerLevel = Mathf.Max(0f, value); }
    public float PopupDuration { get => popupDuration; set => popupDuration = Mathf.Max(0.1f, value); }
    public int MaxMultiplier { get => maxMultiplier; set => maxMultiplier = Mathf.Max(1, value); }

    public int Multiplier { get; private set; } = 1;
    public int Streak { get; private set; }

    private float timeSinceSlice;
    private float depleteProgress;
    private readonly Stack<MultiplierPopup> pool = new Stack<MultiplierPopup>();

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;

        if (popupPrefab == null) return;
        for (int i = 0; i < poolPrewarm; i++)
        {
            var p = Instantiate(popupPrefab, transform);
            p.gameObject.SetActive(false);
            pool.Push(p);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Update()
    {
        if (Streak == 0) return;

        timeSinceSlice += Time.deltaTime;

        // Phase 1: inside the combo window, the multiplier is safe.
        if (timeSinceSlice <= comboWindow)
        {
            TimerChanged?.Invoke(1f - timeSinceSlice / comboWindow);
            return;
        }

        // Phase 2: window expired, drain one level at a time.
        if (Multiplier <= 1 || depleteTimePerLevel <= 0f)
        {
            ResetCombo();
            return;
        }

        depleteProgress += Time.deltaTime;
        TimerChanged?.Invoke(1f - Mathf.Clamp01(depleteProgress / depleteTimePerLevel));

        if (depleteProgress >= depleteTimePerLevel)
        {
            depleteProgress -= depleteTimePerLevel;
            SetMultiplier(Multiplier - 1);
            // Keep the streak consistent with the new level so rebuilding feels fair.
            Streak = 1 + (Multiplier - 1) * slicesPerLevel;
            if (Multiplier <= 1) ResetCombo();
        }
    }

    /// <summary>
    /// Call whenever a fruit is sliced. Returns the multiplier to apply to that fruit's score.
    /// </summary>
    public int RegisterSlice(Vector3 worldPosition)
    {
        // Slicing again during the drain phase refills the timer; streak resumes from the current level.
        Streak = Mathf.Min(Streak + 1, 1 + (maxMultiplier - 1) * slicesPerLevel);
        timeSinceSlice = 0f;
        depleteProgress = 0f;

        int previous = Multiplier;
        // Streak 1 = x1 (first slice never gets a bonus), then +1x every slicesPerLevel slices.
        SetMultiplier(Mathf.Min(maxMultiplier, 1 + (Streak - 1) / slicesPerLevel));

        bool shouldPopup = Multiplier >= minMultiplierForPopup &&
                           (popupOnEverySlice || Multiplier > previous);
        if (shouldPopup) ShowPopup(worldPosition);

        return Multiplier;
    }

    /// <summary>Call when a bomb is hit or a fruit is missed, if you want that to break the combo.</summary>
    public void ResetCombo()
    {
        Streak = 0;
        timeSinceSlice = 0f;
        depleteProgress = 0f;
        SetMultiplier(1);
        TimerChanged?.Invoke(0f);
    }

    private void SetMultiplier(int value)
    {
        if (value == Multiplier) return;
        Multiplier = value;
        MultiplierChanged?.Invoke(Multiplier);
    }

    private void ShowPopup(Vector3 worldPosition)
    {
        if (popupPrefab == null) return;

        float duration = popupDuration
                       + popupDurationPerLevel * (Multiplier - minMultiplierForPopup)
                       + UnityEngine.Random.Range(-popupDurationJitter, popupDurationJitter);
        duration = Mathf.Max(0.1f, duration);

        float intensity = maxMultiplier > minMultiplierForPopup
            ? Mathf.InverseLerp(minMultiplierForPopup, maxMultiplier, Multiplier)
            : 1f;

        MultiplierPopup popup = pool.Count > 0 ? pool.Pop() : Instantiate(popupPrefab, transform);
        popup.Play(worldPosition, Multiplier, duration, intensity, ReturnToPool);
    }

    private void ReturnToPool(MultiplierPopup popup)
    {
        popup.gameObject.SetActive(false);
        pool.Push(popup);
    }
}
