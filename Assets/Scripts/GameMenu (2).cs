using UnityEngine;

// Menu chọn đường đua (map) và chọn xe. Tự xuất hiện khi bấm Play.
public class GameMenu : MonoBehaviour
{
    int step;              // 0 = chọn map, 1 = chọn xe
    int map, car, laps;
    GameObject stage;
    GameObject preview;
    GUIStyle titleStyle, labelStyle, smallStyle, buttonStyle, centerStyle;

    void Start()
    {
        map = GameBootstrap.MapIndex;
        car = GameBootstrap.CarIndex;
        laps = GameBootstrap.LapCount;

        stage = new GameObject("MenuStage");
        stage.transform.SetParent(transform);
        GameBootstrap.Prim(PrimitiveType.Cylinder, stage.transform, new Vector3(0f, -0.05f, 0f),
            new Vector3(9f, 0.05f, 9f), new Color(0.12f, 0.12f, 0.14f), false);
        RefreshPreview();

        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.transform.position = new Vector3(0f, 2.2f, -9.5f);
            cam.transform.rotation = Quaternion.LookRotation(new Vector3(0f, 0.9f, 0f) - cam.transform.position);
        }
    }

    void RefreshPreview()
    {
        if (preview != null) Destroy(preview);
        preview = new GameObject("PreviewCar");
        preview.transform.SetParent(stage.transform, false);
        GameBootstrap.BuildCarPreview(preview.transform, GameBootstrap.Cars[car].color);
    }

    void Update()
    {
        if (preview != null) preview.transform.Rotate(0f, 25f * Time.deltaTime, 0f);
    }

    void EnsureStyles()
    {
        if (titleStyle != null) return;
        titleStyle = new GUIStyle(GUI.skin.label);
        titleStyle.fontSize = 44; titleStyle.fontStyle = FontStyle.Bold; titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;

        labelStyle = new GUIStyle(GUI.skin.label);
        labelStyle.fontSize = 22; labelStyle.wordWrap = true;
        labelStyle.normal.textColor = Color.white;

        smallStyle = new GUIStyle(GUI.skin.label);
        smallStyle.fontSize = 18; smallStyle.wordWrap = true;
        smallStyle.normal.textColor = new Color(0.85f, 0.85f, 0.85f);

        centerStyle = new GUIStyle(labelStyle);
        centerStyle.alignment = TextAnchor.MiddleCenter; centerStyle.fontStyle = FontStyle.Bold;

        buttonStyle = new GUIStyle(GUI.skin.button);
        buttonStyle.fontSize = 26; buttonStyle.fontStyle = FontStyle.Bold;
    }

    static void Rect2(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    static void Border(Rect r, Color c, float t)
    {
        Rect2(new Rect(r.x - t, r.y - t, r.width + 2 * t, t), c);
        Rect2(new Rect(r.x - t, r.yMax, r.width + 2 * t, t), c);
        Rect2(new Rect(r.x - t, r.y, t, r.height), c);
        Rect2(new Rect(r.xMax, r.y, t, r.height), c);
    }

    void OnGUI()
    {
        EnsureStyles();
        float u = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(u, u, 1f));
        float W = Screen.width / u;
        float H = 720f;

        Rect2(new Rect(0, 0, W, 90), new Color(0f, 0f, 0f, 0.6f));
        if (step == 0) DrawMapStep(W, H); else DrawCarStep(W, H);

        GUI.matrix = Matrix4x4.identity;
    }

    void DrawMapStep(float W, float H)
    {
        GUI.Label(new Rect(0, 15, W, 60), "CHỌN ĐƯỜNG ĐUA", titleStyle);

        int n = GameBootstrap.Maps.Length;
        float cw = 330f, ch = 340f, gap = 30f;
        float x0 = (W - (n * cw + (n - 1) * gap)) * 0.5f;
        float y0 = 130f;

        for (int i = 0; i < n; i++)
        {
            MapDef m = GameBootstrap.Maps[i];
            Rect r = new Rect(x0 + i * (cw + gap), y0, cw, ch);
            Rect2(r, new Color(0f, 0f, 0f, 0.7f));
            if (i == map) Border(r, new Color(1f, 0.85f, 0.2f), 5f);

            Rect2(new Rect(r.x + 15, r.y + 15, cw - 30, 90), m.ground);                  // màu nền địa hình
            Rect2(new Rect(r.x + 15, r.y + 45, cw - 30, 30), m.road1);                   // mặt đường
            Rect2(new Rect(r.x + 15, r.y + 40, cw - 30, 5), m.wall1);                    // tường chắn
            Rect2(new Rect(r.x + 15, r.y + 75, cw - 30, 5), m.wall1);

            GUI.Label(new Rect(r.x + 15, r.y + 115, cw - 30, 36), m.name, centerStyle);
            GUI.Label(new Rect(r.x + 15, r.y + 160, cw - 30, 110), m.desc, smallStyle);
            float len = GameBootstrap.Perimeter(m.a, m.b);
            GUI.Label(new Rect(r.x + 15, r.y + 285, cw - 30, 30), "Chiều dài: ~" + Mathf.RoundToInt(len) + " m", labelStyle);

            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) map = i;
        }

        // Chọn số vòng đua 1 - 2 - 3
        float ly = 485f;
        GUIStyle rightLabel = new GUIStyle(labelStyle) { alignment = TextAnchor.MiddleRight, fontStyle = FontStyle.Bold };
        GUI.Label(new Rect(W * 0.5f - 300, ly, 290, 56), "SỐ VÒNG ĐUA:", rightLabel);
        for (int l = 1; l <= 3; l++)
        {
            Rect br = new Rect(W * 0.5f + 10 + (l - 1) * 80, ly, 70, 56);
            if (l == laps) Rect2(new Rect(br.x - 4, br.y - 4, br.width + 8, br.height + 8), new Color(1f, 0.85f, 0.2f));
            if (GUI.Button(br, l.ToString(), buttonStyle)) laps = l;
        }

        GUIStyle hint = new GUIStyle(smallStyle) { alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0, H - 34, W, 28), "Nhấn N để bật/tắt nhạc nền", hint);

        if (GUI.Button(new Rect((W - 300) * 0.5f, 555, 300, 60), "TIẾP TỤC >>", buttonStyle))
        {
            step = 1;
            RefreshPreview();
        }
    }

    void DrawCarStep(float W, float H)
    {
        GUI.Label(new Rect(0, 15, W, 60), "CHỌN XE ĐUA", titleStyle);

        CarSpec s = GameBootstrap.Cars[car];

        // Bảng thông số bên trái
        Rect panel = new Rect(40, 130, 340, 330);
        Rect2(panel, new Color(0f, 0f, 0f, 0.65f));
        GUI.Label(new Rect(panel.x + 15, panel.y + 12, panel.width - 30, 36), s.name, centerStyle);
        GUI.Label(new Rect(panel.x + 15, panel.y + 55, panel.width - 30, 30), s.desc, smallStyle);
        DrawStat(panel.x + 15, panel.y + 110, panel.width - 30, "Tốc độ tối đa", s.statSpeed);
        DrawStat(panel.x + 15, panel.y + 190, panel.width - 30, "Tăng tốc", s.statAccel);
        DrawStat(panel.x + 15, panel.y + 270, panel.width - 30, "Bám đường", s.statHandling);

        // Nút đổi xe hai bên
        if (GUI.Button(new Rect(W * 0.5f - 330, H * 0.42f, 70, 70), "<", buttonStyle)) ChangeCar(-1);
        if (GUI.Button(new Rect(W * 0.5f + 260, H * 0.42f, 70, 70), ">", buttonStyle)) ChangeCar(1);

        // Hàng chọn màu xe ở dưới
        int n = GameBootstrap.Cars.Length;
        float sw = 80f, gap = 25f;
        float x0 = (W - (n * sw + (n - 1) * gap)) * 0.5f;
        float y = H - 245f;
        for (int i = 0; i < n; i++)
        {
            Rect r = new Rect(x0 + i * (sw + gap), y, sw, sw);
            Rect2(r, GameBootstrap.Cars[i].color);
            if (i == car) Border(r, Color.white, 5f);
            if (GUI.Button(r, GUIContent.none, GUIStyle.none)) { car = i; RefreshPreview(); }
        }

        if (GUI.Button(new Rect(40, H - 175, 260, 70), "<< ĐỔI MAP", buttonStyle)) step = 0;
        if (GUI.Button(new Rect(W - 40 - 340, H - 175, 340, 70), "BẮT ĐẦU ĐUA >>", buttonStyle))
        {
            GameBootstrap.StartRace(map, car, laps);
        }
    }

    void ChangeCar(int d)
    {
        int n = GameBootstrap.Cars.Length;
        car = (car + d + n) % n;
        RefreshPreview();
    }

    void DrawStat(float x, float y, float w, string label, float value)
    {
        GUI.Label(new Rect(x, y, w, 30), label, labelStyle);
        Rect2(new Rect(x, y + 36, w, 18), new Color(0.25f, 0.25f, 0.25f));
        Rect2(new Rect(x, y + 36, w * Mathf.Clamp01(value), 18), new Color(1f, 0.78f, 0.1f));
    }
}
