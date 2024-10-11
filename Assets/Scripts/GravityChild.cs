using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(Rigidbody))]
public class GravityChild : MonoBehaviour
{
    [SerializeField] private Planet currentPlanet;

    private Rigidbody rb;
    [HideInInspector]
    public Vector3 planetDirection;
    public bool gravityOn;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;
    }

    private void FixedUpdate()
    {
        if (gravityOn && currentPlanet != null)
        {
            planetDirection = currentPlanet.transform.position - transform.position;
            rb.AddForce(planetDirection.normalized * currentPlanet.gravityStrength * (rb.mass) * Time.deltaTime, ForceMode.Acceleration);
        }
    }
}
