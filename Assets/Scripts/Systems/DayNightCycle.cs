
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Time Settings")]
    public float dayDuration = 600f;
    [Range(0f, 1f)]
    public float timeOfDay = 0.25f;

    [Header("Lighting")]
    public Light sun;
    public Gradient sunColor;
    public AnimationCurve sunIntensity;

    public int currentDay = 1;

    private void Update()
    {
        if (dayDuration <= 0)
            return;

        timeOfDay += Time.deltaTime / dayDuration;

        if (timeOfDay >= 1f)
        {
            timeOfDay = 0f;
            currentDay++;
        }

        UpdateLighting();
    }

    private void UpdateLighting()
    {
        if (sun == null)
            return;

        float sunAngle = timeOfDay * 360f - 90f;

        sun.transform.rotation = Quaternion.Euler(
            sunAngle,
            170f,
            0f
        );

        sun.color = sunColor.Evaluate(timeOfDay);
        sun.intensity = sunIntensity.Evaluate(timeOfDay);
    }
}
