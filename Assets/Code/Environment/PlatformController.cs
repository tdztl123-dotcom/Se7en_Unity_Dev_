using UnityEngine;

// Di chuyển platform giữa vị trí ban đầu và vị trí đích.
// OneShot: kích hoạt một lần rồi dừng ở đích (platform nâng lên khi bấm công tắc).
// PingPong: chạy qua lại liên tục giữa hai vị trí (platform di động, chướng ngại vật trượt).
// Chạy trước PlayerController để nhân vật đứng trên platform nhận đúng quãng đường di chuyển trong cùng khung hình.
[DefaultExecutionOrder(-50)]
public class PlatformController : MonoBehaviour
{
    public enum PlatformMode
    {
        OneShot,
        PingPong
    }

    [SerializeField] private PlatformMode mode = PlatformMode.OneShot;
    [Tooltip("Empty GameObject đánh dấu vị trí đích (nên đặt cùng cha với platform).")]
    [SerializeField] private Transform targetPoint;
    [Tooltip("Tốc độ di chuyển (mét/giây).")]
    [SerializeField] private float moveSpeed = 3f;
    [Tooltip("Tự kích hoạt khi bắt đầu màn chơi.")]
    [SerializeField] private bool activateOnStart;
    [Tooltip("Thời gian chờ sau khi được kích hoạt (giây), dùng để các platform nâng lên lần lượt.")]
    [SerializeField] private float activationDelay;
    [Tooltip("Thời gian dừng ở mỗi đầu khi chạy PingPong (giây).")]
    [SerializeField] private float pauseAtEnds = 0.8f;

    private Vector3 startLocalPosition;
    private Vector3 endLocalPosition;
    private Vector3 currentDestination;
    private bool isActivated;
    private bool hasArrived;
    private float waitTimer;

    public bool IsActivated => isActivated;

    // Ghi nhớ vị trí ban đầu, vị trí đích và thêm Rigidbody kinematic cho collider chuyển động.
    private void Awake()
    {
        startLocalPosition = transform.localPosition;
        endLocalPosition = targetPoint != null ? LocalPositionOf(targetPoint) : startLocalPosition;
        currentDestination = endLocalPosition;

        if (!TryGetComponent(out Rigidbody body))
        {
            body = gameObject.AddComponent<Rigidbody>();
        }
        body.isKinematic = true;
        body.useGravity = false;
    }

    private void Start()
    {
        if (activateOnStart)
        {
            Activate();
        }
    }

    // Đổi vị trí của điểm đích sang không gian local của cha platform.
    private Vector3 LocalPositionOf(Transform point)
    {
        return transform.parent != null ? transform.parent.InverseTransformPoint(point.position) : point.position;
    }

    // Kích hoạt platform. Gọi lại khi đã kích hoạt sẽ bị bỏ qua để không sai trạng thái.
    public void Activate()
    {
        if (isActivated)
        {
            return;
        }

        isActivated = true;
        waitTimer = activationDelay;
    }

    // Di chuyển platform mỗi khung hình theo chế độ đã chọn.
    private void Update()
    {
        if (!isActivated || hasArrived)
        {
            return;
        }

        if (waitTimer > 0f)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        // MoveTowards không bao giờ vượt quá đích.
        transform.localPosition = Vector3.MoveTowards(transform.localPosition, currentDestination, moveSpeed * Time.deltaTime);
        if ((transform.localPosition - currentDestination).sqrMagnitude > 0.000001f)
        {
            return;
        }

        transform.localPosition = currentDestination;
        if (mode == PlatformMode.OneShot)
        {
            hasArrived = true;
            return;
        }

        currentDestination = currentDestination == endLocalPosition ? startLocalPosition : endLocalPosition;
        waitTimer = pauseAtEnds;
    }

    // Vẽ đường đi của platform trong Scene View.
    private void OnDrawGizmosSelected()
    {
        if (targetPoint == null)
        {
            return;
        }

        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, targetPoint.position);
        Gizmos.DrawWireCube(targetPoint.position, transform.lossyScale);
    }
}
