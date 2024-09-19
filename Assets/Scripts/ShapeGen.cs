using Palmmedia.ReportGenerator.Core;
using UnityEngine;

public class ShapeGen
{
    ShapeSettings shapeSettings;
    INoiseFilter[] noiseFilters;
    public MinMax elevMinMax;

    public ShapeGen(ShapeSettings settings)
    {
        this.shapeSettings = settings;
        noiseFilters = new INoiseFilter[settings.noiseLayers.Length];

        for (int i = 0; i < noiseFilters.Length; i++)
        {
            noiseFilters[i] = NoiseFilterCreator.CreateNoiseFilter(settings.noiseLayers[i].noiseSettings);
        }
        elevMinMax = new MinMax();
    }

    public Vector3 CalcPointOnPlanet(Vector3 pointOnUnitSphere)
    {
        float firstLayerV = 0;
        float elevation = 0;

        if(noiseFilters.Length > 0)
        {
            firstLayerV = noiseFilters[0].Evaluate(pointOnUnitSphere);
            if (shapeSettings.noiseLayers[0].enabled)
            {
                elevation = firstLayerV;
            }
        }

        for (int i = 0; i < noiseFilters.Length; i++)
        {
            if (shapeSettings.noiseLayers[i].enabled)
            {
                float mask = (shapeSettings.noiseLayers[i].useFirstLayerAsMask) ? firstLayerV : 1;
                elevation += noiseFilters[i].Evaluate(pointOnUnitSphere) * mask;
            }
        }
        elevation = shapeSettings.planetRadius * (1 + elevation);
        elevMinMax.AddValue(elevation);

        return pointOnUnitSphere * shapeSettings.planetRadius * (1 + elevation);
    }
}
