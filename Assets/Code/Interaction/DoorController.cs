using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Điều khiển một cánh cửa hoặc nắp thông gió: xoay quanh bản lề hoặc trượt theo một hướng.
// Có thể mở trực tiếp bằng tương tác, hoặc được mở bởi công tắc thông qua hàm Open().
public class DoorController : Interactable
{
    public enum DoorState
    {
        Closed,
        Opening,
        Open
    }

    public enum DoorMotion
    {
        Rotate,
        Slide
    }

    [Header("Door")]
    [Tooltip("Mesh cánh cửa sẽ chuyển động (GameObject cửa có sẵn trong map).")]
    [SerializeField] private Transform doorLeaf;
    [Tooltip("Empty GameObject đặt tại bản lề. Với cửa trượt, hướng trượt tính theo trục của Transform này.")]
    [SerializeField] private Transform hinge;
    [SerializeField] private DoorMotion motion = DoorMotion.Rotate;
    [Tooltip("Người chơi có thể tự mở cửa này bằng cách click biểu tượng hay không. Tắt nếu cửa chỉ mở bằng công tắc.")]
    [SerializeField] private bool canBeOpenedByPlayer = true;

    [Header("Rotate")]
    [Tooltip("Trục xoay tính trong không gian local của hinge.")]
    [SerializeField] private Vector3 hingeAxis = Vector3.up;
    [Tooltip("Góc mở (độ). Dấu âm/dương quyết định chiều mở.")]
    [SerializeField] private float openAngle = 90f;

    [Header("Slide")]
    [Tooltip("Hướng trượt tính trong không gian local của hinge.")]
    [SerializeField] private Vector3 slideDirection = Vector3.up;
    [Tooltip("Quãng đường trượt khi mở (mét).")]
    [SerializeField] private float slideDistance = 2.5f;

    [Header("Timing")]
    [Tooltip("Tốc độ mở: độ/giây với cửa xoay, mét/giây với cửa trượt.")]
    [SerializeField] private float openSpeed = 120f;

    [Header("Linked")]
    [Tooltip("Các cửa khác mở cùng lúc (ví dụ hai lớp lưới ở mối nối ống thông gió).")]
    [SerializeField] private DoorController[] linkedDoors;
    [SerializeField] private UnityEvent onOpened;

    private DoorState state = DoorState.Closed;
    private Vector3 closedPosition;
    private Quaternion closedRotation;

    public DoorState State => state;
    public override bool CanInteract => canBeOpenedByPlayer && state == DoorState.Closed;

    // Ghi nhớ vị trí đóng ban đầu và thêm Rigidbody kinematic để collider di chuyển đúng cách.
    private void Awake()
    {
        if (doorLeaf == null)
        {
            Debug.LogError($"{name}: chưa gán Door Leaf.", this);
            enabled = false;
            return;
        }

        closedPosition = doorLeaf.position;
        closedRotation = doorLeaf.rotation;

        if (!doorLeaf.TryGetComponent(out Rigidbody leafBody))
        {
            leafBody = doorLeaf.gameObject.AddComponent<Rigidbody>();
        }
        leafBody.isKinematic = true;
        leafBody.useGravity = false;
    }

    public override void Interact()
    {
        Open();
    }

    // Bắt đầu mở cửa. Gọi nhiều lần cũng chỉ chạy một Coroutine duy nhất.
    public void Open()
    {
        if (state != DoorState.Closed || !enabled)
        {
            return;
        }

        state = DoorState.Opening;
        StartCoroutine(OpenRoutine());

        if (linkedDoors != null)
        {
            foreach (DoorController linkedDoor in linkedDoors)
            {
                if (linkedDoor != null)
                {
                    linkedDoor.Open();
                }
            }
        }
    }

    // Di chuyển cánh cửa từ trạng thái đóng sang trạng thái mở với chuyển động mượt.
    private IEnumerator OpenRoutine()
    {
        float totalAmount = motion == DoorMotion.Rotate ? Mathf.Abs(openAngle) : slideDistance;
        float duration = Mathf.Max(0.05f, totalAmount / Mathf.Max(0.01f, openSpeed));
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float progress = Mathf.Clamp01(elapsed / duration);
            ApplyPose(Mathf.SmoothStep(0f, 1f, progress));
            yield return null;
        }

        ApplyPose(1f);
        state = DoorState.Open;
        onOpened?.Invoke();
    }

    // Tính vị trí và góc của cánh cửa theo tiến độ mở (0 = đóng, 1 = mở hoàn toàn).
    private void ApplyPose(float progress)
    {
        Transform pivot = hinge != null ? hinge : transform;
        if (motion == DoorMotion.Rotate)
        {
            // Xoay vị trí cánh cửa quanh điểm bản lề thay vì quanh pivot gốc của mesh.
            Vector3 worldAxis = pivot.TransformDirection(hingeAxis).normalized;
            Quaternion rotation = Quaternion.AngleAxis(openAngle * progress, worldAxis);
            doorLeaf.SetPositionAndRotation(pivot.position + rotation * (closedPosition - pivot.position), rotation * closedRotation);
        }
        else
        {
            Vector3 worldDirection = pivot.TransformDirection(slideDirection).normalized;
            doorLeaf.SetPositionAndRotation(closedPosition + worldDirection * (slideDistance * progress), closedRotation);
        }
    }

    // Vẽ bản lề và trục xoay trong Scene View.
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        if (hinge == null)
        {
            return;
        }

        Gizmos.color = Color.cyan;
        Vector3 direction = motion == DoorMotion.Rotate ? hinge.TransformDirection(hingeAxis) : hinge.TransformDirection(slideDirection);
        Gizmos.DrawSphere(hinge.position, 0.08f);
        Gizmos.DrawLine(hinge.position, hinge.position + direction.normalized * 1.5f);
    }
}
