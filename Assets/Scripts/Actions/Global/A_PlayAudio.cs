using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class A_PlayAudio : MonoBehaviour
{
    [Tooltip("Audio player")]
    private AudioSource audSource;

    [Tooltip("Audio clip to play")]
    public AudioClip audClip;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Grab the audio source component
        audSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// Play the assigned audio clip
    /// </summary>
    public void PlaySound()
    {
        audSource.PlayOneShot(audClip); //
    }
}
