
using UnityEngine;

public class ButtonHoverSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip hoverSound;

    private void Start()
    {
        audioSource.Stop();
    }

    public void PlayHoverSound()
    {
        if (audioSource != null && hoverSound != null)
        {
            audioSource.PlayOneShot(hoverSound);
        }
    }
}
