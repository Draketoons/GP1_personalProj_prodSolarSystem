using Unity.VisualScripting;
using UnityEngine;

public class SAtmosphere : MonoBehaviour
{
    public Transform starPosition;
    public Material atmosphereMat;

    private void Awake()
    {
        atmosphereMat = GetComponent<Renderer>().sharedMaterial;
    }

    private void FixedUpdate()
    {
        Vector3 sunDirection = starPosition.position - transform.position;

        atmosphereMat.SetVector("_Atmosphere_Direction", sunDirection.normalized / (Vector3.Distance(starPosition.position, transform.position) / 7000));
    }
}
