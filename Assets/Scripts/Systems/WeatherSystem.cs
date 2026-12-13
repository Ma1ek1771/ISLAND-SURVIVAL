
using UnityEngine;

public class WeatherSystem : MonoBehaviour
{
    public enum WeatherType
    {
        Sunny,
        Cloudy,
        Rainy,
        Foggy,
        Stormy
    }

    [Header("Weather Settings")]
    public WeatherType currentWeather = WeatherType.Sunny;
    public float changeInterval = 180f;

    [Header("Effects")]
    public ParticleSystem rainEffect;
    public ParticleSystem stormEffect;
    public Light sun;

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= changeInterval)
        {
            timer = 0f;
            ChangeWeather();
        }
    }

    public void ChangeWeather()
    {
        currentWeather = (WeatherType)Random.Range(0, 5);
        ApplyWeather();
    }

    private void ApplyWeather()
    {
        if (rainEffect != null)
        {
            if (currentWeather == WeatherType.Rainy ||
                currentWeather == WeatherType.Stormy)
            {
                if (!rainEffect.isPlaying)
                    rainEffect.Play();
            }
            else
            {
                rainEffect.Stop();
            }
        }

        if (stormEffect != null)
        {
            if (currentWeather == WeatherType.Stormy)
            {
                if (!stormEffect.isPlaying)
                    stormEffect.Play();
            }
            else
            {
                stormEffect.Stop();
            }
        }

        if (sun != null)
        {
            sun.intensity = currentWeather == WeatherType.Stormy
                ? 0.3f
                : currentWeather == WeatherType.Cloudy ? 0.6f : 1f;
        }

        RenderSettings.fog = currentWeather == WeatherType.Foggy;

        if (RenderSettings.fog)
        {
            RenderSettings.fogDensity = 0.025f;
        }
    }
}
