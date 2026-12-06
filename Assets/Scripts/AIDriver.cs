using UnityEngine;

// Xe đối thủ: chạy theo các waypoint, tự giảm tốc khi vào cua.
[RequireComponent(typeof(CarController))]
public class AIDriver : MonoBehaviour
{
    public Transform[] waypoints;
    public float reachDistance = 10f;
    [Range(0.3f, 1f)] public float skill = 0.8f;   // độ khó: càng cao chạy càng nhanh
    public float laneOffset = 0f;                  // lệch làn so với tim đường (m)

    int current;
    CarController car;

    void Awake()
    {
        car = GetComponent<CarController>();
        car.isAI = true;
    }

    static Vector3 Flat(Vector3 v)
    {
        v.y = 0f;
        return v;
    }

    void Update()
    {
        if (waypoints == null || waypoints.Length < 5) return;
        int n = waypoints.Length;
        Vector3 pos = transform.position;

        if (Flat(waypoints[current].position - pos).magnitude < reachDistance)
            current = (current + 1) % n;

        // Hướng lái về waypoint kế tiếp
        Transform target = waypoints[(current + 1) % n];
        Vector3 aim = target.position + target.right * laneOffset;
        float angle = Vector3.SignedAngle(Flat(transform.forward), Flat(aim - pos), Vector3.up);
        car.steerInput = Mathf.Clamp(angle / 20f, -1f, 1f);

        // Độ gắt của khúc cua phía trước -> tốc độ mục tiêu
        Vector3 d1 = Flat(waypoints[(current + 1) % n].position - waypoints[current].position);
        Vector3 d2 = Flat(waypoints[(current + 4) % n].position - waypoints[(current + 3) % n].position);
        float curve = Mathf.Abs(Vector3.SignedAngle(d1, d2, Vector3.up));
        float targetSpeed = Mathf.Lerp(car.maxSpeed, 18f, Mathf.Clamp01(curve / 35f)) * skill;

        float speed = car.SpeedMs;
        car.throttleInput = speed < targetSpeed ? Mathf.Clamp01((targetSpeed - speed) / 6f) : 0f;
        car.brakeInput = speed > targetSpeed + 4f;
    }
}
