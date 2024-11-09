using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SSolarSystem : MonoBehaviour
{
    public static SSolarSystem _Instance;
    public TextMeshProUGUI debugText;

    [Header("Generation Settings")]
    [SerializeField] private int mNumberOfRandomPlanets = 4;
    [SerializeField] public ColorSettings[] mColorSettingData;
    [SerializeField] public ShapeSettings[] mShapeSettingData;
    [SerializeField] public GameObject[] mAtmospheres;
    [SerializeField] private Vector3 systemRotationDirection;
    public Shader PlanetShader;
    private List<GameObject> planets = new List<GameObject>();

    public List<GameObject> GetPlanetList() {  return planets; }
    public ColorSettings[] GetColorSettingData() { return mColorSettingData; }
    public ShapeSettings[] GetShapeSettingData() {return mShapeSettingData; }

    [ContextMenu("Delete Planets")]
    public void DeletePlanetsInSystem()
    {
        foreach (GameObject planet in planets)
        {
            if (planet != null)
            {
                Destroy(planet);
            }
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            GeneratePlanets();
        }
    }

    [ContextMenu("Generate Planets")]
    public void GeneratePlanets()
    {
        debugText.text = "Generating Planets";
        DeletePlanetsInSystem();

        for (int i = 0; i < mNumberOfRandomPlanets; i++)
        {
            GameObject newCenterNode = new GameObject("CenterNode");
            newCenterNode.AddComponent<OrbitalNode>();
            GameObject nodeDebug = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            newCenterNode.transform.position = transform.position;
            nodeDebug.transform.position = transform.position;
            nodeDebug.transform.parent = newCenterNode.transform;
            OrbitalNode newNodeData = newCenterNode.GetComponent<OrbitalNode>();
            newNodeData.solarSystem = this;
            newNodeData.systemCenter = this.transform;
            newNodeData.isCenterNode = true;
            newNodeData.mColorSettingData = mColorSettingData;
            newNodeData.mShapeSettingData = mShapeSettingData;
            newNodeData.mAtmospheres = mAtmospheres;
            newNodeData.PlanetShader = PlanetShader;
            newNodeData.rotationSpeed = Random.Range(1, 6);
            newNodeData.rotationDirection = systemRotationDirection;
            planets.Add(newCenterNode);
        }
    }
}
