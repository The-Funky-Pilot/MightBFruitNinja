using UnityEngine;

public class Bomb : MonoBehaviour
{
    
    [Header("Audio")]
    public AudioClip[] exploisonSounds;
    [Range(0f, 1f)] public float explosionVolume = 1f;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            FindFirstObjectByType<GameManager>().explode();
            
            AudioClip clip = exploisonSounds[UnityEngine.Random.Range(0, exploisonSounds.Length)];
            Vector3 pos = Camera.main != null ? Camera.main.transform.position : transform.position;
            AudioSource.PlayClipAtPoint(clip, pos, explosionVolume);
        }
    }
}
