using UnityEngine;

public class SAtmosphere : MonoBehaviour
{
    public Transform starPosition;
    public Material atmosphereMat;
    public Planet planet;

    private void Awake()
    {
        atmosphereMat = GetComponent<Renderer>().sharedMaterial;
    }

    private void Update()
    {
        float scalingFactor = 2.31875f;
        float atmosphereScale = planet.planetRadius * scalingFactor;
        transform.localScale = new Vector3(atmosphereScale, atmosphereScale, atmosphereScale);
    }

    private void FixedUpdate()
    {
        Vector3 sunDirection = starPosition.position - transform.position;

        atmosphereMat.SetVector("_Atmosphere_Direction", sunDirection.normalized / (Vector3.Distance(starPosition.position, transform.position) / 7000));
    }
}
