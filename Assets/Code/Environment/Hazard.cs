using UnityEngine;

// Vùng Trigger gây chết, dùng chung cho dung nham, khối trượt và vùng rơi khỏi map.
[RequireComponent(typeof(Collider))]
public class Hazard : MonoBehaviour
{
    [Tooltip("Lý do hiển thị trên màn hình Game Over.")]
    [SerializeField] private string deathReason = "You touched a hazard.";
    [Tooltip("Bật cho vùng rơi khỏi map: nhân vật dừng lại ngay và Game Over hiện sớm hơn để không nhìn vào khoảng không.")]
    [SerializeField] private bool isFallZone;

    // Tự bật Trigger khi thêm component trong Editor.
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        TryKill(other);
    }

    // Bắt cả trường hợp vật nguy hiểm di chuyển vào chỗ nhân vật đang đứng.
    private void OnTriggerStay(Collider other)
    {
        TryKill(other);
    }

    // Chỉ tác động lên Player; PlayerDeath tự bỏ qua nếu đã chết.
    private void TryKill(Collider other)
    {
        if (other.TryGetComponent(out PlayerDeath playerDeath))
        {
            playerDeath.Die(deathReason, isFallZone);
        }
    }
}
