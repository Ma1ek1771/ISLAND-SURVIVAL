
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class BeachAmbientSound : MonoBehaviour
{
    [Header("Beach Audio")]
    public AudioClip waveSound;
    [Range(0f, 1f)]
    public float volume = 0.5f;

    private AudioSource audioSource;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();

        if (waveSound == null)
        {
            Debug.LogWarning("Beach wave sound is not assigned!");
            return;
        }

        audioSource.clip = waveSound;
        audioSource.volume = volume;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
        audioSource.Play();
    }
}
