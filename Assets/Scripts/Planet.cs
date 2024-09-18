using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Planet : MonoBehaviour
{
    public int resolution = 10;
    int meshObjIndex = 0;

    [SerializeField, HideInInspector]
    MeshFilter[] meshFilters;
    TerrainFace[] faces;

    private void OnValidate()
    {
        InititalizePlanet();
        GenerateMesh();
    }

    void InititalizePlanet()
    {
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

                meshObj.AddComponent<MeshRenderer>().sharedMaterial = new Material(Shader.Find("Standard"));
                meshFilters[i] = meshObj.AddComponent<MeshFilter>();
                meshFilters[i].sharedMesh = new Mesh();
            }

            faces[i] = new TerrainFace(meshFilters[i].sharedMesh, resolution, directions[i]);
        }
    }

    void GenerateMesh()
    {
        foreach (TerrainFace face in faces)
        {
            face.ConstructMesh();
        }
    }
}
