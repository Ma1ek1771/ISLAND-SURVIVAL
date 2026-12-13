
using UnityEngine;

public class RainController : MonoBehaviour
{
    public ParticleSystem rainParticles;
    public AudioSource rainAudio;

    [Range(0f, 1f)]
    public float rainVolume = 0.6f;

    public void StartRain()
    {
        if (rainParticles != null && !rainParticles.isPlaying)
            rainParticles.Play();

        if (rainAudio != null)
        {
            rainAudio.volume = rainVolume;

            if (!rainAudio.isPlaying)
                rainAudio.Play();
        }
    }

    public void StopRain()
    {
        if (rainParticles != null)
            rainParticles.Stop();

        if (rainAudio != null)
            rainAudio.Stop();
    }
}
