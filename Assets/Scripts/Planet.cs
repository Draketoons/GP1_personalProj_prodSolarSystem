using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Planet : MonoBehaviour
{
    public int resolution = 10;

    public ShapeSettings shapeSettings;
    public ColorSettings colorSettings;

    ShapeGen shapeGenerator = new ShapeGen();
    ColorGen colorGenerator = new ColorGen();

    [SerializeField, HideInInspector]
    MeshFilter[] meshFilters;
    TerrainFace[] faces;

    private void OnValidate()
    {
        GeneratePlanet();
    }

    void InititalizePlanet()
    {
        shapeGenerator.UpdateSettings(shapeSettings);
        colorGenerator.UpdateSettings(colorSettings);

        if(meshFilters == null || meshFilters.Length == 0)
        {
            meshFilters = new MeshFilter[6];
        }

        faces = new TerrainFace[6];

        Vector3[] directions = {Vector3.up , Vector3.down, Vector3.left, Vector3.right, Vector3.forward, Vector3.back};

        for (int i = 0; i < 6; i++)
        {
            if ( meshFilters[i] == null)
            {
                GameObject meshObj = new GameObject("mesh");
                meshObj.transform.parent = transform;

                meshObj.AddComponent<MeshRenderer>();
                meshFilters[i] = meshObj.AddComponent<MeshFilter>();
                meshFilters[i].sharedMesh = new Mesh();
            }

            meshFilters[i].GetComponent<MeshRenderer>().sharedMaterial = colorSettings.planetMaterial;

            faces[i] = new TerrainFace(shapeGenerator, meshFilters[i].sharedMesh, resolution, directions[i]);
        }
    }

    public void GeneratePlanet()
    {
        InititalizePlanet();
        GenerateMesh();
        GenerateColor();
    }

    public void OnShapeSettingsUpdated()
    {
        InititalizePlanet();
        GenerateMesh();
    }

    public void onColorSettingsUpdated()
    {
        InititalizePlanet();
        GenerateColor();
    }

    void GenerateMesh()
    {
        for (int i = 0;i < 6; i++)
        {
            if (meshFilters[i].gameObject.activeSelf)
            {
                faces[i].ConstructMesh();
            }
        }

        colorGenerator.UpdateElevation(shapeGenerator.elevMinMax);
    }

    void GenerateColor()
    {
        colorGenerator.UpdateColors();
        for (int i = 0; i < 6; i++)
        {
            if (meshFilters[i].gameObject.activeSelf)
            {
                faces[i].UpdateUV(colorGenerator);
            }
        }
    }
}
