using System.Collections;
using UnityEngine;

public class QuitButton : MonoBehaviour
{
    public GameObject whole;
    public GameObject sliced;

    [Header("Quit")]
    [Tooltip("Seconds after the slice before the game closes.")]
    public float quitDelay = 1f;

    private Rigidbody fruitRigidbody;
    private Collider fruitCollider;
    private bool hasBeenSliced;
    
    [Header("Audio")]
    public AudioClip[] sliceSounds;
    [Range(0f, 1f)] public float sliceVolume = 1f;

    private void Awake()
    {
        fruitRigidbody = GetComponent<Rigidbody>();
        fruitCollider = GetComponent<Collider>();
    }
    
    private void PlaySliceSound()
    {
        if (sliceSounds == null || sliceSounds.Length == 0) return;

        AudioClip clip = sliceSounds[UnityEngine.Random.Range(0, sliceSounds.Length)];
        Vector3 pos = Camera.main != null ? Camera.main.transform.position : transform.position;
        AudioSource.PlayClipAtPoint(clip, pos, sliceVolume);
    }
    
    private void Slice(Vector3 direction, Vector3 position, float force)
    {
        if (hasBeenSliced) return;
        hasBeenSliced = true;

        whole.SetActive(false);
        sliced.SetActive(true);
        
        PlaySliceSound();

        fruitCollider.enabled = false;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        sliced.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Rigidbody[] slices = sliced.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody slice in slices)
        {
            if (fruitRigidbody != null)
                slice.linearVelocity = fruitRigidbody.linearVelocity;

            slice.AddForceAtPosition(direction * force, position, ForceMode.Impulse);
        }

        StartCoroutine(QuitAfterDelay());
    }
    
    

    private IEnumerator QuitAfterDelay()
    {
        
        // Realtime, so it still works if Time.timeScale is 0.
        yield return new WaitForSecondsRealtime(quitDelay);

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;   // Application.Quit() does nothing in the editor
#else
        Application.Quit();
#endif
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Blade blade = other.GetComponent<Blade>();
            Slice(blade.direction, blade.transform.position, blade.sliceForce);
        }
    }
}
