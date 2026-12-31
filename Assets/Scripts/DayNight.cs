using UnityEngine;

public class DayNight : MonoBehaviour
{
    public Light sun, moon;
    public Light[] nightLights;
    public float dayTime = 30f, nightTime = 30f;
    bool night;
    float t;

    void Start() { SetNight(false); }

    void Update()
    {
        t += Time.deltaTime;
        if (!night)
        {
            float p = t / dayTime;
            sun.transform.rotation = Quaternion.Euler(Mathf.Lerp(10f, 170f, p), -90f, 0f);
            if (t >= dayTime) SetNight(true);
        }
        else if (t >= nightTime) SetNight(false);
    }

    void SetNight(bool n)
    {
        night = n;
        t = 0f;
        sun.enabled = !n;
        moon.gameObject.SetActive(n);
        foreach (var l in nightLights) l.gameObject.SetActive(n);
        RenderSettings.ambientIntensity = n ? 0.3f : 1f;
    }
}