
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 4f;

    [Header("Rotation")]
    public float mouseSensitivity = 3f;

    [Header("Jump")]
    public float jumpHeight = 1.5f;
    public float gravity = -20f;

    private CharacterController controller;
    private float verticalVelocity;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        RotatePlayer();
        Move();
    }

    void RotatePlayer()
    {
        // Khong giu chuot trai thi xoay nhan vat
        if (!Input.GetMouseButton(0))
        {
            float mouseX = Input.GetAxisRaw("Mouse X");

            transform.Rotate(
                0f,
                mouseX * mouseSensitivity,
                0f,
                Space.World
            );
        }
    }

    void Move()
    {
        // Nhan input WASD
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        // Di chuyen theo huong nhan vat
        Vector3 direction =
            transform.forward * z +
            transform.right * x;

        direction.Normalize();

        // Kiem tra cham dat
        if (controller.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Nhan Space de nhay
        if (controller.isGrounded &&
            Input.GetKeyDown(KeyCode.Space))
        {
            verticalVelocity =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Ap dung trong luc
        verticalVelocity += gravity * Time.deltaTime;

        // Tong hop van toc
        Vector3 movement = direction * moveSpeed;
        movement.y = verticalVelocity;

        CollisionFlags flags =
            controller.Move(movement * Time.deltaTime);

        // Xu ly khi cham tran
        if ((flags & CollisionFlags.Above) != 0 &&
            verticalVelocity > 0f)
        {
            verticalVelocity = 0f;
        }
    }
}
