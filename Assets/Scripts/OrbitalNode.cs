using TMPro;
using UnityEngine;

public class OrbitalNode : MonoBehaviour
{
    public Transform nodeTransform;
    public float rotationSpeed;
    public Vector3 rotationDirection;
    public bool isCenterNode = false;
    public Transform systemCenter;
    public SSolarSystem solarSystem;

    [SerializeField] public ColorSettings[] mColorSettingData;
    [SerializeField] public ShapeSettings[] mShapeSettingData;
    [SerializeField] public GameObject[] mAtmospheres;
    public Shader PlanetShader;

    private float distanceFromSun = 0.0f;
    private TextMeshProUGUI DebugText;

    private void Awake()
    {
        DebugText = GameObject.FindGameObjectWithTag("DebugText").GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        if (isCenterNode)
        {
            GameObject newNode = new GameObject("Orbit Node");
            GameObject newNodeTransform = new GameObject("Transform Node");
            /*
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            obj.transform.position = newNode.transform.position;
            obj.transform.parent = newNode.transform;
            obj.transform.localScale = new Vector3(900, 900, 900);
            */
            newNode.transform.position = new Vector3(transform.position.x + (Random.Range(3000, 20000)), transform.position.y, transform.position.z);
            newNodeTransform.transform.position = newNode.transform.position;
            nodeTransform = newNodeTransform.transform;
            nodeTransform.parent = this.transform;
            newNode.AddComponent<OrbitalNode>();
            OrbitalNode childNodeData = newNode.GetComponent<OrbitalNode>();
            childNodeData.systemCenter = systemCenter;
            childNodeData.rotationDirection = new Vector3(rotationDirection.x, Random.Range(-1, 2), rotationDirection.z);
            childNodeData.rotationSpeed = Random.Range(0.5f, 6);
            childNodeData.isCenterNode = false;
            childNodeData.nodeTransform = newNodeTransform.transform;
            childNodeData.mColorSettingData = mColorSettingData;
            childNodeData.mShapeSettingData = mShapeSettingData;
            childNodeData.mAtmospheres = mAtmospheres;
            childNodeData.PlanetShader = PlanetShader;
            solarSystem.GetPlanetList().Add(newNode);
        }
        if (!isCenterNode)
        {
            SpawnPlanet();
        }
    }

    public void SpawnPlanet()
    {
        DebugText.text = "Spawning planet";
        int typeIndex = Random.Range(0, mShapeSettingData.Length);
        DebugText.text = "Picked Type Index: " + typeIndex;
        Material planetMaterial = new Material(PlanetShader);
        DebugText.text = "Material Added";
        DebugText.text = "Shader Added";
        GameObject newPlanet = gameObject;
        newPlanet.transform.position = transform.position;
        DebugText.text = "Planet Component Added";
        newPlanet.AddComponent<Planet>();

        Planet planetData = newPlanet.GetComponent<Planet>();
        planetData.resolution = 250;
        planetData.planetRadius = Random.Range(100, 601);
        planetData.noiseCoordinate = new Vector3(Random.Range(0, 10), Random.Range(0, 10), Random.Range(0, 10));

        planetData.colorSettings = mColorSettingData[typeIndex];
        planetData.shapeSettings = mShapeSettingData[typeIndex];
        planetData.colorSettings.planetMaterial = planetMaterial;

        GameObject Atmosphere = Instantiate(mAtmospheres[typeIndex], nodeTransform);
        Atmosphere.transform.position = newPlanet.transform.position;
        SAtmosphere atmosphereData = Atmosphere.GetComponent<SAtmosphere>();
        atmosphereData.starPosition = systemCenter;
        atmosphereData.planet = planetData;
    }

    void FixedUpdate()
    {
        if (!isCenterNode && nodeTransform != null)
        {
            transform.position = nodeTransform.position;
            transform.Rotate(rotationDirection * rotationSpeed * Time.deltaTime);
        }
        else if (isCenterNode)
        {
            distanceFromSun = Vector3.Distance(nodeTransform.position, systemCenter.position);
            rotationSpeed = 10000 / distanceFromSun;
            transform.Rotate(rotationDirection * rotationSpeed * Time.deltaTime);
        }
    }
}
