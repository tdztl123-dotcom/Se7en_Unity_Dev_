using UnityEngine;

// Điểm kết thúc màn chơi: khi Player đi vào Trigger thì hoàn thành Level.
[RequireComponent(typeof(Collider))]
public class FinishZone : MonoBehaviour
{
    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    // GameManager tự chặn việc hoàn thành nhiều lần hoặc hoàn thành sau khi đã chết.
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManager.Instance != null)
        {
            GameManager.Instance.CompleteLevel();
        }
    }
}
