using System.Collections.Generic;
using UnityEngine;

// Quản lý cuộc đua: đếm ngược, đếm vòng, thứ hạng, thời gian, màn hình HUD.
public class LapManager : MonoBehaviour
{
    public int totalCheckpoints = 5;
    public int totalLaps = 3;
    public CarController player;
    public List<CarController> aiCars = new List<CarController>();

    enum State { Countdown, Racing, Finished }
    State state = State.Countdown;
    float countdown = 4f;
    float raceTime;
    int nextCheckpoint = 1;
    int currentLap = 1;
    int finishPosition;
    bool victory;

    class Prog
    {
        public CarController car;
        public float last;
        public int lap;
        public float Total { get { return lap + last; } }
    }
    List<Prog> progs = new List<Prog>();
    Prog playerProg;
    GUIStyle big, mid, small;

    void Start()
    {
        if (player != null)
        {
            playerProg = AddProg(player);
        }
        foreach (CarController c in aiCars) AddProg(c);
        SetDrive(false);
    }

    Prog AddProg(CarController c)
    {
        Prog p = new Prog();
        p.car = c;
        p.last = ProgressOf(c.transform.position);
        p.lap = 0;   // xe xuất phát phía sau vạch đích
        progs.Add(p);
        return p;
    }

    static float ProgressOf(Vector3 p)
    {
        float ang = Mathf.Atan2(p.z / GameBootstrap.B, p.x / GameBootstrap.A);
        if (ang < 0f) ang += 2f * Mathf.PI;
        return ang / (2f * Mathf.PI);
    }

    void SetDrive(bool value)
    {
        if (player != null) player.canDrive = value;
        foreach (CarController c in aiCars) if (c != null) c.canDrive = value;
    }

    void Update()
    {
        if (state == State.Countdown)
        {
            countdown -= Time.deltaTime;
            if (countdown <= 1f)
            {
                state = State.Racing;
                SetDrive(true);
            }
        }
        else if (state == State.Racing)
        {
            raceTime += Time.deltaTime;
        }

        foreach (Prog p in progs)
        {
            if (p.car == null) continue;
            float t = ProgressOf(p.car.transform.position);
            if (p.last > 0.75f && t < 0.25f) p.lap++;
            else if (p.last < 0.25f && t > 0.75f) p.lap--;
            p.last = t;
        }

        if (InputHelper.Restart()) GameBootstrap.Rebuild();
        if (InputHelper.MenuKey()) GameBootstrap.ShowMenu();
    }

    int Position()
    {
        int pos = 1;
        if (playerProg == null) return pos;
        foreach (Prog p in progs)
            if (p != playerProg && p.Total > playerProg.Total) pos++;
        return pos;
    }

    public void OnCheckpointPassed(int index)
    {
        if (state != State.Racing || index != nextCheckpoint) return;

        if (index == 0)
        {
            currentLap++;
            nextCheckpoint = 1;
            if (currentLap > totalLaps)
            {
                state = State.Finished;
                finishPosition = Position();
                if (player != null) player.canDrive = false;
                if (finishPosition == 1)
                {
                    victory = true;
                    gameObject.AddComponent<FireworksShow>();   // bắn pháo hoa khi về nhất
                    CrowdAnimator.Excite = 2.5f;                  // khán giả nhảy cuồng nhiệt
                }
            }
        }
        else
        {
            nextCheckpoint = index + 1;
            if (nextCheckpoint >= totalCheckpoints) nextCheckpoint = 0;
        }
    }

    static void Box(Rect r, float alpha)
    {
        Color old = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, alpha);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = old;
    }

    void OnGUI()
    {
        if (big == null)
        {
            big = new GUIStyle(GUI.skin.label);
            big.fontSize = 80; big.fontStyle = FontStyle.Bold; big.alignment = TextAnchor.MiddleCenter;
            big.normal.textColor = Color.white;
            mid = new GUIStyle(GUI.skin.label);
            mid.fontSize = 26; mid.fontStyle = FontStyle.Bold;
            mid.normal.textColor = Color.white;
            small = new GUIStyle(GUI.skin.label);
            small.fontSize = 16;
            small.normal.textColor = new Color(1f, 1f, 1f, 0.9f);
        }

        // Giao diện co giãn theo chiều cao màn hình (chuẩn 720) -> hiển thị đúng ở mọi kích thước cửa sổ Game
        float u = Screen.height / 720f;
        GUI.matrix = Matrix4x4.Scale(new Vector3(u, u, 1f));
        float w = Screen.width / u;
        float h = 720f;

        // Bảng thông tin góc trên trái
        Box(new Rect(14, 14, 330, 138), 0.45f);
        GUI.Label(new Rect(28, 20, 310, 38), "VÒNG  " + Mathf.Min(currentLap, totalLaps) + "/" + totalLaps, mid);
        GUI.Label(new Rect(28, 62, 310, 38), "HẠNG  " + Position() + "/" + progs.Count, mid);
        GUI.Label(new Rect(28, 104, 310, 38), "THỜI GIAN  " + raceTime.ToString("F2") + " s", mid);

        // Tốc độ góc dưới phải
        if (player != null)
        {
            Box(new Rect(w - 244, h - 96, 230, 60), 0.45f);
            GUIStyle sp = new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter };
            GUI.Label(new Rect(w - 244, h - 96, 230, 60), Mathf.RoundToInt(player.SpeedKmh) + " km/h", sp);
        }

        // Gợi ý phím
        Box(new Rect(0, h - 28, w, 28), 0.35f);
        GUIStyle hint = new GUIStyle(small) { alignment = TextAnchor.MiddleCenter };
        GUI.Label(new Rect(0, h - 28, w, 28), "W/S: ga/phanh    A/D: lái    Space: phanh tay    R: đua lại    M: về menu    N: nhạc", hint);

        if (state == State.Countdown)
        {
            GUI.Label(new Rect(0, h * 0.2f, w, 140), Mathf.CeilToInt(countdown - 1f).ToString(), big);
        }
        else if (state == State.Racing && raceTime < 1.5f)
        {
            GUI.Label(new Rect(0, h * 0.2f, w, 140), "GO!", big);
        }
        else if (state == State.Finished)
        {
            GUIStyle centerMid = new GUIStyle(mid) { alignment = TextAnchor.MiddleCenter };
            Box(new Rect(w * 0.5f - 480, h * 0.12f, 960, 250), 0.4f);
            if (victory)
            {
                int size = 62 + Mathf.RoundToInt(Mathf.Sin(Time.time * 4f) * 5f);
                GUIStyle win = new GUIStyle(big) { fontSize = size };
                string msg = "BẠN ĐÃ CHIẾN THẮNG!";
                Rect rect = new Rect(0, h * 0.12f + 25, w, 100);
                win.normal.textColor = Color.black;
                GUI.Label(new Rect(rect.x + 3, rect.y + 3, rect.width, rect.height), msg, win);
                win.normal.textColor = new Color(1f, 0.85f, 0.15f);
                GUI.Label(rect, msg, win);
                GUI.Label(new Rect(0, h * 0.12f + 135, w, 44),
                    "Hạng 1/" + progs.Count + "   -   Thời gian " + raceTime.ToString("F2") + " s", centerMid);
            }
            else
            {
                GUI.Label(new Rect(0, h * 0.12f + 25, w, 100), "VỀ ĐÍCH!", big);
                GUI.Label(new Rect(0, h * 0.12f + 135, w, 44),
                    "Bạn về hạng " + finishPosition + "/" + progs.Count + "   -   Thời gian " + raceTime.ToString("F2") + " s", centerMid);
            }
            GUI.Label(new Rect(0, h * 0.12f + 190, w, 40), "Nhấn R để đua lại, M để về menu", centerMid);
        }

        GUI.matrix = Matrix4x4.identity;
    }
}
