using UnityEngine;

public static class NoiseFilterCreator
{
    public static INoiseFilter CreateNoiseFilter(NoiseSettings noiseSettings, Planet planet)
    {
        switch (noiseSettings.filterType)
        {
            case NoiseSettings.FilterType.Simple:
                return new NoiseFilter(noiseSettings, planet);
            case NoiseSettings.FilterType.Rigid:
                return new RigidNoiseFilter(noiseSettings, planet);
        }
        return null;
    }
}
