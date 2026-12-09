using UnityEngine;

// Vùng nguy hiểm dạng Trigger: nhân vật chạm vào sẽ chết.
// Dùng chung cho bẫy (khối trượt, sàn dung nham) và DeathZone khi rơi khỏi map.
[RequireComponent(typeof(Collider))]
public class Hazard : MonoBehaviour
{
    [Tooltip("Lý do hiển thị trên màn hình Game Over.")]
    [SerializeField] private string deathReason = "You touched a hazard.";
    [Tooltip("Bật cho vùng rơi khỏi map: nhân vật dừng lại ngay và Game Over hiện sớm hơn để không nhìn vào khoảng không.")]
    [SerializeField] private bool isFallZone;

    // Đảm bảo collider luôn là Trigger khi thêm component trong Editor.
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    // CharacterController di chuyển bằng Move() vẫn nhận OnTriggerEnter với Trigger tĩnh hoặc có Rigidbody kinematic.
    private void OnTriggerEnter(Collider other)
    {
        TryKill(other);
    }

    // Phòng trường hợp nhân vật đã đứng sẵn trong vùng khi vùng được bật.
    private void OnTriggerStay(Collider other)
    {
        TryKill(other);
    }

    // Chỉ tác động lên Player; PlayerDeath tự bỏ qua nếu nhân vật đã chết.
    private void TryKill(Collider other)
    {
        if (other.TryGetComponent(out PlayerDeath playerDeath) && !playerDeath.IsDead)
        {
            playerDeath.Die(deathReason, isFallZone);
        }
    }
}
