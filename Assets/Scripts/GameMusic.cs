using UnityEngine;

// Nhạc nền tự tạo bằng code (120 BPM, Am-F-C-G): trống, bass, arpeggio, pad. Không cần file âm thanh.
// Nhấn N để bật/tắt nhạc.
public class GameMusic : MonoBehaviour
{
    const int Rate = 22050;
    static GameMusic instance;
    static AudioClip clip;

    AudioSource src;
    bool muted;
    float targetVol = 0.28f;

    public static void Ensure()
    {
        if (instance != null) return;
        GameObject go = new GameObject("GameMusic");
        instance = go.AddComponent<GameMusic>();
        DontDestroyOnLoad(go);
    }

    // race = true: nhạc nhỏ hơn để nghe rõ tiếng động cơ
    public static void SetRace(bool race)
    {
        Ensure();
        instance.targetVol = race ? 0.16f : 0.28f;
    }

    void Start()
    {
        if (clip == null) clip = MakeMusic();
        src = gameObject.AddComponent<AudioSource>();
        src.clip = clip;
        src.loop = true;
        src.playOnAwake = false;
        src.spatialBlend = 0f;
        src.volume = 0f;
        src.Play();
    }

    void Update()
    {
        if (src == null) return;
        if (InputHelper.MusicKey()) muted = !muted;
        float t = muted ? 0f : targetVol;
        src.volume = Mathf.MoveTowards(src.volume, t, Time.deltaTime * 0.5f);
    }

    // ---------- Tổng hợp âm thanh ----------
    static readonly float[] BassH = { 1f, 0.5f, 0.25f };
    static readonly float[] LeadH = { 1f, 0.5f, 0.33f, 0.25f, 0.2f };
    static readonly float[] PadH = { 1f, 0.3f };

    static AudioClip MakeMusic()
    {
        float bpm = 120f;
        float beat = 60f / bpm;                 // 0.5 giây
        int beats = 32;                         // 8 ô nhịp
        int len = Mathf.RoundToInt(beats * beat * Rate);
        float[] buf = new float[len];
        System.Random rnd = new System.Random(5);

        // Hợp âm Am - F - C - G, mỗi hợp âm kéo dài 2 ô nhịp (8 phách)
        float[] roots = { 110.00f, 87.31f, 130.81f, 98.00f };
        float[][] chords =
        {
            new float[] { 220.00f, 261.63f, 329.63f },
            new float[] { 174.61f, 220.00f, 261.63f },
            new float[] { 261.63f, 329.63f, 392.00f },
            new float[] { 196.00f, 246.94f, 293.66f }
        };
        int[] arpIdx = { 0, 1, 2, 1 };

        for (int b = 0; b < beats; b++)
        {
            int chord = (b / 8) % 4;
            int bs = Mathf.RoundToInt(b * beat * Rate);
            int half = Mathf.RoundToInt(beat * 0.5f * Rate);

            // Pad: đầu mỗi hợp âm
            if (b % 8 == 0)
            {
                for (int n = 0; n < 3; n++)
                    Tone(buf, bs, beat * 8f, chords[chord][n], 0.07f, PadH, 0.15f, 0.6f);
            }

            Kick(buf, bs);
            if (b % 2 == 1) Snare(buf, bs, rnd);
            Hat(buf, bs, rnd, 0.06f);
            Hat(buf, bs + half, rnd, 0.14f);

            // Bass: 2 nốt móc đơn mỗi phách
            for (int e = 0; e < 2; e++)
            {
                float f = roots[chord] * ((e == 1 && b % 2 == 1) ? 2f : 1f);
                Tone(buf, bs + e * half, beat * 0.45f, f, 0.42f, BassH, 5f, 0f);
            }

            // Arpeggio: 4 nốt móc kép mỗi phách
            for (int s = 0; s < 4; s++)
            {
                float f = chords[chord][arpIdx[s]] * 2f;
                if (b % 4 >= 2 && s == 2) f *= 2f;
                int st = bs + Mathf.RoundToInt(s * beat * 0.25f * Rate);
                Tone(buf, st, beat * 0.25f, f, 0.16f, LeadH, 14f, 0f);
            }
        }

        float peak = 0.0001f;
        for (int i = 0; i < len; i++) peak = Mathf.Max(peak, Mathf.Abs(buf[i]));
        float g = 0.85f / peak;
        for (int i = 0; i < len; i++) buf[i] *= g;

        AudioClip c = AudioClip.Create("RaceMusic", len, 1, Rate, false);
        c.SetData(buf, 0);
        return c;
    }

    static void Tone(float[] buf, int start, float dur, float freq, float amp, float[] harm, float decay, float attack)
    {
        int n = Mathf.RoundToInt(dur * Rate);
        int len = buf.Length;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float env = Mathf.Exp(-decay * t);
            float a = attack > 0f ? Mathf.Min(1f, t / attack) : 1f;
            float rel = Mathf.Min(1f, (dur - t) / 0.01f);
            float s = 0f;
            for (int h = 0; h < harm.Length; h++)
                s += harm[h] * Mathf.Sin(2f * Mathf.PI * freq * (h + 1) * t);
            buf[(start + i) % len] += s * amp * env * a * rel;
        }
    }

    static void Kick(float[] buf, int start)
    {
        int n = Mathf.RoundToInt(0.25f * Rate);
        int len = buf.Length;
        float ph = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float f = 45f + 90f * Mathf.Exp(-t * 30f);
            ph += 2f * Mathf.PI * f / Rate;
            buf[(start + i) % len] += Mathf.Sin(ph) * Mathf.Exp(-t * 12f) * 0.9f;
        }
    }

    static void Snare(float[] buf, int start, System.Random rnd)
    {
        int n = Mathf.RoundToInt(0.2f * Rate);
        int len = buf.Length;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float noise = (float)(rnd.NextDouble() * 2.0 - 1.0);
            float s = noise * Mathf.Exp(-t * 18f) * 0.35f + Mathf.Sin(2f * Mathf.PI * 190f * t) * Mathf.Exp(-t * 25f) * 0.25f;
            buf[(start + i) % len] += s;
        }
    }

    static void Hat(float[] buf, int start, System.Random rnd, float amp)
    {
        int n = Mathf.RoundToInt(0.05f * Rate);
        int len = buf.Length;
        float prev = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / Rate;
            float noise = (float)(rnd.NextDouble() * 2.0 - 1.0);
            float hp = noise - prev;     // lọc thông cao đơn giản
            prev = noise;
            buf[(start + i) % len] += hp * Mathf.Exp(-t * 80f) * amp;
        }
    }
}
