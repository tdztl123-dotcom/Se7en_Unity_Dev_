using System.Collections;
using UnityEngine;
using UnityEngine.Events;

// Công tắc dùng một lần: khi được bấm sẽ lún nút, đổi màu đèn báo và gọi các đối tượng được liên kết.
public class SwitchController : Interactable
{
    [Header("Switch Visual")]
    [Tooltip("Phần nút bấm sẽ lún vào khi kích hoạt.")]
    [SerializeField] private Transform buttonVisual;
    [Tooltip("Hướng và quãng đường nút lún vào (không gian world).")]
    [SerializeField] private Vector3 pressOffset = new Vector3(0f, 0f, -0.06f);
    [SerializeField] private float pressDuration = 0.12f;
    [Tooltip("Đèn báo trạng thái của công tắc.")]
    [SerializeField] private Renderer indicatorRenderer;
    [SerializeField] private Material inactiveMaterial;
    [SerializeField] private Material activeMaterial;

    [Header("Linked Objects")]
    [Tooltip("Các hàm được gọi khi công tắc kích hoạt (mở cửa, nâng platform...). Cấu hình trong Inspector.")]
    [SerializeField] private UnityEvent onActivated;

    private bool isActivated;

    public bool IsActivated => isActivated;
    public override bool CanInteract => !isActivated;

    // Hiển thị màu đèn báo ban đầu (chưa kích hoạt).
    private void Start()
    {
        UpdateIndicator();
    }

    // Kích hoạt công tắc một lần duy nhất và gọi các đối tượng được liên kết.
    public override void Interact()
    {
        if (isActivated)
        {
            return;
        }

        isActivated = true;
        UpdateIndicator();
        if (buttonVisual != null)
        {
            StartCoroutine(PressButtonRoutine());
        }
        onActivated?.Invoke();
    }

    // Làm nút lún vào rồi giữ nguyên để người chơi thấy công tắc đã được dùng.
    private IEnumerator PressButtonRoutine()
    {
        Vector3 startPosition = buttonVisual.position;
        Vector3 endPosition = startPosition + pressOffset;
        float elapsed = 0f;
        while (elapsed < pressDuration)
        {
            elapsed += Time.deltaTime;
            buttonVisual.position = Vector3.Lerp(startPosition, endPosition, elapsed / pressDuration);
            yield return null;
        }
        buttonVisual.position = endPosition;
    }

    // Đổi vật liệu đèn báo theo trạng thái công tắc.
    private void UpdateIndicator()
    {
        if (indicatorRenderer == null)
        {
            return;
        }

        Material material = isActivated ? activeMaterial : inactiveMaterial;
        if (material != null)
        {
            indicatorRenderer.sharedMaterial = material;
        }
    }
}
