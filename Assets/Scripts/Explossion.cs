using UnityEngine;

public class Explossion : MonoBehaviour
{
    public void Explode()
    {
        Destroy(gameObject);
    }

    public void PlayExplosionSound()
    {
        AudioSource audioSource = GetComponent<AudioSource>();
        if (audioSource != null)
        {   
            audioSource.Play();
        }
    }
}
