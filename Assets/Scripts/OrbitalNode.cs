using UnityEngine;

public class OrbitalNode : MonoBehaviour
{
    public Transform nodeTransform;
    public float rotationSpeed;
    public Vector3 rotationDirection;
    public bool isCenterNode = false;

    public void SpawnPlanet()
    {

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
            transform.Rotate(rotationDirection * rotationSpeed * Time.deltaTime);
        }
    }
}
