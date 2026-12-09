using UnityEngine;

// Xử lý cái chết của nhân vật: dùng chung cho mọi loại bẫy và trường hợp rơi khỏi map.
[RequireComponent(typeof(PlayerController))]
public class PlayerDeath : MonoBehaviour
{
    [Tooltip("Nếu nhân vật rơi thấp hơn độ cao này thì coi như rơi khỏi map.")]
    [SerializeField] private float killHeight = -10f;
    [Tooltip("Thời gian chờ để Death Animation phát trước khi hiện Game Over (giây).")]
    [SerializeField] private float gameOverDelay = 1.8f;
    [Tooltip("Thời gian chờ khi rơi khỏi map, ngắn hơn để không nhìn vào khoảng không (giây).")]
    [SerializeField] private float fallGameOverDelay = 0.6f;

    private PlayerController playerController;
    private PlayerAnimator playerAnimator;
    private bool isDead;

    public bool IsDead => isDead;

    // Cache component.
    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerAnimator = GetComponent<PlayerAnimator>();
    }

    // Kiểm tra giới hạn độ cao như một lớp bảo vệ thứ hai bên cạnh DeathZone.
    private void Update()
    {
        if (!isDead && transform.position.y < killHeight)
        {
            Die("You fell off the map.", true);
        }
    }

    // Kích hoạt trạng thái chết. Gọi nhiều lần cũng chỉ xử lý một lần.
    public void Die(string reason, bool isFall)
    {
        GameManager gameManager = GameManager.Instance;
        if (isDead || (gameManager != null && gameManager.State == GameState.Completed))
        {
            return;
        }

        isDead = true;
        if (isFall)
        {
            // Dừng nhân vật lại để không rơi vô hạn trong khoảng không.
            playerController.Freeze();
        }

        if (playerAnimator != null)
        {
            playerAnimator.PlayDeath();
        }

        if (gameManager != null)
        {
            gameManager.HandlePlayerDeath(reason, isFall ? fallGameOverDelay : gameOverDelay);
        }
    }
}
