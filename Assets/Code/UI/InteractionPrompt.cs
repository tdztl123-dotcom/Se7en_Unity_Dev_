using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Nút tương tác hiển thị trên màn hình tại vị trí của đối tượng trong thế giới game.
// Người chơi click vào nút này để tương tác.
public class InteractionPrompt : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerInteraction playerInteraction;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private Button button;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI labelText;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Icons")]
    [SerializeField] private Sprite handIcon;
    [SerializeField] private Sprite ventIcon;
    [SerializeField] private Sprite doorIcon;
    [SerializeField] private Sprite switchIcon;

    [Header("Layout")]
    [Tooltip("Khoảng cách tối thiểu từ nút tới mép màn hình (pixel).")]
    [SerializeField] private float screenMargin = 80f;
    [Tooltip("Thời gian hiện/ẩn (giây).")]
    [SerializeField] private float fadeDuration = 0.15f;

    private Interactable target;
    private RectTransform rectTransform;
    private float visibility;
    private bool isVisible;
    private bool isOnScreen;

    // Cache component, đăng ký sự kiện click và ẩn nút khi bắt đầu.
    private void Awake()
    {
        rectTransform = (RectTransform)transform;
        button.onClick.AddListener(HandleClick);
        if (worldCamera == null)
        {
            worldCamera = Camera.main;
        }
        ApplyVisibility(0f);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(HandleClick);
    }

    // Hiển thị nút cho đối tượng mới với nội dung và biểu tượng tương ứng.
    public void Show(Interactable newTarget)
    {
        target = newTarget;
        labelText.text = target.InteractionLabel;
        iconImage.sprite = GetIcon(target.Icon);
        isVisible = true;
        UpdatePosition();
    }

    // Ẩn nút (có hiệu ứng mờ dần).
    public void Hide()
    {
        isVisible = false;
    }

    // Chọn sprite biểu tượng theo loại đối tượng.
    private Sprite GetIcon(InteractionIcon icon)
    {
        switch (icon)
        {
            case InteractionIcon.Vent:
                return ventIcon;
            case InteractionIcon.Door:
                return doorIcon;
            case InteractionIcon.Switch:
                return switchIcon;
            default:
                return handIcon;
        }
    }

    // Cập nhật vị trí sau khi camera đã di chuyển và chạy hiệu ứng hiện/ẩn.
    private void LateUpdate()
    {
        if (isVisible && target != null)
        {
            UpdatePosition();
        }

        float targetVisibility = isVisible && isOnScreen && target != null ? 1f : 0f;
        if (!Mathf.Approximately(visibility, targetVisibility))
        {
            visibility = Mathf.MoveTowards(visibility, targetVisibility, Time.unscaledDeltaTime / fadeDuration);
            ApplyVisibility(visibility);
        }
    }

    // Chiếu vị trí đối tượng lên màn hình; nếu đối tượng ở sau camera thì ẩn nút.
    private void UpdatePosition()
    {
        Vector3 screenPoint = worldCamera.WorldToScreenPoint(target.InteractionPosition);
        isOnScreen = screenPoint.z > 0f;
        if (!isOnScreen)
        {
            return;
        }

        // Giữ nút luôn nằm trong màn hình để người chơi click được.
        screenPoint.x = Mathf.Clamp(screenPoint.x, screenMargin, Screen.width - screenMargin);
        screenPoint.y = Mathf.Clamp(screenPoint.y, screenMargin, Screen.height - screenMargin);
        rectTransform.position = new Vector3(screenPoint.x, screenPoint.y, 0f);
    }

    // Áp dụng độ trong suốt, kích thước xuất hiện và khả năng nhận click.
    private void ApplyVisibility(float value)
    {
        canvasGroup.alpha = value;
        bool isClickable = value > 0.9f && isVisible && isOnScreen;
        canvasGroup.interactable = isClickable;
        canvasGroup.blocksRaycasts = isClickable;
        float scale = Mathf.Lerp(0.85f, 1f, value);
        rectTransform.localScale = new Vector3(scale, scale, 1f);
    }

    // Gửi yêu cầu tương tác cho Player; nếu được chấp nhận thì ẩn nút ngay để không bị click hai lần.
    private void HandleClick()
    {
        if (!isVisible || playerInteraction == null || !playerInteraction.RequestInteraction())
        {
            return;
        }

        Hide();
        ApplyVisibility(Mathf.Min(visibility, 0.89f));
    }
}
