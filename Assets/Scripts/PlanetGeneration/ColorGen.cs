using Palmmedia.ReportGenerator.Core;
using UnityEngine;

public class ColorGen
{
    ColorSettings colorSettings;
    Texture2D texture;
    const int textureResolution = 50;
    INoiseFilter biomeNoiseFilter;

    public void UpdateSettings(ColorSettings settings)
    {
        this.colorSettings = settings;
        if(texture == null)
        {
            texture = new Texture2D(textureResolution, 1);
        }
        /*
        biomeNoiseFilter = NoiseFilterCreator.CreateNoiseFilter(settings.biomeColorSettings.noiseSettings);
        */
    }

    public void UpdateElevation(MinMax elevMinMax, Planet planet)
    {
        if ( planet.updateOnValidate )
        {
            colorSettings.planetMaterial = planet.planetTestingMaterial;
        }
        colorSettings.planetMaterial.SetVector("_elevationMinMax", new Vector4(elevMinMax.Min, elevMinMax.Max));
    }

    /*
    public float BiomePercentageFromPoint(Vector3 point)
    {
        float heightPercent = (point.y + 1) / 2f;
        heightPercent += (biomeNoiseFilter.Evaluate(point) - colorSettings.biomeColorSettings.noiseOffset) * colorSettings.biomeColorSettings.noiseStrength;
        float biomeIndex = 0;
        int biomeAmmount = colorSettings.biomeColorSettings.biomes.Length;
        float blendRange = colorSettings.biomeColorSettings.blendAmmount / 2f + .001f;

        for (int i = 0; i < biomeAmmount; i++)
        {
            float dist = heightPercent - colorSettings.biomeColorSettings.biomes[i].startingHeight;
            float weight = Mathf.InverseLerp(-blendRange, blendRange, dist);
            biomeIndex *= (1 - weight);
            biomeIndex += i * weight;
        }

        return biomeIndex / Mathf.Max(1, biomeAmmount - 1);
    }
    */

    public void UpdateColors()
    {
        Color[] colors = new Color[textureResolution];
        /*
        int colorIndex = 0;
        */
        for (int i = 0; i < textureResolution; i++)
        {
            colors[i] = colorSettings.gradient.Evaluate(i / (textureResolution - 1f));
            /*
            Color gradientColor = biome.gradient.Evaluate(i / (textureResolution - 1f));
            Color tintColor = biome.tint;
            colors[colorIndex] = gradientColor * (1 - biome.tintPercent) + tintColor * biome.tintPercent;
            colorIndex++;
            */
        }
        texture.SetPixels(colors);
        texture.Apply();
        colorSettings.planetMaterial.SetTexture("_texture", texture);
    }
}
