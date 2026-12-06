using System;
using TMPro;
using UnityEngine;

/// <summary>
/// The floating "x3" text. Attach to a prefab that has a TextMeshPro (3D, not UI) component.
/// Duration, colour and punch are set by ComboMultiplier each time it is played.
/// </summary>
public class MultiplierPopup : MonoBehaviour
{
    [SerializeField] private TMP_Text label;

    [Header("Motion")]
    [SerializeField] private Vector3 floatOffset = new Vector3(0f, 0.8f, 0f);
    [SerializeField] private AnimationCurve moveCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    [Header("Scale (0-1 over the popup's life)")]
    [SerializeField] private AnimationCurve scaleCurve = new AnimationCurve(
        new Keyframe(0f, 0.4f),
        new Keyframe(0.15f, 1.3f),
        new Keyframe(0.3f, 1f),
        new Keyframe(1f, 1f));

    [Tooltip("Extra scale at the highest multiplier.")]
    [SerializeField, Min(0f)] private float maxIntensityScaleBonus = 0.6f;

    [Header("Fade")]
    [SerializeField] private AnimationCurve alphaCurve = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(0.7f, 1f),
        new Keyframe(1f, 0f));

    [Header("Colour")]
    [SerializeField] private Color lowColor = Color.white;
    [SerializeField] private Color highColor = new Color(1f, 0.55f, 0.1f);

    [Header("Screen clamp")]
    [Tooltip("Keeps the popup on screen when you slice near an edge.")]
    [SerializeField] private bool clampToScreen = true;
    [SerializeField, Range(0f, 0.3f)] private float screenMargin = 0.08f;

    [Tooltip("Use unscaled time so popups still animate during slow-mo effects.")]
    [SerializeField] private bool useUnscaledTime = true;

    private Action<MultiplierPopup> onDone;
    private Vector3 startPos;
    private float duration;
    private float elapsed;
    private float intensityScale;
    private Color baseColor;

    private void Reset()
    {
        label = GetComponentInChildren<TMP_Text>();
    }

    public void Play(Vector3 worldPosition, int multiplier, float lifetime, float intensity01,
                     Action<MultiplierPopup> done)
    {
        onDone = done;
        duration = Mathf.Max(0.01f, lifetime);
        elapsed = 0f;

        startPos = clampToScreen ? ClampToCamera(worldPosition) : worldPosition;
        transform.position = startPos;

        intensityScale = 1f + maxIntensityScaleBonus * Mathf.Clamp01(intensity01);
        baseColor = Color.Lerp(lowColor, highColor, Mathf.Clamp01(intensity01));

        label.text = "x" + multiplier;
        label.color = baseColor;
        transform.localScale = Vector3.one * (scaleCurve.Evaluate(0f) * intensityScale);

        gameObject.SetActive(true);
    }

    private void Update()
    {
        elapsed += useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);

        transform.position = startPos + floatOffset * moveCurve.Evaluate(t);
        transform.localScale = Vector3.one * (scaleCurve.Evaluate(t) * intensityScale);

        Color c = baseColor;
        c.a = alphaCurve.Evaluate(t);
        label.color = c;

        if (t >= 1f) onDone?.Invoke(this);
    }

    private Vector3 ClampToCamera(Vector3 world)
    {
        Camera cam = Camera.main;
        if (cam == null) return world;

        Vector3 vp = cam.WorldToViewportPoint(world);
        vp.x = Mathf.Clamp(vp.x, screenMargin, 1f - screenMargin);
        vp.y = Mathf.Clamp(vp.y, screenMargin, 1f - screenMargin - 0.1f); // extra room for the float-up
        return cam.ViewportToWorldPoint(vp);
    }
}
