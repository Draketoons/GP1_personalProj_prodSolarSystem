using UnityEngine;

public class NoiseFilter : INoiseFilter
{
    Planet planet;
    NoiseSettings settings;
    Noise noise = new Noise();

    public NoiseFilter(NoiseSettings settings, Planet planet)
    {
        this.settings = settings;
        this.planet = planet;
    }

    public float Evaluate(Vector3 point)
    {
        float noiseValue = 0;
        float frequency = settings.baseRoughness;
        float amplitude = 1;

        for (int i = 0; i < settings.noiseLayerCount; i++)
        {
            float v = noise.Evaluate(point * frequency + planet.noiseCoordinate);
            noiseValue += (v + 1) * 0.5f * amplitude;
            frequency *= settings.roughness;
            amplitude *= settings.persistance;
        }

        noiseValue = Mathf.Max(0, noiseValue - settings.minValue);
        return noiseValue * settings.strength;
    }
}
