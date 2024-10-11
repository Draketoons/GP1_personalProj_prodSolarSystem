using UnityEngine;

public class RigidNoiseFilter : INoiseFilter
{
    Planet planet;
    NoiseSettings settings;
    Noise noise = new Noise();

    public RigidNoiseFilter(NoiseSettings settings, Planet planet)
    {
        this.settings = settings;
        this.planet = planet;
    }

    public float Evaluate(Vector3 point)
    {
        float noiseValue = 0;
        float frequency = settings.baseRoughness;
        float amplitude = 1;
        float weight = 1;

        for (int i = 0; i < settings.noiseLayerCount; i++)
        {
            float v = 1 - Mathf.Abs(noise.Evaluate(point * frequency + planet.noiseCoordinate));
            v *= v;
            v *= weight;
            weight = v * settings.weightMultiplier;

            noiseValue += v * amplitude;
            frequency *= settings.roughness;
            amplitude *= settings.persistance;
        }

        noiseValue = Mathf.Max(0, noiseValue - settings.minValue);
        return noiseValue * settings.strength;
    }
}
