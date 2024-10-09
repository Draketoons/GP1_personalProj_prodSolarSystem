using UnityEngine;

public class GravityChild : MonoBehaviour
{
    [SerializeField] private Planet currentPlanet;
    public Transform planetCenter;
    private Rigidbody rb;
    Vector3 planetDirection;
    public bool gravityOn;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (gravityOn)
        {
            planetDirection = currentPlanet.transform.position - transform.position;
            rb.AddForce(planetDirection.normalized * currentPlanet.gravityStrength * (rb.mass) * Time.deltaTime, ForceMode.Acceleration);
        }
    }
}
