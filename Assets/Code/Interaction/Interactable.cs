using System.Collections.Generic;
using UnityEngine;

// Loại biểu tượng hiển thị trên nút tương tác.
public enum InteractionIcon
{
    Hand,
    Vent,
    Door,
    Switch
}

// Lớp cơ sở cho mọi đối tượng người chơi có thể tương tác (cửa, nắp thông gió, công tắc).
// Việc phát hiện Player và hiển thị UI được xử lý tập trung ở PlayerInteraction.
public abstract class Interactable : MonoBehaviour
{
    // Danh sách các đối tượng tương tác đang hoạt động, giúp PlayerInteraction không phải tìm kiếm mỗi khung hình.
    private static readonly List<Interactable> activeInteractables = new List<Interactable>();
    public static IReadOnlyList<Interactable> ActiveInteractables => activeInteractables;

    [Header("Interaction")]
    [Tooltip("Nội dung hiển thị cạnh biểu tượng, ví dụ: Open Vent.")]
    [SerializeField] private string interactionLabel = "Interact";
    [SerializeField] private InteractionIcon icon = InteractionIcon.Hand;
    [Tooltip("Vị trí đặt biểu tượng và dùng để đo khoảng cách. Nên đặt ở phía người chơi tiếp cận.")]
    [SerializeField] private Transform interactionPoint;
    [Tooltip("Khoảng cách tối đa để có thể tương tác (mét).")]
    [SerializeField] private float interactionRange = 2.5f;

    public string InteractionLabel => interactionLabel;
    public InteractionIcon Icon => icon;
    public float InteractionRange => interactionRange;
    public Vector3 InteractionPosition => interactionPoint != null ? interactionPoint.position : transform.position;

    // Đối tượng còn có thể tương tác hay không (ví dụ cửa đã mở thì không).
    public abstract bool CanInteract { get; }

    // Thực hiện chức năng chính của đối tượng.
    public abstract void Interact();

    protected virtual void OnEnable()
    {
        activeInteractables.Add(this);
    }

    protected virtual void OnDisable()
    {
        activeInteractables.Remove(this);
    }

    // Vẽ phạm vi tương tác trong Scene View để dễ chỉnh.
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.75f, 0.2f, 0.6f);
        Gizmos.DrawWireSphere(InteractionPosition, interactionRange);
    }
}
