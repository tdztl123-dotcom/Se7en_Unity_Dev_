using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Phản hồi thị giác cho Button: phóng to nhẹ khi hover, thu nhỏ khi nhấn,
// và bỏ chọn sau khi click để phím Space không kích hoạt lại Button lần thứ hai.
[RequireComponent(typeof(Button))]
public class UIButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale = 1.05f;
    [SerializeField] private float pressedScale = 0.94f;
    [Tooltip("Tốc độ chuyển đổi kích thước.")]
    [SerializeField] private float animationSpeed = 18f;

    private Button button;
    private Vector3 baseScale;
    private bool isHovered;
    private bool isPressed;

    // Cache Button và đăng ký bỏ chọn sau khi click.
    private void Awake()
    {
        button = GetComponent<Button>();
        baseScale = transform.localScale;
        button.onClick.AddListener(ClearSelection);
    }

    private void OnDestroy()
    {
        button.onClick.RemoveListener(ClearSelection);
    }

    // Trả về kích thước gốc khi Button bị ẩn để lần hiện sau không bị kẹt trạng thái hover.
    private void OnDisable()
    {
        isHovered = false;
        isPressed = false;
        transform.localScale = baseScale;
    }

    // Nội suy kích thước theo trạng thái hover/pressed (dùng unscaledDeltaTime để vẫn chạy khi game tạm dừng).
    private void Update()
    {
        float targetScale = 1f;
        if (button.interactable)
        {
            targetScale = isPressed ? pressedScale : (isHovered ? hoverScale : 1f);
        }

        float blend = 1f - Mathf.Exp(-animationSpeed * Time.unscaledDeltaTime);
        transform.localScale = Vector3.Lerp(transform.localScale, baseScale * targetScale, blend);
    }

    public void OnPointerEnter(PointerEventData eventData) => isHovered = true;

    public void OnPointerExit(PointerEventData eventData)
    {
        isHovered = false;
        isPressed = false;
    }

    public void OnPointerDown(PointerEventData eventData) => isPressed = true;

    public void OnPointerUp(PointerEventData eventData) => isPressed = false;

    // Bỏ chọn Button trong EventSystem sau khi click.
    private void ClearSelection()
    {
        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }
}
