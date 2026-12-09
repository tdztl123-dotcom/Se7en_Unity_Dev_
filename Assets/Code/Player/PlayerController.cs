using System;
using UnityEngine;

// Điều khiển di chuyển, xoay, nhảy và trọng lực của nhân vật bằng CharacterController.
[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Tốc độ chạy (mét/giây).")]
    [SerializeField] private float moveSpeed = 4f;

    [Header("Rotation")]
    [Tooltip("Độ nhạy khi xoay nhân vật theo chuột ngang.")]
    [SerializeField] private float mouseSensitivity = 3f;

    [Header("Jump")]
    [Tooltip("Độ cao tối đa của cú nhảy (mét).")]
    [SerializeField] private float jumpHeight = 1.5f;
    [Tooltip("Gia tốc trọng lực (âm).")]
    [SerializeField] private float gravity = -20f;
    [Tooltip("Thời gian vẫn cho phép nhảy sau khi vừa rời mép (giây).")]
    [SerializeField] private float coyoteTime = 0.1f;
    [Tooltip("Thời gian ghi nhớ phím nhảy được nhấn hơi sớm trước khi chạm đất (giây).")]
    [SerializeField] private float jumpBufferTime = 0.1f;
    [Tooltip("Vận tốc rơi tối đa để nhân vật không rơi quá nhanh.")]
    [SerializeField] private float maxFallSpeed = 30f;

    private const float GroundedVerticalVelocity = -2f;
    private const float GroundNormalThreshold = 0.6f;

    private CharacterController controller;
    private float verticalVelocity;
    private float lastGroundedTime = float.NegativeInfinity;
    private float lastJumpPressedTime = float.NegativeInfinity;
    private bool isGrounded;
    private bool isFrozen;
    private float moveAmount;
    private float forwardInput;

    // Thông tin platform di động mà nhân vật đang đứng lên.
    private Collider groundCollider;
    private PlatformController currentPlatform;
    private Vector3 lastPlatformPosition;

    // Sự kiện phát ra đúng khung hình nhân vật rời mặt đất khi nhảy.
    public event Action Jumped;

    public bool IsGrounded => isGrounded;
    public float MoveAmount => moveAmount;
    public float ForwardInput => forwardInput;
    public float VerticalVelocity => verticalVelocity;

    // Cache CharacterController.
    private void Awake()
    {
        controller = GetComponent<CharacterController>();
    }

    // Mỗi khung hình: đi theo platform, xoay, rồi di chuyển nhân vật.
    private void Update()
    {
        if (isFrozen)
        {
            return;
        }

        bool canControl = CanControl();
        FollowPlatform();

        if (canControl)
        {
            RotatePlayer();
        }

        MovePlayer(canControl);
    }

    // Chỉ cho phép điều khiển khi game đang ở trạng thái Playing.
    private bool CanControl()
    {
        GameManager gameManager = GameManager.Instance;
        return gameManager == null || gameManager.State == GameState.Playing;
    }

    // Xoay nhân vật theo chuột ngang khi không giữ chuột trái và con trỏ không nằm trên UI.
    private void RotatePlayer()
    {
        if (Input.GetMouseButton(0) || PointerOverUI.IsPointerOverUI())
        {
            return;
        }

        float mouseX = Input.GetAxisRaw("Mouse X");
        transform.Rotate(0f, mouseX * mouseSensitivity, 0f, Space.World);
    }

    // Xử lý di chuyển WASD, nhảy, trọng lực và va chạm trần.
    private void MovePlayer(bool canControl)
    {
        float x = canControl ? Input.GetAxisRaw("Horizontal") : 0f;
        float z = canControl ? Input.GetAxisRaw("Vertical") : 0f;

        // Di chuyển theo hướng nhân vật, chuẩn hoá để chạy chéo không nhanh hơn.
        Vector3 direction = transform.forward * z + transform.right * x;
        direction.Normalize();
        moveAmount = direction.magnitude;
        forwardInput = z;

        if (isGrounded)
        {
            lastGroundedTime = Time.time;
            if (verticalVelocity < 0f)
            {
                verticalVelocity = GroundedVerticalVelocity;
            }
        }

        if (canControl && Input.GetKeyDown(KeyCode.Space))
        {
            lastJumpPressedTime = Time.time;
        }

        HandleJump();
        ApplyGravity();

        Vector3 movement = direction * moveSpeed;
        movement.y = verticalVelocity;

        groundCollider = null;
        CollisionFlags flags = controller.Move(movement * Time.deltaTime);
        isGrounded = controller.isGrounded;

        // Chạm trần khi đang bay lên thì dừng vận tốc đi lên để không bị dính trần.
        if ((flags & CollisionFlags.Above) != 0 && verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }

        UpdateCurrentPlatform();
    }

    // Kiểm tra điều kiện nhảy: đang chạm đất (hoặc vừa rời mép trong coyoteTime) và đã nhấn Space.
    private void HandleJump()
    {
        bool hasBufferedJump = Time.time - lastJumpPressedTime <= jumpBufferTime;
        bool canJump = Time.time - lastGroundedTime <= coyoteTime && verticalVelocity <= 0f;
        if (!hasBufferedJump || !canJump)
        {
            return;
        }

        // v = sqrt(2 * h * |g|) để đạt đúng độ cao jumpHeight.
        verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        lastJumpPressedTime = float.NegativeInfinity;
        lastGroundedTime = float.NegativeInfinity;
        Jumped?.Invoke();
    }

    // Cộng dồn trọng lực vào vận tốc thẳng đứng, giới hạn tốc độ rơi.
    private void ApplyGravity()
    {
        verticalVelocity += gravity * Time.deltaTime;
        verticalVelocity = Mathf.Max(verticalVelocity, -maxFallSpeed);
    }

    // Dịch chuyển nhân vật theo quãng đường platform vừa đi trong khung hình này.
    private void FollowPlatform()
    {
        if (currentPlatform == null)
        {
            return;
        }

        Vector3 platformPosition = currentPlatform.transform.position;
        Vector3 delta = platformPosition - lastPlatformPosition;
        lastPlatformPosition = platformPosition;
        if (delta.sqrMagnitude > 0f)
        {
            controller.Move(delta);
        }
    }

    // Sau khi di chuyển, xác định nhân vật có đang đứng trên một platform di động hay không.
    private void UpdateCurrentPlatform()
    {
        PlatformController platform = null;
        if (isGrounded && groundCollider != null)
        {
            platform = groundCollider.GetComponentInParent<PlatformController>();
        }

        if (platform != currentPlatform)
        {
            currentPlatform = platform;
            if (currentPlatform != null)
            {
                lastPlatformPosition = currentPlatform.transform.position;
            }
        }
    }

    // Ghi lại collider nằm dưới chân trong lần gọi Move hiện tại.
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y >= GroundNormalThreshold)
        {
            groundCollider = hit.collider;
        }
    }

    // Dừng hoàn toàn nhân vật (kể cả trọng lực), dùng khi rơi khỏi map hoặc hoàn thành màn.
    public void Freeze()
    {
        isFrozen = true;
        verticalVelocity = 0f;
        moveAmount = 0f;
        forwardInput = 0f;
        currentPlatform = null;
    }
}
