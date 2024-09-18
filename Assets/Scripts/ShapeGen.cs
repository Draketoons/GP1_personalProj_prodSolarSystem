using UnityEngine;

public class ShapeGen
{
    ShapeSettings shapeSettings;

    public ShapeGen(ShapeSettings settings)
    {
        this.shapeSettings = settings;
    }

    public Vector3 CalcPointOnPlanet(Vector3 pointOnUnitSphere)
    {
        return pointOnUnitSphere * shapeSettings.planetRadius;
    }
}
