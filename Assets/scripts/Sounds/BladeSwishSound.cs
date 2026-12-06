using UnityEngine;

/// <summary>
/// Plays a looping swish on the knife that gets louder (and slightly higher pitched)
/// the faster the knife moves. Silent when the knife is still.
/// Put it on the same object as Blade. Assign a looping swoosh clip to the AudioSource.
/// </summary>
[RequireComponent(typeof(AudioSource))]
public class BladeSwishSound : MonoBehaviour
{
    [Header("Speed range (world units per second)")]
    [Tooltip("At or below this speed the swish is silent.")]
    public float minSpeed = 2f;
    [Tooltip("At or above this speed the swish is at full volume.")]
    public float maxSpeed = 25f;

    [Header("Volume")]
    [Range(0f, 1f)] public float maxVolume = 0.8f;
    [Tooltip("Seconds to fade up when you speed up.")]
    public float riseTime = 0.04f;
    [Tooltip("Seconds to fade out when you slow down.")]
    public float fallTime = 0.12f;
    [Tooltip("1 = volume rises evenly with speed. Higher = quiet at low speeds, much louder at high speeds.")]
    [Range(1f, 3f)] public float curve = 1.6f;

    [Header("Pitch")]
    public float minPitch = 0.9f;
    public float maxPitch = 1.3f;

    [Header("Debug")]
    [Tooltip("Prints the knife's speed so you can tune Min Speed and Max Speed.")]
    public bool logSpeed = false;

    private AudioSource source;
    private Vector3 lastPosition;
    private bool hasLastPosition;
    private float smoothedSpeed;
    private float volumeVelocity;
    private float logTimer;

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;   // 2D sound, so the volume doesn't depend on camera distance
        source.volume = 0f;
    }

    private void OnEnable()
    {
        hasLastPosition = false;
        if (source != null && source.clip != null && !source.isPlaying)
            source.Play();
    }

    // LateUpdate, so it runs after Blade has moved the knife this frame.
    private void LateUpdate()
    {
        // Unscaled time so slow-motion effects don't change the swish.
        float dt = Mathf.Max(Time.unscaledDeltaTime, 0.0001f);

        // Skip the first frame: the knife jumps to the mouse position and would make a loud blip.
        if (!hasLastPosition)
        {
            lastPosition = transform.position;
            hasLastPosition = true;
            return;
        }

        float rawSpeed = (transform.position - lastPosition).magnitude / dt;
        lastPosition = transform.position;

        // Smooth out mouse jitter.
        smoothedSpeed = Mathf.Lerp(smoothedSpeed, rawSpeed, 1f - Mathf.Exp(-dt / 0.05f));

        float t = Mathf.InverseLerp(minSpeed, maxSpeed, smoothedSpeed);
        float shaped = Mathf.Pow(t, curve);

        float targetVolume = shaped * maxVolume;
        float smoothTime = targetVolume > source.volume ? riseTime : fallTime;
        source.volume = Mathf.SmoothDamp(source.volume, targetVolume, ref volumeVelocity,
                                         smoothTime, Mathf.Infinity, dt);
        source.pitch = Mathf.Lerp(minPitch, maxPitch, shaped);

        if (logSpeed)
        {
            logTimer += dt;
            if (logTimer >= 0.25f)
            {
                logTimer = 0f;
                Debug.Log("Knife speed: " + smoothedSpeed.ToString("F1"));
            }
        }
    }
}
