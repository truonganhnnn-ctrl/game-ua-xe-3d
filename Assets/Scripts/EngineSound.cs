using UnityEngine;

// Tiếng động cơ tự tạo bằng code (không cần file âm thanh):
// nhấn ga -> tiếng rú to và cao dần theo vòng tua, thả ga -> nhỏ và trầm xuống.
[RequireComponent(typeof(CarController))]
public class EngineSound : MonoBehaviour
{
    public bool spatial = false;       // true = âm thanh 3D (dùng cho xe AI: xa thì nhỏ)
    public float maxVolume = 0.55f;

    CarController car;
    AudioSource src;
    float rpm = 0.2f;                  // vòng tua 0..1
    float thr;                         // ga đã làm mượt 0..1
    static AudioClip clip;

    void Start()
    {
        car = GetComponent<CarController>();
        if (clip == null) clip = MakeEngineClip();

        src = gameObject.AddComponent<AudioSource>();
        src.clip = clip;
        src.loop = true;
        src.playOnAwake = false;
        src.spatialBlend = spatial ? 1f : 0f;
        src.rolloffMode = AudioRolloffMode.Linear;
        src.minDistance = 6f;
        src.maxDistance = 150f;
        src.dopplerLevel = 0.4f;
        src.volume = 0f;
        src.Play();
    }

    void Update()
    {
        float dt = Time.deltaTime;
        float speed = car.SpeedMs;

        // Ga: xe AI chưa được phép chạy thì chỉ nổ cầm chừng
        float target = (car.isAI && !car.canDrive) ? 0f : Mathf.Max(0f, car.throttleInput);
        thr = Mathf.MoveTowards(thr, target, (target > thr ? 5f : 2.5f) * dt);

        // Hộp số 6 cấp: trong mỗi số vòng tua tăng dần, lên số thì tụt xuống
        float gs = Mathf.Max(1f, car.maxSpeed / 6f);
        int gear = Mathf.Min(5, Mathf.FloorToInt(speed / gs));
        float inGear = Mathf.Clamp01((speed - gear * gs) / gs);
        float rpmSpeed = (gear == 0) ? Mathf.Lerp(0.2f, 1f, inGear) : Mathf.Lerp(0.5f, 1f, inGear);

        float targetRpm = rpmSpeed * (0.8f + 0.2f * thr);   // thả ga: vòng tua thấp hơn (phanh động cơ)
        if (speed < 3f) targetRpm = Mathf.Lerp(0.2f, 0.85f, thr);   // đứng yên: nhấn ga là rú
        targetRpm = Mathf.Clamp01(targetRpm);

        rpm = Mathf.Lerp(rpm, targetRpm, (targetRpm > rpm ? 7f : 3f) * dt);

        src.pitch = Mathf.Lerp(0.7f, 3.0f, rpm);
        src.volume = maxVolume * Mathf.Lerp(0.3f, 1f, thr) * Mathf.Lerp(0.6f, 1f, rpm);
    }

    // Tạo 1 giây âm thanh động cơ lặp liền mạch: nhiều họa âm + méo tiếng + rung nhẹ
    static AudioClip MakeEngineClip()
    {
        const int rate = 44100;
        float[] data = new float[rate];
        float f0 = 90f;   // 90 chu kỳ/giây -> khớp vòng lặp chính xác
        float[] amps = { 1f, 0.6f, 0.45f, 0.3f, 0.22f, 0.15f, 0.1f, 0.07f };

        float peak = 0.0001f;
        for (int i = 0; i < rate; i++)
        {
            float t = (float)i / rate;
            float s = 0f;
            for (int h = 1; h <= amps.Length; h++)
                s += amps[h - 1] * Mathf.Sin(2f * Mathf.PI * f0 * h * t);
            s *= 1f + 0.12f * Mathf.Sin(2f * Mathf.PI * 6f * t);   // rung nhẹ 6 Hz
            s = Mathf.Clamp(s * 0.9f, -1f, 1f);                    // méo tiếng cho giống động cơ
            data[i] = s;
            peak = Mathf.Max(peak, Mathf.Abs(s));
        }
        for (int i = 0; i < rate; i++) data[i] = data[i] / peak * 0.8f;

        AudioClip c = AudioClip.Create("EngineLoop", rate, 1, rate, false);
        c.SetData(data, 0);
        return c;
    }
}
