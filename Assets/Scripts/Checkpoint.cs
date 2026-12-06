using UnityEngine;

// Trigger đặt ngang đường đua. Chỉ xe người chơi (không phải AI) mới được tính.
public class Checkpoint : MonoBehaviour
{
    public int index;              // 0 = vạch xuất phát/đích
    public LapManager lapManager;

    void OnTriggerEnter(Collider other)
    {
        CarController car = other.GetComponentInParent<CarController>();
        if (car != null && !car.isAI && lapManager != null)
        {
            lapManager.OnCheckpointPassed(index);
        }
    }
}
