using System.Collections.Generic;
using UnityEngine;

public class SSolarSystem : MonoBehaviour
{
    public static SSolarSystem _Instance;

    [Header("Generation Settings")]
    [SerializeField] private int mNumberOfRandomPlanets = 4;
    [SerializeField] public ColorSettings[] mColorSettingData;
    [SerializeField] public ShapeSettings[] mShapeSettingData;
    [SerializeField] public GameObject[] mAtmospheres;
    [SerializeField] private Vector3 systemRotationDirection;
    public Shader PlanetShader;

    [Header("Planet Info")]
    public List<Planet> CurrentPlanets = new List<Planet>();

    public void AddPlanet(Planet planetToAdd) { CurrentPlanets.Add(planetToAdd); }

    public ColorSettings[] GetColorSettingData() { return mColorSettingData; }
    public ShapeSettings[] GetShapeSettingData() {return mShapeSettingData; }

    private void Awake()
    {
        GeneratePlanets();
    }

    [ContextMenu("Generate Starting Planets")]
    public void GeneratePlanets()
    {
        for (int i = 0; i < mNumberOfRandomPlanets; i++)
        {
            GameObject newCenterNode = new GameObject("CenterNode");
            newCenterNode.AddComponent<OrbitalNode>();
            newCenterNode.transform.position = transform.position;
            OrbitalNode newNodeData = newCenterNode.GetComponent<OrbitalNode>();
            newNodeData.systemCenter = this.transform;
            newNodeData.isCenterNode = true;
            newNodeData.mColorSettingData = mColorSettingData;
            newNodeData.mShapeSettingData = mShapeSettingData;
            newNodeData.mAtmospheres = mAtmospheres;
            newNodeData.PlanetShader = PlanetShader;
            newNodeData.rotationSpeed = Random.Range(1, 6);
            newNodeData.rotationDirection = systemRotationDirection;
        }
    }
}
