
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Reference")]
    public Transform target;

    [Header("Camera Settings")]
    public float distance = 4f;
    public float sensitivity = 3f;
    public float defaultPitch = 20f;

    [Header("Free Look")]
    public float minPitch = -20f;
    public float maxPitch = 70f;

    [Header("Return Camera")]
    public float returnSpeed = 360f;

    private float orbitYaw = 0f;
    private float pitch;

    void Start()
    {
        pitch = defaultPitch;
        FollowCamera();
    }

    void LateUpdate()
    {
        if (Input.GetMouseButton(0))
        {
            FreeLook();
        }
        else
        {
            ReturnCamera();
        }

        FollowCamera();
    }

    void FreeLook()
    {
        orbitYaw += Input.GetAxisRaw("Mouse X") * sensitivity;

        orbitYaw = Mathf.DeltaAngle(0f, orbitYaw);

        pitch -= Input.GetAxisRaw("Mouse Y") * sensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    void ReturnCamera()
    {
        // Quay ve sau lung nhan vat
        orbitYaw = Mathf.MoveTowardsAngle(
            orbitYaw,
            0f,
            returnSpeed * Time.deltaTime
        );

        // Quay ve goc nhin doc ban dau
        pitch = Mathf.MoveTowards(
            pitch,
            defaultPitch,
            returnSpeed * Time.deltaTime
        );
    }

    void FollowCamera()
    {
        // Huong quay cua nhan vat + goc Free Look
        float yaw = target.eulerAngles.y + orbitYaw;

        Quaternion rotation =
            Quaternion.Euler(pitch, yaw, 0f);

        Vector3 offset =
            rotation * new Vector3(0f, 0f, -distance);

        transform.position = target.position + offset;

        transform.rotation = rotation;
    }
}
