using UnityEngine;

// Camera bám sau xe: vị trí bám trực tiếp, hướng nhìn làm mượt.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 3f, -8f);
    public float rotationSmooth = 5f;

    float smoothYaw;
    Camera cam;
    CarController car;
    Transform lastTarget;

    void LateUpdate()
    {
        if (target == null) return;

        if (lastTarget != target)
        {
            smoothYaw = target.eulerAngles.y;
            lastTarget = target;
        }

        smoothYaw = Mathf.LerpAngle(smoothYaw, target.eulerAngles.y, rotationSmooth * Time.deltaTime);
        Quaternion yawRot = Quaternion.Euler(0f, smoothYaw, 0f);

        Vector3 desired = target.position + yawRot * offset;
        transform.position = desired;

        Vector3 lookPoint = target.position + yawRot * Vector3.forward * 5f + Vector3.up * 1f;
        transform.rotation = Quaternion.LookRotation(lookPoint - desired);

        // Càng chạy nhanh góc nhìn càng rộng -> cảm giác tốc độ
        if (cam == null) cam = GetComponent<Camera>();
        if (car == null || car.transform != target) car = target.GetComponent<CarController>();
        if (cam != null && car != null)
        {
            float fov = Mathf.Lerp(60f, 80f, Mathf.Clamp01(car.SpeedMs / 55f));
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, fov, 4f * Time.deltaTime);
        }
    }
}
