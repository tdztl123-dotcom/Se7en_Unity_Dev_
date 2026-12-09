using UnityEngine;

// Cập nhật các tham số Animator dựa trên trạng thái của PlayerController.
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerController))]
public class PlayerAnimator : MonoBehaviour
{
    [Tooltip("Thời gian ở trên không tối thiểu trước khi chuyển sang trạng thái rơi, tránh nhấp nháy khi đi xuống bậc.")]
    [SerializeField] private float groundedGraceTime = 0.15f;
    [Tooltip("Độ mượt khi thay đổi tham số speed.")]
    [SerializeField] private float speedDampTime = 0.06f;

    private static readonly int SpeedHash = Animator.StringToHash("speed");
    private static readonly int IsGroundedHash = Animator.StringToHash("isGrounded");
    private static readonly int RunDirectionHash = Animator.StringToHash("runDirection");
    private static readonly int JumpHash = Animator.StringToHash("jump");
    private static readonly int InteractHash = Animator.StringToHash("interact");
    private static readonly int DieHash = Animator.StringToHash("die");

    private Animator animator;
    private PlayerController playerController;
    private float airTime;
    private bool isDead;

    // Cache component và tắt Root Motion vì CharacterController chịu trách nhiệm di chuyển.
    private void Awake()
    {
        animator = GetComponent<Animator>();
        playerController = GetComponent<PlayerController>();
        animator.applyRootMotion = false;
    }

    private void OnEnable()
    {
        playerController.Jumped += HandleJumped;
    }

    private void OnDisable()
    {
        playerController.Jumped -= HandleJumped;
    }

    // Đồng bộ tốc độ chạy và trạng thái chạm đất vào Animator mỗi khung hình.
    private void Update()
    {
        if (isDead)
        {
            return;
        }

        animator.SetFloat(SpeedHash, playerController.MoveAmount, speedDampTime, Time.deltaTime);

        // Khi chỉ lùi (S) thì phát ngược clip Run để giảm cảm giác "chạy tiến nhưng đi lùi".
        float runDirection = playerController.ForwardInput < 0f ? -1f : 1f;
        animator.SetFloat(RunDirectionHash, runDirection);

        if (playerController.IsGrounded)
        {
            airTime = 0f;
            animator.ResetTrigger(JumpHash);
        }
        else
        {
            airTime += Time.deltaTime;
        }

        animator.SetBool(IsGroundedHash, airTime < groundedGraceTime);
    }

    // Phát animation Jump đúng lúc nhân vật rời mặt đất.
    private void HandleJumped()
    {
        if (isDead)
        {
            return;
        }

        airTime = groundedGraceTime;
        animator.SetBool(IsGroundedHash, false);
        animator.SetTrigger(JumpHash);
    }

    // Phát animation tương tác (Button Pushing).
    public void PlayInteract()
    {
        if (isDead)
        {
            return;
        }

        animator.ResetTrigger(JumpHash);
        animator.SetFloat(SpeedHash, 0f);
        animator.SetTrigger(InteractHash);
    }

    // Phát animation chết; sau đó không tham số nào khác được cập nhật nữa.
    public void PlayDeath()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        animator.ResetTrigger(JumpHash);
        animator.ResetTrigger(InteractHash);
        animator.SetFloat(SpeedHash, 0f);
        animator.SetTrigger(DieHash);
    }
}
