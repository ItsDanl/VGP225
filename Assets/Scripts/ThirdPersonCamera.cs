using UnityEngine;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 9f;
    public float height = 1.2f;
    public float sensitivity = 2f;
    public LayerMask obstacleMask = 1;

    private float yaw;
    private float pitch = 20f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        yaw = target.eulerAngles.y;
    }

    private void LateUpdate()
    {
        yaw += Input.GetAxis("Mouse X") * sensitivity;
        pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * sensitivity, -10f, 70f);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focus = target.position + Vector3.up * height;
        Vector3 back = rotation * Vector3.back;

        float actualDistance = distance;
        if (Physics.SphereCast(focus, 0.3f, back, out RaycastHit hit, distance, obstacleMask)) actualDistance = hit.distance;

        transform.SetPositionAndRotation(focus + back * actualDistance, rotation);
    }
}
