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

    private void Awake()
    {
        playerController = GetComponent<PlayerController>();
        playerAnimator = GetComponent<PlayerAnimator>();
    }

    // Lớp bảo vệ thứ hai bên cạnh FallDeathZone: rơi quá thấp thì tính là rơi khỏi map.
    private void Update()
    {
        if (!isDead && transform.position.y < killHeight)
        {
            Die("You fell off the map!", true);
        }
    }

    // Xử lý chết một lần duy nhất; không chết sau khi đã hoàn thành màn.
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
            // Dừng nhân vật để không rơi mãi trong khoảng không.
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
