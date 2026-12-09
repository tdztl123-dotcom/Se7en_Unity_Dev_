using UnityEngine;

// Hiệu ứng nhẹ cho bề mặt nguy hiểm: trượt texture và nhấp nháy độ sáng để người chơi nhận ra vùng nguy hiểm.
[RequireComponent(typeof(Renderer))]
public class SurfaceAnimator : MonoBehaviour
{
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    [Tooltip("Tốc độ trượt texture theo trục U/V.")]
    [SerializeField] private Vector2 scrollSpeed = new Vector2(0.02f, 0.01f);
    [Tooltip("Tốc độ nhấp nháy độ sáng.")]
    [SerializeField] private float pulseSpeed = 1.5f;
    [Tooltip("Biên độ thay đổi độ sáng (0 = không nhấp nháy).")]
    [Range(0f, 1f)]
    [SerializeField] private float pulseAmount = 0.25f;

    private Material material;
    private Color baseEmission;
    private Vector2 offset;

    // Tạo bản sao vật liệu riêng để không sửa trực tiếp asset gốc khi chạy game.
    private void Awake()
    {
        material = GetComponent<Renderer>().material;
        baseEmission = material.HasProperty(EmissionColorId) ? material.GetColor(EmissionColorId) : Color.black;
    }

    // Cập nhật offset texture và cường độ phát sáng mỗi khung hình.
    private void Update()
    {
        offset += scrollSpeed * Time.deltaTime;
        material.mainTextureOffset = offset;
        if (pulseAmount > 0f)
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * pulseAmount;
            material.SetColor(EmissionColorId, baseEmission * pulse);
        }
    }

    // Giải phóng vật liệu đã tạo trong Awake.
    private void OnDestroy()
    {
        if (material != null)
        {
            Destroy(material);
        }
    }
}
