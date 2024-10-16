using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class GravityChild : MonoBehaviour
{
    [SerializeField] private Planet currentPlanet;

    private Rigidbody rb;
    [HideInInspector]
    public Vector3 planetDirection;
    public float distanceFromCurrentPlanet;
    public float gravityForce;
    public bool gravityOn;

    private void Start()
    {
        rb = GetComponentInChildren<Rigidbody>();
        rb.useGravity = false;
    }

    private void Update()
    {
        if (currentPlanet != null)
        {
            distanceFromCurrentPlanet = Vector3.Distance(currentPlanet.gameObject.transform.position, transform.position);
        }
    }

    private void FixedUpdate()
    {
        if (distanceFromCurrentPlanet <= currentPlanet.SOIDistance)
        {
            transform.parent = currentPlanet.gameObject.transform;
            if (gravityOn && currentPlanet != null)
            {
                planetDirection = currentPlanet.transform.position - transform.position;
                gravityForce = currentPlanet.gravityStrength * rb.mass;
                rb.AddForce(planetDirection.normalized * gravityForce * Time.deltaTime, ForceMode.Acceleration);
            }
        }
        else if (distanceFromCurrentPlanet >= currentPlanet.SOIDistance)
        {
            transform.parent = null;
        }
    }
}
