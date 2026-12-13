
using UnityEngine;

public class IslandFogController : MonoBehaviour
{
    public bool fogEnabled = true;
    public Color fogColor = new Color(0.75f, 0.8f, 0.85f);
    public float fogDensity = 0.015f;

    private void Start()
    {
        ApplyFog();
    }

    public void ApplyFog()
    {
        RenderSettings.fog = fogEnabled;
        RenderSettings.fogMode = FogMode.Exponential;

        RenderSettings.fogColor = fogColor;
        RenderSettings.fogDensity = fogDensity;
    }

    public void DisableFog()
    {
        RenderSettings.fog = false;
    }
}
