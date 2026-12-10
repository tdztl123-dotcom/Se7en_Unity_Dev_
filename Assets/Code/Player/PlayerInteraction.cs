using System.Collections;
using UnityEngine;

// Tìm đối tượng tương tác phù hợp nhất quanh nhân vật, hiển thị nút tương tác
// và thực hiện chuỗi tương tác: quay về phía đối tượng, phát animation, kích hoạt đúng thời điểm.
[RequireComponent(typeof(PlayerController))]
public class PlayerInteraction : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InteractionPrompt prompt;
    [Tooltip("Điểm dùng để kiểm tra tầm nhìn tới đối tượng (CameraTarget ở ngang đầu).")]
    [SerializeField] private Transform eyePoint;

    [Header("Detection")]
    [Tooltip("Các layer có thể che khuất đối tượng tương tác (tường, đồ vật).")]
    [SerializeField] private LayerMask obstacleMask = ~0;
    [Tooltip("Góc tối đa giữa hướng mặt nhân vật và đối tượng (độ).")]
    [SerializeField] private float maxFacingAngle = 110f;
    [Tooltip("Phạm vi cộng thêm để giữ đối tượng đang chọn, tránh nút nhấp nháy ở ranh giới.")]
    [SerializeField] private float rangeHysteresis = 0.4f;

    [Header("Interaction Timing")]
    [Tooltip("Thời điểm tay chạm vào đối tượng trong animation Interact (giây).")]
    [SerializeField] private float impactDelay = 0.6f;
    [Tooltip("Tổng thời gian khoá điều khiển khi tương tác (giây).")]
    [SerializeField] private float interactionDuration = 1.3f;
    [Tooltip("Tốc độ quay người về phía đối tượng (độ/giây).")]
    [SerializeField] private float turnSpeed = 540f;
    [Tooltip("Phím tắt phụ để tương tác, bên cạnh việc click biểu tượng.")]
    [SerializeField] private KeyCode shortcutKey = KeyCode.E;

    private PlayerController playerController;
    private PlayerAnimator playerAnimator;
    private Interactable currentTarget;
    private Coroutine interactionRoutine;

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerAnimator = GetComponent<PlayerAnimator>();
        if (eyePoint == null)
        {
            eyePoint = transform;
        }
    }

    // Mỗi khung hình: chọn đối tượng phù hợp nhất và cập nhật nút tương tác.
    private void Update()
    {
        if (!CanSearchForTarget())
        {
            SetTarget(null);
            return;
        }

        SetTarget(FindBestTarget());

        if (currentTarget != null && Input.GetKeyDown(shortcutKey))
        {
            RequestInteraction();
        }
    }

    // Chỉ tìm đối tượng khi đang chơi bình thường (không chết, không đang tương tác, chưa hoàn thành).
    private bool CanSearchForTarget()
    {
        GameManager gameManager = GameManager.Instance;
        return interactionRoutine == null && (gameManager == null || gameManager.State == GameState.Playing);
    }

    // Chọn đối tượng gần nhất, nằm trước mặt và không bị tường che khuất.
    private Interactable FindBestTarget()
    {
        Interactable bestTarget = null;
        float bestScore = float.MaxValue;
        var interactables = Interactable.ActiveInteractables;

        for (int i = 0; i < interactables.Count; i++)
        {
            Interactable candidate = interactables[i];
            if (!candidate.CanInteract)
            {
                continue;
            }

            Vector3 toTarget = candidate.InteractionPosition - eyePoint.position;
            float distance = toTarget.magnitude;
            float range = candidate.InteractionRange + (candidate == currentTarget ? rangeHysteresis : 0f);
            if (distance > range)
            {
                continue;
            }

            Vector3 flatDirection = Vector3.ProjectOnPlane(toTarget, Vector3.up);
            float angle = flatDirection.sqrMagnitude > 0.01f ? Vector3.Angle(transform.forward, flatDirection) : 0f;
            if (angle > maxFacingAngle || !HasLineOfSight(candidate))
            {
                continue;
            }

            // Ưu tiên đối tượng gần hơn và nằm chính diện hơn.
            float score = distance + angle * 0.01f;
            if (score < bestScore)
            {
                bestScore = score;
                bestTarget = candidate;
            }
        }

        return bestTarget;
    }

    // Kiểm tra không có vật cản giữa đầu nhân vật và điểm tương tác (không tương tác xuyên tường).
    private bool HasLineOfSight(Interactable candidate)
    {
        Vector3 start = eyePoint.position;
        Vector3 end = candidate.InteractionPosition;
        if (!Physics.Linecast(start, end, out RaycastHit hit, obstacleMask, QueryTriggerInteraction.Ignore))
        {
            return true;
        }

        // Nếu tia chạm vào chính đối tượng thì vẫn coi là nhìn thấy.
        return hit.transform.IsChildOf(candidate.transform);
    }

    // Đổi đối tượng đang chọn và báo cho nút tương tác hiển thị hoặc ẩn.
    private void SetTarget(Interactable target)
    {
        if (target == currentTarget)
        {
            return;
        }

        currentTarget = target;
        if (prompt == null)
        {
            return;
        }

        if (currentTarget != null)
        {
            prompt.Show(currentTarget);
        }
        else
        {
            prompt.Hide();
        }
    }

    // Được gọi khi người chơi click biểu tượng tương tác (hoặc nhấn phím tắt).
    // Chỉ nhận khi đang đứng trên mặt đất để animation Interact phát đúng lúc; trả về false nếu bị từ chối.
    public bool RequestInteraction()
    {
        if (currentTarget == null || interactionRoutine != null || !CanSearchForTarget() || !currentTarget.CanInteract || !playerController.IsGrounded)
        {
            return false;
        }

        interactionRoutine = StartCoroutine(InteractionRoutine(currentTarget));
        return true;
    }

    // Chuỗi tương tác: khoá điều khiển, quay về phía đối tượng, phát animation, kích hoạt rồi trả lại điều khiển.
    private IEnumerator InteractionRoutine(Interactable target)
    {
        GameManager gameManager = GameManager.Instance;
        if (gameManager != null)
        {
            gameManager.SetInteracting(true);
        }

        SetTarget(null);
        if (playerAnimator != null)
        {
            playerAnimator.PlayInteract();
        }

        float elapsed = 0f;
        bool hasTriggered = false;
        while (elapsed < interactionDuration)
        {
            if (gameManager != null && gameManager.State != GameState.Interacting)
            {
                // Trạng thái game đã đổi (ví dụ người chơi chết hoặc reset) nên dừng tương tác.
                interactionRoutine = null;
                yield break;
            }

            TurnTowards(target.InteractionPosition);
            if (!hasTriggered && elapsed >= impactDelay)
            {
                hasTriggered = true;
                if (target != null && target.CanInteract)
                {
                    target.Interact();
                }
            }

            elapsed += Time.deltaTime;
            yield return null;
        }

        interactionRoutine = null;
        if (gameManager != null)
        {
            gameManager.SetInteracting(false);
        }
    }

    // Quay nhân vật dần về phía điểm tương tác, chỉ xoay quanh trục dọc và không dịch chuyển vị trí.
    private void TurnTowards(Vector3 worldPoint)
    {
        Vector3 direction = Vector3.ProjectOnPlane(worldPoint - transform.position, Vector3.up);
        if (direction.sqrMagnitude < 0.01f)
        {
            return;
        }

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }
}
