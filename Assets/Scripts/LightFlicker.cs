using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    [SerializeField] float flickerAmount = 0.2f; // 0.1-0.3 arasý "hafif"
    [SerializeField] float speed = 3f;

    Light l;
    float baseIntensity;
    float seed;

    void Awake()
    {
        l = GetComponent<Light>();
        baseIntensity = l.intensity;
        seed = Random.value * 100f;
    }

    void Update()
    {
        float n = Mathf.PerlinNoise(seed, Time.time * speed);
        l.intensity = baseIntensity * (1f + (n - 0.5f) * 2f * flickerAmount);
    }
}