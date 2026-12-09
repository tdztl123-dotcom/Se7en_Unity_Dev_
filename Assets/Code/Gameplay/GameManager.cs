using System;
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

// Quản lý trạng thái game, xử lý chết, hoàn thành màn và Reset bằng cách tải lại Scene.
public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private GameUI gameUI;
    [SerializeField] private PlayerController player;

    private float levelStartTime;

    public GameState State { get; private set; } = GameState.Playing;
    public event Action<GameState> StateChanged;

    // Đăng ký instance duy nhất và khôi phục các thiết lập toàn cục có thể bị thay đổi trước đó.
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

    // Đổi trạng thái và thông báo cho các hệ thống khác.
    private void SetState(GameState newState)
    {
        if (State == newState)
        {
            return;
        }

        State = newState;
        StateChanged?.Invoke(State);
    }

    // Bật/tắt trạng thái tương tác; không ghi đè Dead hoặc Completed.
    public void SetInteracting(bool isInteracting)
    {
        if (State == GameState.Dead || State == GameState.Completed)
        {
            return;
        }

        SetState(isInteracting ? GameState.Interacting : GameState.Playing);
    }

    // Xử lý khi nhân vật chết: khoá điều khiển rồi hiện Game Over sau khoảng trễ.
    public void HandlePlayerDeath(string reason, float gameOverDelay)
    {
        if (State == GameState.Dead || State == GameState.Completed)
        {
            return;
        }

        SetState(GameState.Dead);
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

    // Hoàn thành màn chơi một lần duy nhất; không hoàn thành nếu nhân vật đã chết.
    public void CompleteLevel()
    {
        if (State == GameState.Dead || State == GameState.Completed)
        {
            return;
        }

        SetState(GameState.Completed);
        if (player != null)
        {
            player.Freeze();
        }

        if (gameUI != null)
        {
            gameUI.ShowLevelComplete(Time.time - levelStartTime);
        }
    }

    // Tải lại Scene hiện tại để đưa mọi đối tượng về trạng thái ban đầu.
    public void ResetLevel()
    {
        Time.timeScale = 1f;
        Scene activeScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(activeScene.buildIndex);
    }
}
