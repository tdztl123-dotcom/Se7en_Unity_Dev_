using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// UI trong màn chơi: HUD (mục tiêu, nút Reset, hướng dẫn điều khiển, thông báo) và popup Game Over / Level Complete.
public class GameUI : MonoBehaviour
{
    [Header("HUD")]
    [SerializeField] private CanvasGroup hudGroup;
    [SerializeField] private RectTransform objectiveCard;
    [SerializeField] private TextMeshProUGUI objectiveText;
    [TextArea]
    [SerializeField] private string initialObjective = "Find a way out of the classroom.";
    [SerializeField] private Button resetButton;

    [Header("Toast")]
    [SerializeField] private CanvasGroup toastGroup;
    [SerializeField] private TextMeshProUGUI toastText;
    [Tooltip("Thời gian hiển thị thông báo ngắn (giây).")]
    [SerializeField] private float toastDuration = 2.4f;

    [Header("Controls Help")]
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject controlsCollapsedHint;
    [SerializeField] private KeyCode toggleControlsKey = KeyCode.H;

    [Header("Popups")]
    [SerializeField] private CanvasGroup gameOverPopup;
    [SerializeField] private RectTransform gameOverPanel;
    [SerializeField] private TextMeshProUGUI gameOverReasonText;
    [SerializeField] private Button tryAgainButton;
    [SerializeField] private CanvasGroup levelCompletePopup;
    [SerializeField] private RectTransform levelCompletePanel;
    [SerializeField] private TextMeshProUGUI completionTimeText;
    [SerializeField] private Button playAgainButton;
    [Tooltip("Thời gian hiệu ứng xuất hiện của popup (giây).")]
    [SerializeField] private float popupFadeDuration = 0.28f;

    private Coroutine objectiveRoutine;
    private Coroutine toastRoutine;
    private bool isPopupShown;
    private bool isResetRequested;

    // Gắn sự kiện cho các nút và đưa UI về trạng thái mặc định.
    private void Awake()
    {
        resetButton.onClick.AddListener(RequestReset);
        tryAgainButton.onClick.AddListener(RequestReset);
        playAgainButton.onClick.AddListener(RequestReset);

        HidePopupImmediately(gameOverPopup);
        HidePopupImmediately(levelCompletePopup);
        toastGroup.alpha = 0f;
        hudGroup.alpha = 1f;
        objectiveText.text = initialObjective;
    }

    private void OnDestroy()
    {
        resetButton.onClick.RemoveListener(RequestReset);
        tryAgainButton.onClick.RemoveListener(RequestReset);
        playAgainButton.onClick.RemoveListener(RequestReset);
    }

    // Phím H bật/tắt bảng hướng dẫn điều khiển.
    private void Update()
    {
        if (!isPopupShown && Input.GetKeyDown(toggleControlsKey))
        {
            SetControlsExpanded(!controlsPanel.activeSelf);
        }
    }

    // Đổi mục tiêu hiện tại (gọi từ ObjectiveTrigger hoặc UnityEvent của cửa/công tắc).
    public void SetObjective(string objective)
    {
        if (isPopupShown || objectiveText.text == objective)
        {
            return;
        }

        if (objectiveRoutine != null)
        {
            StopCoroutine(objectiveRoutine);
        }
        objectiveRoutine = StartCoroutine(ObjectiveChangeRoutine(objective));
    }

    // Mờ chữ cũ, thay nội dung rồi hiện chữ mới, thẻ nảy nhẹ để người chơi để ý.
    private IEnumerator ObjectiveChangeRoutine(string objective)
    {
        yield return FadeText(objectiveText, objectiveText.alpha, 0f, 0.12f);
        objectiveText.text = objective;

        float elapsed = 0f;
        const float duration = 0.35f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            objectiveText.alpha = Mathf.Clamp01(t * 2f);
            float punch = 1f + Mathf.Sin(t * Mathf.PI) * 0.04f;
            objectiveCard.localScale = new Vector3(punch, punch, 1f);
            yield return null;
        }

        objectiveCard.localScale = Vector3.one;
        objectiveText.alpha = 1f;
        objectiveRoutine = null;
    }

    private IEnumerator FadeText(TextMeshProUGUI text, float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            text.alpha = Mathf.Lerp(from, to, elapsed / duration);
            yield return null;
        }
        text.alpha = to;
    }

    // Thông báo ngắn ở phía trên màn hình, tự ẩn sau toastDuration giây.
    public void ShowToast(string message)
    {
        if (isPopupShown)
        {
            return;
        }

        if (toastRoutine != null)
        {
            StopCoroutine(toastRoutine);
        }
        toastRoutine = StartCoroutine(ToastRoutine(message));
    }

    private IEnumerator ToastRoutine(string message)
    {
        toastText.text = message;
        RectTransform toastRect = (RectTransform)toastGroup.transform;
        Vector2 basePosition = toastRect.anchoredPosition;

        yield return AnimateToast(toastRect, basePosition, 0f, 1f, 0.18f);
        yield return new WaitForSecondsRealtime(toastDuration);
        yield return AnimateToast(toastRect, basePosition, 1f, 0f, 0.25f);

        toastRect.anchoredPosition = basePosition;
        toastRoutine = null;
    }

    private IEnumerator AnimateToast(RectTransform toastRect, Vector2 basePosition, float from, float to, float duration)
    {
        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float value = Mathf.Lerp(from, to, Mathf.Clamp01(elapsed / duration));
            toastGroup.alpha = value;
            toastRect.anchoredPosition = basePosition + new Vector2(0f, (1f - value) * 12f);
            yield return null;
        }
        toastGroup.alpha = to;
    }

    public void SetControlsExpanded(bool isExpanded)
    {
        controlsPanel.SetActive(isExpanded);
        controlsCollapsedHint.SetActive(!isExpanded);
    }

    // Thu gọn bảng hướng dẫn sau lần tương tác đầu tiên (gọi từ UnityEvent của nắp thông gió).
    public void CollapseControls()
    {
        SetControlsExpanded(false);
    }

    public void ShowGameOver(string reason)
    {
        if (isPopupShown)
        {
            return;
        }

        gameOverReasonText.text = reason;
        StartCoroutine(ShowPopupRoutine(gameOverPopup, gameOverPanel));
    }

    public void ShowLevelComplete(float elapsedSeconds)
    {
        if (isPopupShown)
        {
            return;
        }

        int totalSeconds = Mathf.FloorToInt(elapsedSeconds);
        completionTimeText.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
        StartCoroutine(ShowPopupRoutine(levelCompletePopup, levelCompletePanel));
    }

    // Làm mờ HUD, hiện popup và phóng panel từ 90% lên 100%. Chỉ cho bấm nút khi hiệu ứng đã xong.
    private IEnumerator ShowPopupRoutine(CanvasGroup popup, RectTransform panel)
    {
        isPopupShown = true;
        popup.gameObject.SetActive(true);
        popup.interactable = false;
        popup.blocksRaycasts = true;

        float elapsed = 0f;
        while (elapsed < popupFadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / popupFadeDuration);
            float eased = 1f - Mathf.Pow(1f - t, 3f);
            popup.alpha = eased;
            hudGroup.alpha = 1f - eased;
            float scale = Mathf.Lerp(0.9f, 1f, eased);
            panel.localScale = new Vector3(scale, scale, 1f);
            yield return null;
        }

        popup.alpha = 1f;
        panel.localScale = Vector3.one;
        hudGroup.alpha = 0f;
        hudGroup.blocksRaycasts = false;
        popup.interactable = true;
    }

    private void HidePopupImmediately(CanvasGroup popup)
    {
        popup.alpha = 0f;
        popup.interactable = false;
        popup.blocksRaycasts = false;
        popup.gameObject.SetActive(false);
    }

    // Dùng chung cho Reset, Try Again và Play Again; chặn bấm nhiều lần liên tiếp.
    private void RequestReset()
    {
        if (isResetRequested || GameManager.Instance == null)
        {
            return;
        }

        isResetRequested = true;
        GameManager.Instance.ResetLevel();
    }
}
