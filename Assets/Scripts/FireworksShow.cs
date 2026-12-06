using UnityEngine;

// Bắn pháo hoa liên tục trước camera (dùng khi người chơi về nhất).
public class FireworksShow : MonoBehaviour
{
    float timer;
    Material sparkMat;
    static readonly Color[] palette =
    {
        new Color(1f, 0.25f, 0.25f), new Color(1f, 0.85f, 0.2f), new Color(0.3f, 0.8f, 1f),
        new Color(0.5f, 1f, 0.4f), new Color(1f, 0.45f, 0.9f), new Color(1f, 0.6f, 0.15f)
    };

    void Start()
    {
        sparkMat = MakeMaterial();
        timer = 0f;
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = Random.Range(0.15f, 0.45f);

        Camera cam = Camera.main;
        if (cam == null) return;
        Vector3 fwd = cam.transform.forward; fwd.y = 0f; fwd.Normalize();
        Vector3 right = cam.transform.right; right.y = 0f; right.Normalize();
        Vector3 pos = cam.transform.position + fwd * Random.Range(50f, 80f) + right * Random.Range(-40f, 40f);
        pos.y = Random.Range(14f, 34f);
        Burst(pos, palette[Random.Range(0, palette.Length)]);
    }

    void Burst(Vector3 pos, Color c)
    {
        GameObject go = new GameObject("Firework");
        go.transform.SetParent(transform, true);
        go.transform.position = pos;

        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        ParticleSystem.MainModule main = ps.main;
        main.duration = 1f;
        main.loop = false;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(1.3f, 2.1f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(10f, 18f);
        main.startSize = new ParticleSystem.MinMaxCurve(0.7f, 1.3f);
        main.startColor = Color.white;
        main.gravityModifier = 0.5f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 300;

        ParticleSystem.EmissionModule em = ps.emission;
        em.rateOverTime = 0f;
        em.SetBursts(new ParticleSystem.Burst[] { new ParticleSystem.Burst(0f, (short)150) });

        ParticleSystem.ShapeModule sh = ps.shape;
        sh.shapeType = ParticleSystemShapeType.Sphere;
        sh.radius = 0.2f;

        ParticleSystem.ColorOverLifetimeModule col = ps.colorOverLifetime;
        col.enabled = true;
        Gradient g = new Gradient();
        g.SetKeys(
            new GradientColorKey[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(c, 0.2f), new GradientColorKey(c, 1f) },
            new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 0.6f), new GradientAlphaKey(0f, 1f) });
        col.color = new ParticleSystem.MinMaxGradient(g);

        ParticleSystem.SizeOverLifetimeModule sz = ps.sizeOverLifetime;
        sz.enabled = true;
        sz.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0.2f));

        ParticleSystemRenderer pr = go.GetComponent<ParticleSystemRenderer>();
        pr.sharedMaterial = sparkMat;

        ps.Play();
        Destroy(go, 4f);
    }

    static Material MakeMaterial()
    {
        Shader sh = Shader.Find("Sprites/Default");
        if (sh == null) sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        Material m = new Material(sh);
        Texture2D tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
        for (int y = 0; y < 32; y++)
        {
            for (int x = 0; x < 32; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(15.5f, 15.5f)) / 15.5f;
                float a = Mathf.Clamp01(1f - d);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a * a));
            }
        }
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.Apply();
        m.mainTexture = tex;
        return m;
    }
}
