using System.Collections.Generic;
using UnityEngine;

// Cổ động viên nhún nhảy cổ vũ. Khi người chơi về nhất, đám đông nhảy mạnh hơn.
public class CrowdAnimator : MonoBehaviour
{
    public static float Excite = 1f;   // 1 = bình thường, lớn hơn = nhảy cuồng nhiệt

    class Fan
    {
        public Transform t;
        public float baseY, phase, speed, amp;
    }
    readonly List<Fan> fans = new List<Fan>();

    public void Add(Transform t, float baseY)
    {
        Fan f = new Fan();
        f.t = t;
        f.baseY = baseY;
        f.phase = Random.value * 6.28f;
        f.speed = Random.Range(4f, 7f);
        f.amp = Random.Range(0.15f, 0.4f);
        fans.Add(f);
    }

    void Start()
    {
        Excite = 1f;
    }

    void Update()
    {
        float time = Time.time;
        float spd = 0.8f + 0.2f * Excite;
        for (int i = 0; i < fans.Count; i++)
        {
            Fan f = fans[i];
            if (f.t == null) continue;
            Vector3 p = f.t.position;
            p.y = f.baseY + Mathf.Abs(Mathf.Sin(time * f.speed * spd + f.phase)) * f.amp * Excite;
            f.t.position = p;
        }
    }
}
