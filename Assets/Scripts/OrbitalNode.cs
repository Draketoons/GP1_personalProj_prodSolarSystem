using UnityEngine;

public class OrbitalNode : MonoBehaviour
{
    public Transform nodeTransform;
    public float rotationSpeed;
    public Vector3 rotationDirection;
    public bool isCenterNode = false;

    [SerializeField] public ColorSettings[] mColorSettingData;
    [SerializeField] public ShapeSettings[] mShapeSettingData;
    public Shader PlanetShader;

    private float distanceFromSun = 0.0f;
    private Transform systemCenter;

    private void Start()
    {
        if (isCenterNode)
        {
            GameObject newNode = new GameObject("Orbit Node");
            GameObject newNodeTransform = new GameObject("Transform Node");
            newNode.transform.position = new Vector3(transform.position.x + (Random.Range(3000, 30000)), transform.position.y, transform.position.z);
            newNodeTransform.transform.position = newNode.transform.position;
            nodeTransform = newNodeTransform.transform;
            nodeTransform.parent = this.transform;
            newNode.AddComponent<OrbitalNode>();
            OrbitalNode childNodeData = newNode.GetComponent<OrbitalNode>();
            childNodeData.rotationDirection = new Vector3(rotationDirection.x, Random.Range(-1, 2), rotationDirection.z);
            childNodeData.rotationSpeed = Random.Range(0.5f, 6);
            childNodeData.isCenterNode = false;
            childNodeData.nodeTransform = newNodeTransform.transform;
            childNodeData.mColorSettingData = mColorSettingData;
            childNodeData.mShapeSettingData = mShapeSettingData;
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
            distanceFromSun = Vector3.Distance(transform.position, systemCenter.position);
            transform.Rotate(rotationDirection * rotationSpeed * Time.deltaTime);
        }
    }
}
