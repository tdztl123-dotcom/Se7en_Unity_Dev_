using UnityEngine;
using UnityEngine.Rendering;

// Camera góc nhìn thứ ba bám theo CameraTarget, hỗ trợ Free Look và chống xuyên tường.
public class CameraFollow : MonoBehaviour
{
    [Header("Reference")]
    [Tooltip("Điểm camera nhìn vào (CameraTarget là con của nhân vật).")]
    [SerializeField] private Transform target;

    [Header("Camera Settings")]
    [Tooltip("Khoảng cách mặc định từ camera đến CameraTarget.")]
    [SerializeField] private float distance = 4f;
    [Tooltip("Độ nhạy chuột khi Free Look.")]
    [SerializeField] private float sensitivity = 3f;
    [Tooltip("Góc nhìn dọc mặc định (độ).")]
    [SerializeField] private float defaultPitch = 20f;

    [Header("Free Look")]
    [SerializeField] private float minPitch = -20f;
    [SerializeField] private float maxPitch = 70f;

    [Header("Return Camera")]
    [Tooltip("Tốc độ camera quay về sau lưng nhân vật (độ/giây).")]
    [SerializeField] private float returnSpeed = 360f;

    [Header("Collision")]
    [Tooltip("Các layer được coi là vật cản của camera (không gồm Player).")]
    [SerializeField] private LayerMask collisionMask = ~0;
    [Tooltip("Bán kính khối cầu dùng để dò vật cản.")]
    [SerializeField] private float collisionRadius = 0.25f;
    [Tooltip("Khoảng cách gần nhất camera được phép tiến vào nhân vật.")]
    [SerializeField] private float minDistance = 0.4f;
    [Tooltip("Tốc độ camera lùi ra lại khoảng cách mặc định khi hết vật cản (mét/giây).")]
    [SerializeField] private float distanceRecoverSpeed = 3f;

    [Header("Close Range")]
    [Tooltip("Renderer của nhân vật. Khi camera bị ép quá sát (đứng sát tường), mesh được ẩn và chỉ giữ bóng đổ để không che tầm nhìn.")]
    [SerializeField] private Renderer[] hideWhenClose;
    [Tooltip("Khoảng cách camera dưới mức này thì ẩn mesh nhân vật.")]
    [SerializeField] private float hideDistance = 0.9f;

    private float orbitYaw;
    private float pitch;
    private float currentDistance;
    private bool isFreeLookAllowed;
    private bool isTargetHidden;

    // Khởi tạo góc nhìn và đặt camera ngay sau lưng nhân vật.
    private void Start()
    {
        pitch = defaultPitch;
        currentDistance = distance;
        FollowCamera();
    }

    // Cập nhật camera sau khi nhân vật đã di chuyển xong trong khung hình.
    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        // Chỉ bắt đầu Free Look nếu cú nhấn chuột trái không rơi vào UI.
        if (Input.GetMouseButtonDown(0))
        {
            isFreeLookAllowed = !PointerOverUI.IsPointerOverUI();
        }

        bool isFreeLooking = Input.GetMouseButton(0) && isFreeLookAllowed && IsGameplayActive();
        if (isFreeLooking)
        {
            FreeLook();
        }
        else
        {
            ReturnCamera();
        }

        FollowCamera();
    }

    // Camera chỉ nhận input khi người chơi đang điều khiển bình thường.
    private bool IsGameplayActive()
    {
        GameManager gameManager = GameManager.Instance;
        return gameManager == null || gameManager.State == GameState.Playing;
    }

    // Xoay camera tự do quanh nhân vật khi giữ chuột trái.
    private void FreeLook()
    {
        orbitYaw += Input.GetAxisRaw("Mouse X") * sensitivity;
        orbitYaw = Mathf.DeltaAngle(0f, orbitYaw);

        pitch -= Input.GetAxisRaw("Mouse Y") * sensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
    }

    // Đưa camera về vị trí mặc định phía sau nhân vật.
    private void ReturnCamera()
    {
        orbitYaw = Mathf.MoveTowardsAngle(orbitYaw, 0f, returnSpeed * Time.deltaTime);
        pitch = Mathf.MoveTowards(pitch, defaultPitch, returnSpeed * Time.deltaTime);
    }

    // Đặt vị trí và hướng camera theo nhân vật, rút ngắn khoảng cách khi có vật cản.
    private void FollowCamera()
    {
        float yaw = target.eulerAngles.y + orbitYaw;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 backDirection = rotation * Vector3.back;

        float allowedDistance = GetAllowedDistance(backDirection);

        // Gặp vật cản thì tiến vào ngay để không xuyên tường; hết vật cản thì lùi ra từ từ để không giật.
        if (allowedDistance < currentDistance)
        {
            currentDistance = allowedDistance;
        }
        else
        {
            currentDistance = Mathf.MoveTowards(currentDistance, allowedDistance, distanceRecoverSpeed * Time.deltaTime);
        }

        transform.position = target.position + backDirection * currentDistance;
        transform.rotation = rotation;
        UpdateTargetVisibility();
    }

    // Ẩn mesh nhân vật khi camera ở quá gần, hiện lại khi camera đã lùi ra.
    private void UpdateTargetVisibility()
    {
        bool shouldHide = currentDistance < hideDistance;
        if (shouldHide == isTargetHidden || hideWhenClose == null)
        {
            return;
        }

        isTargetHidden = shouldHide;
        foreach (Renderer targetRenderer in hideWhenClose)
        {
            if (targetRenderer != null)
            {
                targetRenderer.shadowCastingMode = shouldHide ? ShadowCastingMode.ShadowsOnly : ShadowCastingMode.On;
            }
        }
    }

    // Dò vật cản bằng SphereCast từ CameraTarget ra phía sau, bỏ qua Trigger và Player.
    private float GetAllowedDistance(Vector3 backDirection)
    {
        if (Physics.SphereCast(target.position, collisionRadius, backDirection, out RaycastHit hit, distance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            return Mathf.Max(minDistance, hit.distance);
        }

        return distance;
    }
}
