using UnityEngine;

[RequireComponent(typeof(Light))]
public class FlickeringLight : MonoBehaviour
{
    public float minIntensity = 0.5f;
    public float maxIntensity = 2.0f;
    public float flickerSpeed = 0.1f;

    private Light _light;
    private float targetIntensity;
    private float lastTime;

    void Start()
    {
        _light = GetComponent<Light>();
        targetIntensity = _light.intensity;
    }

    void Update()
    {
        if (Time.time - lastTime > flickerSpeed)
        {
            targetIntensity = Random.Range(minIntensity, maxIntensity);
            lastTime = Time.time;
        }

        _light.intensity = Mathf.Lerp(_light.intensity, targetIntensity, Time.deltaTime * 10f);
    }
}
