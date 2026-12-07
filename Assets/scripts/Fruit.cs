using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class Fruit : MonoBehaviour
{
    public GameObject whole;
    public GameObject sliced;

    private Rigidbody fruitRigidbody;
    private Collider fruitCollider;
    
    [Header("Audio")]
    public AudioClip[] sliceSounds;
    [Range(0f, 1f)] public float sliceVolume = 1f;
    
    [Header("Particles")]
    public ParticleSystem sliceParticles;          // prefab
    public Color particleColor = Color.white;      // set per fruit
    public float baseParticleScale = 1f;
    public float scalePerMultiplier = 0.25f;       // extra size per multiplier step
    public float maxParticleScale = 3f;            // cap so it doesn't get silly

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
    
    private void SpawnParticles(Vector3 direction, int multiplier)
    {
        if (sliceParticles == null) return;

        ParticleSystem ps = Instantiate(sliceParticles, transform.position, Quaternion.identity);

        // Scale based on multiplier (multiplier 1 = base size)
        float scale = baseParticleScale + (multiplier - 1) * scalePerMultiplier;
        scale = Mathf.Min(scale, maxParticleScale);
        ps.transform.localScale = Vector3.one * scale;

        // Optional: tint to match the fruit
        var main = ps.main;
        main.startColor = particleColor;

        // Optional: spray along the blade direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        ps.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        ps.Play();
        
        Destroy(ps.gameObject, main.duration + main.startLifetime.constantMax);
    }
    
    private void Slice(Vector3 direction, Vector3 position, float force)
    {
        int multiplier = FindFirstObjectByType<GameManager>().increaseScore(transform.position);

        whole.SetActive(false);
        sliced.SetActive(true);

        fruitCollider.enabled = false;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        sliced.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Rigidbody[] slices = sliced.GetComponentsInChildren<Rigidbody>();
        foreach (Rigidbody slice in slices)
        {
            slice.linearVelocity = fruitRigidbody.linearVelocity;
            slice.AddForceAtPosition(direction * force, position, ForceMode.Impulse);
        }

        SpawnParticles(direction, multiplier);
        PlaySliceSound();
    }

   /* private void Slice(Vector3 direction, Vector3 position, float force)
    {

        FindFirstObjectByType<GameManager>().increaseScore(transform.position);

        whole.SetActive(false);
        sliced.SetActive(true);

        fruitCollider.enabled = false;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        sliced.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Rigidbody[] slices = sliced.GetComponentsInChildren<Rigidbody>();
        


        foreach (Rigidbody slice in slices)
        {
            slice.linearVelocity = fruitRigidbody.linearVelocity;
            slice.AddForceAtPosition(direction * force, position, ForceMode.Impulse);
        }
        
        SpawnParticles(direction, multiplier);
        PlaySliceSound();
    }
*/
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Blade blade = other.GetComponent<Blade>();
            Slice(blade.direction, blade.transform.position, blade.sliceForce);
        }
    }
}
