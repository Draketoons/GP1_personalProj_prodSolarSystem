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
    }

    public void UpdateElevation(MinMax elevMinMax, Planet planet)
    {
        if ( planet.updateOnValidate )
        {
            colorSettings.planetMaterial = planet.planetTestingMaterial;
        }
        colorSettings.planetMaterial.SetVector("_elevationMinMax", new Vector4(elevMinMax.Min, elevMinMax.Max));
    }

    public void UpdateColors()
    {
        Color[] colors = new Color[textureResolution];
        for (int i = 0; i < textureResolution; i++)
        {
            colors[i] = colorSettings.gradient.Evaluate(i / (textureResolution - 1f));
        }
        texture.SetPixels(colors);
        texture.Apply();
        colorSettings.planetMaterial.SetTexture("_texture", texture);
    }
}
