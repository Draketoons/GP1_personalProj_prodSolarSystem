using UnityEngine;

public static class NoiseFilterCreator
{
    public static INoiseFilter CreateNoiseFilter(NoiseSettings noiseSettings)
    {
        switch (noiseSettings.filterType)
        {
            case NoiseSettings.FilterType.Simple:
                return new NoiseFilter(noiseSettings);
            case NoiseSettings.FilterType.Rigid:
                return new RigidNoiseFilter(noiseSettings);
        }
        return null;
    }
}
