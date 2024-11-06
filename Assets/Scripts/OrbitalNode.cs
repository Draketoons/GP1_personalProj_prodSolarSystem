using UnityEngine;

public class OrbitalNode : MonoBehaviour
{
    public Transform nodeTransform;
    public float rotationSpeed;
    public Vector3 rotationDirection;
    public bool isCenterNode = false;
    public Transform systemCenter;

    [SerializeField] public ColorSettings[] mColorSettingData;
    [SerializeField] public ShapeSettings[] mShapeSettingData;
    [SerializeField] public GameObject[] mAtmospheres;
    public Shader PlanetShader;

    private float distanceFromSun = 0.0f;

    private void Start()
    {
        if (isCenterNode)
        {
            GameObject newNode = new GameObject("Orbit Node");
            GameObject newNodeTransform = new GameObject("Transform Node");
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
        }
        if (!isCenterNode)
        {
            SpawnPlanet();
        }
    }

    public void SpawnPlanet()
    {
        int typeIndex = Random.Range(0, mShapeSettingData.Length);
        Material planetMaterial = new Material(Shader.Find("Standard"));
        planetMaterial.shader = PlanetShader;
        GameObject newPlanet = this.gameObject;
        newPlanet.transform.position = transform.position;
        newPlanet.AddComponent<Planet>();

        Planet planetData = newPlanet.GetComponent<Planet>();
        planetData.resolution = 250;
        planetData.noiseCoordinate = new Vector3(Random.Range(0, 10), Random.Range(0, 10), Random.Range(0, 10));

        planetData.colorSettings = mColorSettingData[typeIndex];
        planetData.shapeSettings = mShapeSettingData[typeIndex];
        planetData.colorSettings.planetMaterial = planetMaterial;

        GameObject Atmosphere = Instantiate(mAtmospheres[typeIndex], nodeTransform);
        Atmosphere.transform.position = newPlanet.transform.position;
        SAtmosphere atmosphereData = Atmosphere.GetComponent<SAtmosphere>();
        atmosphereData.starPosition = systemCenter;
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
