using System.Collections.Generic;
using UnityEngine;

public class MapDef
{
    public string name, desc;
    public float a, b;          // bán trục elip của đường đua (m)
    public int laps;
    public int trees;
    public Color ground, road1, road2, wall1, wall2, trunk, leaf, light, fog, sky;
}

public class CarSpec
{
    public string name, desc;
    public Color color;
    public float torque, maxSpeed, downforce, minSteer, steerSpeed;
    public float statSpeed, statAccel, statHandling;   // 0..1 để hiển thị trong menu
}

// Dựng toàn bộ game khi bấm Play: menu chọn map/xe, đường đua, xe F1, xe AI, checkpoint, camera, HUD.
// Không cần kéo thả gì trong Unity. Muốn tắt: xóa file này.
public static class GameBootstrap
{
    // ===== Chỉnh model xe (khi dùng model tải từ Asset Store, đặt tên "F1Body" trong Assets/Resources) =====
    public static Vector3 ModelEuler = new Vector3(0f, 0f, 0f);   // xoay model sao cho ĐẦU XE hướng về +Z (trục xanh dương)
    public static float ModelScale = 1f;                          // phóng to / thu nhỏ (xe F1 dài khoảng 5 m)
    public static Vector3 ModelOffset = Vector3.zero;             // dịch model (y: nâng lên / hạ xuống)
    public static bool ModelKeepMaterials = false;                // true = giữ nguyên material/texture của model tải về

    // ===== Danh sách map =====
    public static readonly MapDef[] Maps =
    {
        new MapDef {
            name = "Thảo Nguyên", desc = "Đường oval cổ điển với các khúc cua rộng. Phù hợp để làm quen với xe.",
            a = 300f, b = 170f, laps = 3, trees = 150,
            ground = new Color(0.22f, 0.45f, 0.20f), road1 = new Color(0.20f, 0.20f, 0.22f), road2 = new Color(0.24f, 0.24f, 0.26f),
            wall1 = new Color(0.85f, 0.10f, 0.10f), wall2 = Color.white,
            trunk = new Color(0.35f, 0.22f, 0.10f), leaf = new Color(0.10f, 0.35f, 0.12f), light = Color.white,
            fog = new Color(0.72f, 0.82f, 0.92f), sky = new Color(0.5f, 0.5f, 0.5f) },
        new MapDef {
            name = "Sa Mạc Nắng", desc = "Đường dài giữa sa mạc với những đoạn thẳng dài, cho phép chạy tốc độ rất cao.",
            a = 380f, b = 200f, laps = 3, trees = 40,
            ground = new Color(0.83f, 0.70f, 0.42f), road1 = new Color(0.28f, 0.25f, 0.22f), road2 = new Color(0.32f, 0.29f, 0.25f),
            wall1 = new Color(0.95f, 0.55f, 0.10f), wall2 = Color.white,
            trunk = new Color(0.45f, 0.30f, 0.15f), leaf = new Color(0.45f, 0.50f, 0.20f), light = new Color(1f, 0.90f, 0.72f),
            fog = new Color(0.93f, 0.82f, 0.65f), sky = new Color(0.75f, 0.60f, 0.40f) },
        new MapDef {
            name = "Núi Tuyết", desc = "Đường nhỏ gọn trên núi tuyết với nhiều khúc cua liên tục, cần giữ xe thật ổn định.",
            a = 240f, b = 190f, laps = 4, trees = 130,
            ground = new Color(0.90f, 0.93f, 0.97f), road1 = new Color(0.17f, 0.18f, 0.20f), road2 = new Color(0.21f, 0.22f, 0.24f),
            wall1 = new Color(0.15f, 0.40f, 0.90f), wall2 = Color.white,
            trunk = new Color(0.30f, 0.20f, 0.12f), leaf = new Color(0.78f, 0.90f, 0.84f), light = new Color(0.82f, 0.90f, 1f),
            fog = new Color(0.88f, 0.92f, 0.97f), sky = new Color(0.6f, 0.65f, 0.75f) }
    };

    // ===== Danh sách xe =====
    public static readonly CarSpec[] Cars =
    {
        new CarSpec { name = "Red Falcon", desc = "Cân bằng giữa tốc độ, tăng tốc và độ bám.",
            color = new Color(0.85f, 0.08f, 0.08f), torque = 1500f, maxSpeed = 55f, downforce = 2.5f, minSteer = 1.5f, steerSpeed = 4f,
            statSpeed = 0.6f, statAccel = 0.6f, statHandling = 0.6f },
        new CarSpec { name = "Blue Comet", desc = "Tốc độ tối đa cao nhất, nhưng tăng tốc chậm hơn.",
            color = new Color(0.10f, 0.30f, 0.90f), torque = 1400f, maxSpeed = 62f, downforce = 2.8f, minSteer = 1.3f, steerSpeed = 4f,
            statSpeed = 0.95f, statAccel = 0.5f, statHandling = 0.5f },
        new CarSpec { name = "Yellow Bee", desc = "Tăng tốc cực nhanh khi ra khỏi cua, tốc độ tối đa thấp hơn.",
            color = new Color(0.95f, 0.80f, 0.10f), torque = 1900f, maxSpeed = 52f, downforce = 2.3f, minSteer = 1.5f, steerSpeed = 4f,
            statSpeed = 0.5f, statAccel = 0.95f, statHandling = 0.6f },
        new CarSpec { name = "Green Viper", desc = "Bám đường rất tốt, dễ vào cua ở tốc độ cao.",
            color = new Color(0.10f, 0.70f, 0.50f), torque = 1500f, maxSpeed = 54f, downforce = 3.5f, minSteer = 2.0f, steerSpeed = 5f,
            statSpeed = 0.55f, statAccel = 0.6f, statHandling = 0.95f }
    };

    public static int MapIndex = 0;
    public static int CarIndex = 0;
    public static int LapCount = 3;     // số vòng người chơi chọn (1-3)

    // Thông số đường đua hiện tại
    public static float A = 300f;
    public static float B = 170f;
    public const float RoadWidth = 16f;
    static int N = 140;
    static int Laps = 3;
    const int CheckpointCount = 5;

    static GameObject root;
    static GameObject menuObj;
    static readonly Dictionary<Color, Material> mats = new Dictionary<Color, Material>();
    static readonly Dictionary<Color, Material> carMats = new Dictionary<Color, Material>();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void AutoStart()
    {
        ShowMenu();
    }

    public static void ShowMenu()
    {
        if (root != null) Object.Destroy(root);
        if (menuObj != null) Object.Destroy(menuObj);
        mats.Clear();
        carMats.Clear();
        GameMusic.SetRace(false);
        GraphicsBoost.Apply(Color.white, false, new Color(0.5f, 0.55f, 0.6f), new Color(0.5f, 0.5f, 0.5f));
        menuObj = new GameObject("GameMenu");
        menuObj.AddComponent<GameMenu>();
    }

    public static void StartRace(int map, int car, int laps)
    {
        MapIndex = map;
        CarIndex = car;
        LapCount = laps;
        if (menuObj != null) Object.Destroy(menuObj);
        if (root != null) Object.Destroy(root);
        Build();
    }

    public static void Rebuild()
    {
        StartRace(MapIndex, CarIndex, LapCount);
    }

    // ---------- Hàm toán học đường đua (hình elip) ----------
    public static Vector3 Center(float th) { return new Vector3(A * Mathf.Cos(th), 0f, B * Mathf.Sin(th)); }
    public static Vector3 Tangent(float th) { return new Vector3(-A * Mathf.Sin(th), 0f, B * Mathf.Cos(th)).normalized; }
    static Vector3 RightOf(Vector3 t) { return Vector3.Cross(Vector3.up, t); }

    public static float Perimeter(float a, float b)
    {
        return Mathf.PI * (3f * (a + b) - Mathf.Sqrt((3f * a + b) * (a + 3f * b)));
    }

    // ---------- Tiện ích ----------
    public static Material Mat(Color c)
    {
        Material m;
        if (mats.TryGetValue(c, out m) && m != null) return m;
        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        if (sh == null) sh = Shader.Find("Sprites/Default");
        m = new Material(sh);
        m.color = c;
        if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", c);
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.2f);
        mats[c] = m;
        return m;
    }

    // Sơn xe bóng, hơi kim loại
    public static Material CarMat(Color c)
    {
        Material m;
        if (carMats.TryGetValue(c, out m) && m != null) return m;
        m = new Material(Mat(c));
        if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", 0.85f);
        if (m.HasProperty("_Metallic")) m.SetFloat("_Metallic", 0.6f);
        carMats[c] = m;
        return m;
    }

    static GameObject Glossy(GameObject g, Color c)
    {
        g.GetComponent<Renderer>().sharedMaterial = CarMat(c);
        return g;
    }

    public static GameObject Prim(PrimitiveType type, Transform parent, Vector3 localPos, Vector3 localScale, Color c, bool keepCollider)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        if (!keepCollider)
        {
            Collider col = g.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
        }
        g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localScale = localScale;
        g.GetComponent<Renderer>().sharedMaterial = Mat(c);
        return g;
    }

    // ---------- Dựng cuộc đua ----------
    static void Build()
    {
        MapDef map = Maps[MapIndex];
        A = map.a;
        B = map.b;
        Laps = LapCount;
        GameMusic.SetRace(true);
        N = Mathf.Clamp(Mathf.RoundToInt(Perimeter(A, B) / 11f), 100, 220);

        mats.Clear();
        carMats.Clear();
        Random.InitState(7);
        GraphicsBoost.Apply(map.light, true, map.fog, map.sky);
        root = new GameObject("RaceRoot");

        BuildGround(map);
        BuildTrack(map);
        BuildStartGate(map);
        BuildTrees(map);
        BuildCrowd(map);
        Transform[] wps = BuildWaypoints();

        GameObject gm = new GameObject("GameManager");
        gm.transform.SetParent(root.transform);
        LapManager lm = gm.AddComponent<LapManager>();
        lm.totalCheckpoints = CheckpointCount;
        lm.totalLaps = Laps;

        BuildCheckpoints(lm);

        // 3 xe AI mang màu của 3 xe còn lại, người chơi xuất phát hạng 4
        List<Color> aiColors = new List<Color>();
        for (int i = 0; i < Cars.Length; i++)
            if (i != CarIndex) aiColors.Add(Cars[i].color);
        float[] skills = { 0.88f, 0.82f, 0.76f };
        float[] lanes = { -2f, 2f, 0f };
        for (int i = 0; i < 3; i++)
        {
            CarController ai = SpawnCar("AI_Car_" + (i + 1), i, aiColors[i % aiColors.Count], true, wps, skills[i], lanes[i], Cars[0]);
            lm.aiCars.Add(ai);
        }
        CarController player = SpawnCar("PlayerCar", 3, Cars[CarIndex].color, false, wps, 1f, 0f, Cars[CarIndex]);
        player.gameObject.tag = "Player";
        lm.player = player;

        SetupCamera(player);
    }

    static void BuildGround(MapDef map)
    {
        GameObject g = Prim(PrimitiveType.Cube, root.transform, new Vector3(0f, -0.55f, 0f),
            new Vector3(3000f, 1f, 3000f), map.ground, true);
        g.name = "Ground";
    }

    static void BuildTrack(MapDef map)
    {
        Transform tr = new GameObject("Track").transform;
        tr.SetParent(root.transform);
        float off = RoadWidth * 0.5f + 0.4f;

        for (int i = 0; i < N; i++)
        {
            float th0 = 2f * Mathf.PI * i / N;
            float th1 = 2f * Mathf.PI * (i + 1) / N;
            Vector3 p0 = Center(th0);
            Vector3 p1 = Center(th1);
            Vector3 mid = (p0 + p1) * 0.5f;
            Vector3 dir = p1 - p0;
            float len = dir.magnitude;
            dir /= len;
            Quaternion rot = Quaternion.LookRotation(dir);
            Vector3 right = RightOf(dir);

            Color roadCol = (i % 2 == 0) ? map.road1 : map.road2;
            GameObject road = Prim(PrimitiveType.Cube, tr, mid + Vector3.down * 0.2f,
                new Vector3(RoadWidth, 0.4f, len * 1.15f), roadCol, true);
            road.transform.rotation = rot;

            // Vạch kẻ: tim đường nét đứt + hai vạch biên
            if (i % 2 == 0)
            {
                GameObject dash = Prim(PrimitiveType.Cube, tr, mid + Vector3.up * 0.012f,
                    new Vector3(0.35f, 0.02f, len * 0.6f), Color.white, false);
                dash.transform.rotation = rot;
            }
            float edge = RoadWidth * 0.5f - 0.6f;
            GameObject el = Prim(PrimitiveType.Cube, tr, mid - right * edge + Vector3.up * 0.012f,
                new Vector3(0.3f, 0.02f, len * 1.1f), Color.white, false);
            el.transform.rotation = rot;
            GameObject er = Prim(PrimitiveType.Cube, tr, mid + right * edge + Vector3.up * 0.012f,
                new Vector3(0.3f, 0.02f, len * 1.1f), Color.white, false);
            er.transform.rotation = rot;

            Color wallCol = (i % 2 == 0) ? map.wall1 : map.wall2;
            GameObject wl = Prim(PrimitiveType.Cube, tr, mid - right * off + Vector3.up,
                new Vector3(0.8f, 2f, len * 1.15f), wallCol, true);
            wl.transform.rotation = rot;
            GameObject wr = Prim(PrimitiveType.Cube, tr, mid + right * off + Vector3.up,
                new Vector3(0.8f, 2f, len * 1.15f), wallCol, true);
            wr.transform.rotation = rot;
        }
    }

    static void BuildStartGate(MapDef map)
    {
        Vector3 p = Center(0f);
        Vector3 t = Tangent(0f);
        Vector3 r = RightOf(t);
        Quaternion rot = Quaternion.LookRotation(t);

        GameObject line = Prim(PrimitiveType.Cube, root.transform, p + Vector3.up * 0.03f,
            new Vector3(RoadWidth, 0.06f, 1.5f), Color.white, false);
        line.transform.rotation = rot;
        line.name = "StartLine";

        float side = RoadWidth * 0.5f + 1.4f;
        GameObject p1 = Prim(PrimitiveType.Cube, root.transform, p + r * side + Vector3.up * 3.5f,
            new Vector3(0.8f, 7f, 0.8f), new Color(0.3f, 0.3f, 0.33f), false);
        p1.transform.rotation = rot;
        GameObject p2 = Prim(PrimitiveType.Cube, root.transform, p - r * side + Vector3.up * 3.5f,
            new Vector3(0.8f, 7f, 0.8f), new Color(0.3f, 0.3f, 0.33f), false);
        p2.transform.rotation = rot;
        // Khán đài bên ngoài vạch xuất phát
        Color stand = new Color(0.42f, 0.42f, 0.46f);
        GameObject s1 = Prim(PrimitiveType.Cube, root.transform, p + r * (RoadWidth * 0.5f + 16f) + Vector3.up * 2f,
            new Vector3(10f, 4f, 44f), stand, false);
        s1.transform.rotation = rot;
        GameObject s2 = Prim(PrimitiveType.Cube, root.transform, p + r * (RoadWidth * 0.5f + 20f) + Vector3.up * 5f,
            new Vector3(6f, 2f, 44f), stand * 0.85f, false);
        s2.transform.rotation = rot;
        GameObject s3 = Prim(PrimitiveType.Cube, root.transform, p + r * (RoadWidth * 0.5f + 11.2f) + Vector3.up * 1.2f,
            new Vector3(0.6f, 2.4f, 44f), map.wall1, false);
        s3.transform.rotation = rot;

        GameObject bar = Prim(PrimitiveType.Cube, root.transform, p + Vector3.up * 7.2f,
            new Vector3(RoadWidth + 3.6f, 1.1f, 1.2f), map.wall1, false);
        bar.transform.rotation = rot;
    }

    static void BuildTrees(MapDef map)
    {
        Transform tr = new GameObject("Trees").transform;
        tr.SetParent(root.transform);

        for (int i = 0; i < map.trees; i++)
        {
            float th = Random.Range(0f, 2f * Mathf.PI);
            Vector3 c = Center(th);
            Vector3 r = RightOf(Tangent(th));
            float off = RoadWidth * 0.5f + 14f + Random.Range(0f, 90f);
            if (Random.value < 0.25f) off = -(RoadWidth * 0.5f + 12f + Random.Range(0f, 35f));
            float s = Random.Range(0.8f, 1.5f);

            GameObject t = new GameObject("Tree");
            t.transform.SetParent(tr, false);
            t.transform.position = c + r * off;
            Prim(PrimitiveType.Cylinder, t.transform, new Vector3(0f, 1.5f * s, 0f),
                new Vector3(0.6f * s, 1.5f * s, 0.6f * s), map.trunk, false);
            Prim(PrimitiveType.Sphere, t.transform, new Vector3(0f, 4.2f * s, 0f),
                new Vector3(4f * s, 4f * s, 4f * s), map.leaf, false);
            Prim(PrimitiveType.Sphere, t.transform, new Vector3(0.4f * s, 5.9f * s, 0.2f * s),
                new Vector3(2.8f * s, 2.8f * s, 2.8f * s), map.leaf * 1.15f, false);
        }
    }

    // ---------- Cổ động viên ----------
    static void BuildCrowd(MapDef map)
    {
        Transform tr = new GameObject("Crowd").transform;
        tr.SetParent(root.transform);
        CrowdAnimator anim = tr.gameObject.AddComponent<CrowdAnimator>();

        Color[] shirts =
        {
            new Color(0.90f, 0.15f, 0.15f), new Color(0.15f, 0.35f, 0.90f), new Color(0.95f, 0.80f, 0.15f),
            new Color(0.20f, 0.75f, 0.40f), new Color(0.95f, 0.95f, 0.95f), new Color(0.95f, 0.50f, 0.10f),
            new Color(0.70f, 0.20f, 0.80f), new Color(0.10f, 0.10f, 0.12f)
        };
        Color[] skins =
        {
            new Color(0.96f, 0.80f, 0.66f), new Color(0.85f, 0.65f, 0.48f),
            new Color(0.65f, 0.45f, 0.32f), new Color(0.42f, 0.28f, 0.20f)
        };
        Color stand = new Color(0.40f, 0.40f, 0.44f);

        int clusters = 10;     // số cụm khán giả quanh đường đua
        int segsPer = 4;       // mỗi cụm dài khoảng 4 đoạn đường
        float d0 = RoadWidth * 0.5f + 3.5f;

        for (int c = 0; c < clusters; c++)
        {
            int startSeg = c * N / clusters + 3;
            for (int side = -1; side <= 1; side += 2)
            {
                if (side < 0 && c % 2 == 1) continue;   // phía trong chỉ đặt ở một nửa số cụm

                // Bậc khán đài cho hàng sau
                for (int k = 0; k < segsPer; k++)
                {
                    int i = (startSeg + k) % N;
                    float th0 = 2f * Mathf.PI * i / N;
                    float th1 = 2f * Mathf.PI * (i + 1) / N;
                    Vector3 p0 = Center(th0);
                    Vector3 p1 = Center(th1);
                    Vector3 mid = (p0 + p1) * 0.5f;
                    Vector3 dir = p1 - p0;
                    float len = dir.magnitude;
                    dir /= len;
                    Vector3 outward = RightOf(dir) * side;
                    GameObject step = Prim(PrimitiveType.Cube, tr, mid + outward * (d0 + 3.4f) + Vector3.up * 0.6f,
                        new Vector3(3.4f, 1.2f, len * 1.15f), stand, false);
                    step.transform.rotation = Quaternion.LookRotation(dir);
                }

                // Người: 2 hàng
                int count = segsPer * 3;
                for (int k = 0; k < count; k++)
                {
                    float th = 2f * Mathf.PI * (startSeg + (k + 0.5f) / 3f) / N;
                    Vector3 cpos = Center(th);
                    Vector3 tan = Tangent(th);
                    Vector3 outward = RightOf(tan) * side;
                    for (int row = 0; row < 2; row++)
                    {
                        float off = (row == 0) ? d0 + 0.6f : d0 + 3.6f;
                        Vector3 pos = cpos + outward * (off + Random.Range(-0.3f, 0.3f)) + tan * Random.Range(-0.5f, 0.5f);
                        pos.y = (row == 0) ? 0f : 1.2f;
                        MakeFan(tr, anim, pos, shirts[Random.Range(0, shirts.Length)],
                            skins[Random.Range(0, skins.Length)], Random.value < 0.2f);
                    }
                }
            }
        }
    }

    static void MakeFan(Transform parent, CrowdAnimator anim, Vector3 pos, Color shirt, Color skin, bool flag)
    {
        GameObject fan = new GameObject("Fan");
        fan.transform.SetParent(parent, false);
        fan.transform.position = pos;
        fan.transform.localScale = Vector3.one * Random.Range(1.3f, 1.6f);
        Prim(PrimitiveType.Capsule, fan.transform, new Vector3(0f, 0.45f, 0f), new Vector3(0.5f, 0.45f, 0.5f), shirt, false);   // thân
        Prim(PrimitiveType.Sphere, fan.transform, new Vector3(0f, 1.07f, 0f), new Vector3(0.32f, 0.32f, 0.32f), skin, false);   // đầu
        if (flag)
        {
            Prim(PrimitiveType.Cylinder, fan.transform, new Vector3(0.4f, 1.0f, 0f), new Vector3(0.04f, 0.8f, 0.04f),
                new Color(0.6f, 0.6f, 0.6f), false);                                                                              // cán cờ
            Prim(PrimitiveType.Cube, fan.transform, new Vector3(0.68f, 1.65f, 0f), new Vector3(0.55f, 0.3f, 0.03f), shirt, false); // lá cờ
        }
        anim.Add(fan.transform, pos.y);
    }

    static Transform[] BuildWaypoints()
    {
        Transform parent = new GameObject("Waypoints").transform;
        parent.SetParent(root.transform);
        Transform[] arr = new Transform[N];
        for (int i = 0; i < N; i++)
        {
            float th = 2f * Mathf.PI * i / N;
            GameObject g = new GameObject("WP_" + i);
            g.transform.SetParent(parent, false);
            g.transform.position = Center(th);
            g.transform.rotation = Quaternion.LookRotation(Tangent(th));
            arr[i] = g.transform;
        }
        return arr;
    }

    static void BuildCheckpoints(LapManager lm)
    {
        for (int i = 0; i < CheckpointCount; i++)
        {
            float th = 2f * Mathf.PI * i / CheckpointCount;
            GameObject g = new GameObject("Checkpoint_" + i);
            g.transform.SetParent(root.transform);
            g.transform.position = Center(th) + Vector3.up * 3f;
            g.transform.rotation = Quaternion.LookRotation(Tangent(th));
            BoxCollider bc = g.AddComponent<BoxCollider>();
            bc.isTrigger = true;
            bc.size = new Vector3(RoadWidth, 6f, 3f);
            Checkpoint cp = g.AddComponent<Checkpoint>();
            cp.index = i;
            cp.lapManager = lm;
        }
    }

    // ---------- Xe F1 ----------
    static readonly Vector3[] WheelPos =
    {
        new Vector3(-0.95f, 0.35f, 1.7f),    // 0 = trước trái
        new Vector3(0.95f, 0.35f, 1.7f),     // 1 = trước phải
        new Vector3(-0.95f, 0.35f, -1.7f),   // 2 = sau trái
        new Vector3(0.95f, 0.35f, -1.7f)     // 3 = sau phải
    };

    // Thân xe: dùng model Resources/F1Body nếu có, không thì ghép từ khối cơ bản
    static void BuildBody(Transform t, Color color)
    {
        Color dark = new Color(0.07f, 0.07f, 0.07f);
        GameObject modelPrefab = Resources.Load<GameObject>("F1Body");
        if (modelPrefab != null)
        {
            GameObject body = Object.Instantiate(modelPrefab, t);
            body.name = "F1Body";
            body.transform.localPosition = ModelOffset;
            body.transform.localRotation = Quaternion.Euler(ModelEuler);
            body.transform.localScale = Vector3.one * ModelScale;
            foreach (Collider mc in body.GetComponentsInChildren<Collider>()) Object.Destroy(mc);
            if (!ModelKeepMaterials)
            {
                foreach (Renderer r in body.GetComponentsInChildren<Renderer>())
                {
                    Material[] ms = r.sharedMaterials;
                    for (int m = 0; m < ms.Length; m++)
                        ms[m] = (m == 0) ? CarMat(color) : (m == 1 ? Mat(dark) : Mat(Color.white));   // thân / carbon / mũ
                    r.sharedMaterials = ms;
                }
            }
        }
        else
        {
            Glossy(Prim(PrimitiveType.Cube, t, new Vector3(0f, 0.5f, 0f), new Vector3(0.9f, 0.35f, 3.6f), color, false), color);          // thân
            Glossy(Prim(PrimitiveType.Cube, t, new Vector3(0f, 0.42f, 2.4f), new Vector3(0.5f, 0.25f, 1.6f), color, false), color);       // mũi
            Prim(PrimitiveType.Cube, t, new Vector3(0f, 0.25f, 3.1f), new Vector3(2.0f, 0.06f, 0.5f), dark, false);        // cánh trước
            Prim(PrimitiveType.Cube, t, new Vector3(0f, 0.95f, -2.0f), new Vector3(1.5f, 0.08f, 0.5f), dark, false);       // cánh sau
            Prim(PrimitiveType.Cube, t, new Vector3(0f, 0.7f, -1.9f), new Vector3(0.1f, 0.5f, 0.3f), dark, false);         // trụ cánh sau
            Prim(PrimitiveType.Cube, t, new Vector3(0.75f, 0.8f, -2.0f), new Vector3(0.06f, 0.6f, 0.6f), dark, false);
            Prim(PrimitiveType.Cube, t, new Vector3(-0.75f, 0.8f, -2.0f), new Vector3(0.06f, 0.6f, 0.6f), dark, false);
            Glossy(Prim(PrimitiveType.Cube, t, new Vector3(0.7f, 0.45f, -0.2f), new Vector3(0.5f, 0.35f, 1.6f), color, false), color);    // sườn xe
            Glossy(Prim(PrimitiveType.Cube, t, new Vector3(-0.7f, 0.45f, -0.2f), new Vector3(0.5f, 0.35f, 1.6f), color, false), color);
            Prim(PrimitiveType.Sphere, t, new Vector3(0f, 0.8f, 0.3f), new Vector3(0.45f, 0.4f, 0.6f), Color.white, false); // mũ tay đua
        }
    }

    static Transform MakeWheelVisual(Transform parent, string name, Vector3 localPos)
    {
        GameObject pivot = new GameObject(name);
        pivot.transform.SetParent(parent, false);
        pivot.transform.localPosition = localPos;
        GameObject tyre = Prim(PrimitiveType.Cylinder, pivot.transform, Vector3.zero,
            new Vector3(0.7f, 0.2f, 0.7f), new Color(0.07f, 0.07f, 0.07f), false);
        tyre.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        GameObject hub = Prim(PrimitiveType.Cylinder, pivot.transform, Vector3.zero,
            new Vector3(0.42f, 0.205f, 0.42f), new Color(0.75f, 0.75f, 0.78f), false);   // mâm bánh
        hub.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
        return pivot.transform;
    }

    // Xe chỉ để xem trong menu (không có vật lý)
    public static void BuildCarPreview(Transform parent, Color color)
    {
        BuildBody(parent, color);
        for (int i = 0; i < 4; i++) MakeWheelVisual(parent, "Wheel_" + i, WheelPos[i]);
    }

    static CarController SpawnCar(string name, int slot, Color color, bool ai, Transform[] wps, float skill, float lane, CarSpec spec)
    {
        int row = slot / 2;
        float side = (slot % 2 == 0) ? -1f : 1f;
        float dist = 10f + row * 12f;
        float th = -dist / B;                  // |dC/dθ| tại θ=0 bằng B
        Vector3 pos = Center(th) + RightOf(Tangent(th)) * side * 3.5f + Vector3.up * 0.6f;

        GameObject car = new GameObject(name);
        car.transform.SetParent(root.transform);
        car.transform.SetPositionAndRotation(pos, Quaternion.LookRotation(Tangent(th)));

        Rigidbody rb = car.AddComponent<Rigidbody>();
        rb.mass = 800f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        BoxCollider bc = car.AddComponent<BoxCollider>();
        bc.center = new Vector3(0f, 0.5f, 0.6f);
        bc.size = new Vector3(2.3f, 0.5f, 5.2f);

        Transform t = car.transform;
        BuildBody(t, color);

        WheelCollider[] wcs = new WheelCollider[4];
        Transform[] meshes = new Transform[4];
        for (int i = 0; i < 4; i++)
        {
            GameObject wcObj = new GameObject("WheelCollider_" + i);
            wcObj.transform.SetParent(t, false);
            wcObj.transform.localPosition = new Vector3(WheelPos[i].x, 0.5f, WheelPos[i].z);
            WheelCollider wc = wcObj.AddComponent<WheelCollider>();
            wc.radius = 0.35f;
            wc.mass = 20f;
            wc.suspensionDistance = 0.3f;
            JointSpring sp = wc.suspensionSpring;
            sp.spring = 35000f;
            sp.damper = 3500f;
            sp.targetPosition = 0.5f;
            wc.suspensionSpring = sp;
            WheelFrictionCurve ff = wc.forwardFriction;
            ff.stiffness = 2f;
            wc.forwardFriction = ff;
            WheelFrictionCurve sf = wc.sidewaysFriction;
            sf.stiffness = 2.2f;
            wc.sidewaysFriction = sf;
            wcs[i] = wc;

            meshes[i] = MakeWheelVisual(t, "Wheel_" + i, WheelPos[i]);
        }

        CarController cc = car.AddComponent<CarController>();
        cc.frontLeft = wcs[0]; cc.frontRight = wcs[1]; cc.rearLeft = wcs[2]; cc.rearRight = wcs[3];
        cc.frontLeftMesh = meshes[0]; cc.frontRightMesh = meshes[1];
        cc.rearLeftMesh = meshes[2]; cc.rearRightMesh = meshes[3];
        cc.motorTorque = spec.torque;
        cc.maxSpeed = spec.maxSpeed;
        cc.downforce = spec.downforce;
        cc.minSteerAngle = spec.minSteer;
        cc.steerSpeed = spec.steerSpeed;
        cc.isAI = ai;
        cc.canDrive = false;   // LapManager mở khóa sau khi đếm ngược

        EngineSound es = car.AddComponent<EngineSound>();   // tiếng động cơ
        es.spatial = ai;
        es.maxVolume = ai ? 0.35f : 0.55f;

        if (ai)
        {
            AIDriver d = car.AddComponent<AIDriver>();
            d.waypoints = wps;
            d.skill = skill;
            d.laneOffset = lane;
        }
        return cc;
    }

    static void SetupCamera(CarController player)
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            GameObject go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            cam = go.AddComponent<Camera>();
            go.AddComponent<AudioListener>();
        }
        cam.farClipPlane = 2000f;
        CameraFollow cf = cam.GetComponent<CameraFollow>();
        if (cf == null) cf = cam.gameObject.AddComponent<CameraFollow>();
        cf.target = player.transform;
        cam.transform.position = player.transform.TransformPoint(cf.offset);
        cam.transform.rotation = player.transform.rotation;
    }
}
