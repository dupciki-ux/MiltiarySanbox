
using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    public Light sun;
    public float dayIntensity = 1.2f;
    public float nightIntensity = 0.15f;

    public Material daySkybox;
    public Material nightSkybox;

    public void SetDay()
    {
        if (sun != null)
            sun.intensity = dayIntensity;

        if (daySkybox != null)
            RenderSettings.skybox = daySkybox;

        RenderSettings.ambientIntensity = 1f;
        RenderSettings.fog = false;
    }

    public void SetNight()
    {
        if (sun != null)
            sun.intensity = nightIntensity;

        if (nightSkybox != null)
            RenderSettings.skybox = nightSkybox;

        RenderSettings.ambientIntensity = 0.2f;
        RenderSettings.fog = true;
    }
}
