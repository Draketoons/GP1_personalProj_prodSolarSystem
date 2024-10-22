using System.Collections.Generic;
using UnityEngine;

public class SSolarSystem : MonoBehaviour
{
    public static SSolarSystem _Instance;

    [Header("Generation Settings")]
    [SerializeField] private int mNumberOfRandomPlanets = 4;
    [SerializeField] private ColorSettings[] mColorSettingData;
    [SerializeField] private ShapeSettings[] mShapeSettingData;
    public Shader PlanetShader;

    [Header("Planet Info")]
    public List<Planet> CurrentPlanets = new List<Planet>();

    public void AddPlanet(Planet planetToAdd) { CurrentPlanets.Add(planetToAdd); }

    public ColorSettings[] GetColorSettingData() { return mColorSettingData; }
    public ShapeSettings[] GetShapeSettingData() {return mShapeSettingData; }

    private void Start()
    {
        if (_Instance != null && this != _Instance)
        {
            Destroy(gameObject);
        }
        else
        {
            _Instance = this;
        }

        GeneratePlanets();
    }

    [ContextMenu("Generate Starting Planets")]
    public void GeneratePlanets()
    {
        //Random Planets
        for (int i = 0; i < mNumberOfRandomPlanets; i++)
        {
            int typeIndex = Random.Range(0, mShapeSettingData.Length);
            Material planetMaterial = new Material(Shader.Find("Standard"));
            planetMaterial.shader = PlanetShader;
            GameObject newPlanet = new GameObject();
            newPlanet.AddComponent<Planet>();

            Planet planetData = newPlanet.GetComponent<Planet>();
            planetData.resolution = 250;
            planetData.noiseCoordinate = new Vector3(Random.Range(0, 10), Random.Range(0, 10), Random.Range(0, 10));

            planetData.colorSettings = mColorSettingData[typeIndex];
            planetData.shapeSettings = mShapeSettingData[typeIndex];
            planetData.colorSettings.planetMaterial = planetMaterial;

            CurrentPlanets.Add(planetData);
        }
    }
}
