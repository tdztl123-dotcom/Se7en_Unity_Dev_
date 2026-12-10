using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

// Các trạng thái chính của màn chơi.
public enum GameState
{
    Playing,
    Interacting,
    Dead,
    Completed
}

// Giữ trạng thái màn chơi, xử lý chết, hoàn thành màn và Reset bằng cách tải lại Scene.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameUI gameUI;
    [SerializeField] private PlayerController player;

    private float levelStartTime;

    public GameState State { get; private set; } = GameState.Playing;

    // Đăng ký instance duy nhất và đưa các thiết lập toàn cục về mặc định.
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Start()
    {
        levelStartTime = Time.time;
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // Bật/tắt trạng thái tương tác; không ghi đè Dead hoặc Completed.
    public void SetInteracting(bool isInteracting)
    {
        if (State == GameState.Dead || State == GameState.Completed)
        {
            return;
        }

        State = isInteracting ? GameState.Interacting : GameState.Playing;
    }

    // Khoá điều khiển ngay, hiện Game Over sau khoảng trễ để Death Animation kịp phát.
    public void HandlePlayerDeath(string reason, float gameOverDelay)
    {
        if (State == GameState.Dead || State == GameState.Completed)
        {
            return;
        }

        State = GameState.Dead;
        StartCoroutine(ShowGameOverRoutine(reason, gameOverDelay));
    }

    private IEnumerator ShowGameOverRoutine(string reason, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (gameUI != null)
        {
            gameUI.ShowGameOver(reason);
        }
    }

    // Hoàn thành màn một lần duy nhất; không tính nếu nhân vật đã chết.
    public void CompleteLevel()
    {
        if (State == GameState.Dead || State == GameState.Completed)
        {
            return;
        }

        State = GameState.Completed;
        if (player != null)
        {
            player.Freeze();
        }

        if (gameUI != null)
        {
            gameUI.ShowLevelComplete(Time.time - levelStartTime);
        }
    }

    // Tải lại Scene để mọi đối tượng (nhân vật, cửa, công tắc, platform, UI) về trạng thái ban đầu.
    public void ResetLevel()
    {
        Time.timeScale = 1f;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }
}
