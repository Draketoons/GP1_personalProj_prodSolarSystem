using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class Planet : MonoBehaviour
{
    [SerializeField] private string mPlanetID = "New Planet"; 

    public int resolution = 10;
    public Vector3 noiseCoordinate;
    public bool updateOnValidate = false;
    public float gravityStrength = 100;
    public float SOIDistance;

    public ShapeSettings shapeSettings;
    public ColorSettings colorSettings;
    public Shader planetTestingShader;
    public Material planetTestingMaterial;

    ShapeGen shapeGenerator = new ShapeGen();
    ColorGen colorGenerator = new ColorGen();

    [SerializeField, HideInInspector]
    MeshFilter[] meshFilters;
    TerrainFace[] faces;

    private void OnValidate()
    {
        if (updateOnValidate)
        {
            GeneratePlanet();
        }
    }

    private void Start()
    {
        GeneratePlanet();
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(transform.position, SOIDistance);
    }

    [ContextMenu("Generate Planet")]
    public void GeneratePlanet()
    {
        InititalizePlanet();
        GenerateMesh();
        GenerateColor();
    }

    void InititalizePlanet()
    {
        shapeGenerator.UpdateSettings(shapeSettings, this);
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
                GameObject meshObj = new GameObject("terrainFace");
                MeshCollider meshCollider = meshObj.AddComponent<MeshCollider>();
                meshObj.transform.parent = transform;

                meshObj.AddComponent<MeshRenderer>();
                meshFilters[i] = meshObj.AddComponent<MeshFilter>();
                meshFilters[i].sharedMesh = new Mesh();
                meshCollider.sharedMesh = meshFilters[i].sharedMesh;
                meshObj.tag = "PlanetFace";
            }

            meshFilters[i].GetComponent<MeshRenderer>().sharedMaterial = colorSettings.planetMaterial;

            faces[i] = new TerrainFace(shapeGenerator, meshFilters[i].sharedMesh, resolution, directions[i]);
        }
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

        colorGenerator.UpdateElevation(shapeGenerator.elevMinMax, this);
    }

    void GenerateColor()
    {
        colorGenerator.UpdateColors();

        if (updateOnValidate)
        {
            Material newMat = planetTestingMaterial;
            newMat.shader = planetTestingShader;
        }

        for (int i = 0; i < 6; i++)
        {
            if (meshFilters[i].gameObject.activeSelf)
            {
                faces[i].UpdateUV(colorGenerator);
            }
        }
    }
}

/*
    public class PlanetShapeSettings
    {
        public string DataID = "";
        public float planetRadius = 1f;
        public NoiseLayer[] noiseLayers;

        [System.Serializable]
        public class NoiseLayer
        {
            public bool enabled = true;
            public bool useFirstLayerAsMask;
            public NoiseSettings noiseSettings;
        }
    }

    public class PlanetColorSettings
    {
        public string DataID = "";
        public Material planetMaterial;
        public Gradient gradient;
    }
*/
