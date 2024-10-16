using UnityEngine;

public class SPlayerController : MonoBehaviour
{
    [Header("Player Settings")]
    public float moveSpeed;
    public float mouseSensitivity;
    public float orientationSpeed;

    [Header("References")]
    public Transform orientation;
    public Camera playerCamera;
    public Rigidbody rB;
    public GameObject playerBody;

    float xRotation = 0.0f;
    float yRotation = 0.0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void FixedUpdate()
    {
        float vertical = Input.GetAxis("Vertical");
        rB.AddForce(orientation.transform.forward * vertical * moveSpeed * Time.deltaTime);
        float Horizontal = Input.GetAxis("Horizontal");
        rB.AddForce(orientation.transform.right * Horizontal * moveSpeed * Time.deltaTime);

        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * mouseSensitivity;
        float mouseY = -Input.GetAxisRaw("Mouse Y") * Time.deltaTime * mouseSensitivity;

        yRotation += mouseX;
        xRotation += mouseY;
        xRotation = Mathf.Clamp(xRotation, -90.0f, 90.0f);

        orientation.rotation = Quaternion.Euler(0, yRotation, 0);

        Orient(GetComponentInChildren<GravityChild>().planetDirection);
    }

    public void Orient(Vector3 direction)
    {
        Quaternion orientationDirection = Quaternion.FromToRotation(-transform.up, direction) * transform.rotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, orientationDirection, orientationSpeed * Time.deltaTime);
        playerBody.transform.rotation = Quaternion.Slerp(transform.rotation, orientationDirection, orientationSpeed * Time.deltaTime);
        playerCamera.transform.rotation = Quaternion.Slerp(transform.rotation, orientationDirection, orientationSpeed * Time.deltaTime) * Quaternion.Euler(xRotation, yRotation, 0);
        orientation.rotation = Quaternion.Slerp(transform.rotation, orientationDirection, orientationSpeed * Time.deltaTime) * Quaternion.Euler(0, yRotation, 0);
    }
}
