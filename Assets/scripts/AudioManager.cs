using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    public AudioSource ambientSource;
    public AudioSource sfxSource;

    public AudioClip socketSound;
    public AudioClip checkoutSound;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    public void PlaySocketSound()
    {
        sfxSource.PlayOneShot(socketSound);
    }

    public void PlayCheckoutSound()
    {
        sfxSource.PlayOneShot(checkoutSound);
    }
}
