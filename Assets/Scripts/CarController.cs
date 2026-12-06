using UnityEngine;

// Điều khiển xe F1 bằng WheelCollider. Dùng cho cả xe người chơi và xe AI.
[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    [Header("Wheel Meshes (model bánh xe)")]
    public Transform frontLeftMesh;
    public Transform frontRightMesh;
    public Transform rearLeftMesh;
    public Transform rearRightMesh;

    [Header("Thông số xe")]
    public float motorTorque = 1500f;
    public float brakeTorque = 1800f;
    public float maxSteerAngle = 30f;
    public float minSteerAngle = 1.5f;   // góc lái tối thiểu khi chạy rất nhanh
    public float steerSpeed = 4f;        // tốc độ đánh lái
    public float maxSpeed = 55f;         // m/s (~198 km/h)
    public float downforce = 2.5f;       // lực ép xuống đường (khí động học)
    public Vector3 centerOfMass = new Vector3(0f, 0.25f, 0f);

    [Header("Điều khiển (AIDriver ghi vào khi isAI = true)")]
    public bool isAI = false;
    public bool canDrive = true;         // false = xe bị khóa (đang đếm ngược / đã về đích)
    [HideInInspector] public float throttleInput;
    [HideInInspector] public float steerInput;
    [HideInInspector] public bool brakeInput;

    Rigidbody rb;
    float curSteer;

    public float SpeedMs { get { return GetVelocity().magnitude; } }
    public float SpeedKmh { get { return SpeedMs * 3.6f; } }

    Vector3 GetVelocity()
    {
        if (rb == null) return Vector3.zero;
#if UNITY_6000_0_OR_NEWER
        return rb.linearVelocity;
#else
        return rb.velocity;
#endif
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        rb.centerOfMass = centerOfMass;   // hạ trọng tâm để xe khó lật
    }

    void FixedUpdate()
    {
        if (!isAI)
        {
            throttleInput = InputHelper.Vertical();
            steerInput = InputHelper.Horizontal();
            brakeInput = InputHelper.Brake();
        }

        float v = throttleInput;
        float h = steerInput;
        bool hand = brakeInput;
        if (!canDrive) { v = 0f; h = 0f; hand = true; }

        Vector3 vel = GetVelocity();
        float speed = vel.magnitude;
        float fwd = Vector3.Dot(vel, transform.forward);

        float torque = 0f;
        float brake = 0f;
        if (hand)
        {
            brake = brakeTorque;
        }
        else if (v > 0.01f)
        {
            torque = (fwd < maxSpeed) ? v * motorTorque : 0f;
        }
        else if (v < -0.01f)
        {
            if (fwd > 1f) brake = brakeTorque * Mathf.Abs(v);                  // đang tiến -> phanh
            else torque = (fwd > -12f) ? v * motorTorque * 0.5f : 0f;           // đứng yên -> lùi
        }
        else
        {
            brake = brakeTorque * 0.1f;   // thả ga: phanh động cơ nhẹ
        }

        rearLeft.motorTorque = torque;
        rearRight.motorTorque = torque;
        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;

        // Lái: tốc độ càng cao góc lái tối đa càng nhỏ (tránh văng xe)
        curSteer = Mathf.MoveTowards(curSteer, h, steerSpeed * Time.fixedDeltaTime);
        float limit = Mathf.Clamp(Mathf.Rad2Deg * 45f / (speed * speed + 1f), minSteerAngle, maxSteerAngle);
        float angle = curSteer * limit;
        frontLeft.steerAngle = angle;
        frontRight.steerAngle = angle;

        // Lực ép xuống mặt đường, tăng theo bình phương tốc độ
        rb.AddForce(-transform.up * speed * speed * downforce);

        UpdateWheelPose(frontLeft, frontLeftMesh);
        UpdateWheelPose(frontRight, frontRightMesh);
        UpdateWheelPose(rearLeft, rearLeftMesh);
        UpdateWheelPose(rearRight, rearRightMesh);
    }

    void UpdateWheelPose(WheelCollider col, Transform mesh)
    {
        if (col == null || mesh == null) return;
        Vector3 pos;
        Quaternion rot;
        col.GetWorldPose(out pos, out rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }
}
