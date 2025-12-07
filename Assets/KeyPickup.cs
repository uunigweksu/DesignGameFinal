using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public AudioClip pickupSound;   

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            AudioSource playerAudio = other.GetComponent<AudioSource>();
            if (playerAudio != null && pickupSound != null)
            {
                playerAudio.PlayOneShot(pickupSound);
            }

            KeyCounter.instance.AddKey();

            Destroy(gameObject);
        }
    }
}
