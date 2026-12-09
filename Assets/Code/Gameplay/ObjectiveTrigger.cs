using UnityEngine;

// Vùng Trigger cập nhật mục tiêu hiện tại khi người chơi đi vào lần đầu.
[RequireComponent(typeof(Collider))]
public class ObjectiveTrigger : MonoBehaviour
{
    [SerializeField] private GameUI gameUI;
    [TextArea]
    [SerializeField] private string objective;
    [Tooltip("Thông báo ngắn hiển thị kèm (để trống nếu không cần).")]
    [SerializeField] private string toastMessage;

    private bool hasTriggered;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    // Chỉ kích hoạt một lần với Player.
    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered || !other.CompareTag("Player") || gameUI == null)
        {
            return;
        }

        GameManager gameManager = GameManager.Instance;
        if (gameManager != null && (gameManager.State == GameState.Dead || gameManager.State == GameState.Completed))
        {
            return;
        }

        hasTriggered = true;
        gameUI.SetObjective(objective);
        if (!string.IsNullOrEmpty(toastMessage))
        {
            gameUI.ShowToast(toastMessage);
        }
    }
}
