using UnityEngine;

[System.Serializable]
public class NoiseSettings
{
    public enum FilterType { Simple, Rigid };
    public FilterType filterType;

    public float strength = 1;
    public float noiseLayerCount = 1;
    public float baseRoughness = 1;
    public float roughness = 2;
    public float persistance = 0.5f;
    public Vector3 noiseCoordinate;
    public float minValue;

    public float weightMultiplier = 0.8f;
}
