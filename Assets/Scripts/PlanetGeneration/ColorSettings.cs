using UnityEngine;
using UnityEngine.Rendering;

[CreateAssetMenu()]
public class ColorSettings : ScriptableObject
{
    public string DataID = "";
    public Material planetMaterial;
    public Gradient gradient;

    /*
    [System.Serializable]
    public class BiomeColorSettings
    {
        public Biome[] biomes;
        public NoiseSettings noiseSettings;
        public float noiseOffset;
        public float noiseStrength;
        [Range(0.0f, 1.0f)]
        public float blendAmmount;
        [System.Serializable]
        public class Biome
        {
            public Gradient gradient;
            public Color tint;
            [Range(0, 1)]
            public float startingHeight;
            [Range(0, 1)]
            public float tintPercent;
        }
    }
    */
}
