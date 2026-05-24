using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    private bool showAbout = false;
    private Texture2D bgTex, panelTex, btnTex, btnHoverTex, btnRedTex, divTex;

    void Start()
    {
        bgTex       = MakeTex(new Color(0.06f, 0.08f, 0.15f));
        panelTex    = MakeTex(new Color(0.09f, 0.12f, 0.20f, 0.97f));
        btnTex      = MakeTex(new Color(0.16f, 0.35f, 0.58f));
        btnHoverTex = MakeTex(new Color(0.22f, 0.48f, 0.75f));
        btnRedTex   = MakeTex(new Color(0.50f, 0.10f, 0.10f));
        divTex      = MakeTex(new Color(0.35f, 0.70f, 1.00f, 0.30f));
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    Texture2D MakeTex(Color c)
    {
        var t = new Texture2D(1,1); t.SetPixel(0,0,c); t.Apply(); return t;
    }

    void OnGUI()
    {
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height), bgTex);

        if (showAbout) DrawAbout();
        else           DrawMain();
    }

    void DrawMain()
    {
        float cx = Screen.width / 2f;
        float cy = Screen.height / 2f;

        var titleStyle = new GUIStyle();
        titleStyle.fontSize = Mathf.Clamp(Screen.height / 10, 42, 64);
        titleStyle.fontStyle = FontStyle.Bold;
        titleStyle.alignment = TextAnchor.MiddleCenter;
        titleStyle.normal.textColor = Color.white;
        GUI.Label(new Rect(cx-400, cy-220, 800, 80), "Mini Life Simulator", titleStyle);

        var sub = new GUIStyle();
        sub.fontSize = 18; sub.alignment = TextAnchor.MiddleCenter;
        sub.normal.textColor = new Color(0.55f, 0.78f, 1f);
        GUI.Label(new Rect(cx-300, cy-148, 600, 28), "Симулятор повсякденного життя", sub);

        GUI.DrawTexture(new Rect(cx-160, cy-108, 320, 1), divTex);

        float bw = 280, bh = 54, bx = cx - 140;

        var btn = new GUIStyle();
        btn.fontSize = 20; btn.fontStyle = FontStyle.Bold;
        btn.alignment = TextAnchor.MiddleCenter;
        btn.normal.textColor = Color.white;

        btn.normal.background = btnTex;
        btn.hover.background  = btnHoverTex;
        btn.hover.textColor   = Color.white;

        if (GUI.Button(new Rect(bx, cy-90, bw, bh), "Грати", btn))
            SceneManager.LoadScene("Mini Life Simulator");

        if (GUI.Button(new Rect(bx, cy-22, bw, bh), "Про гру", btn))
            showAbout = true;

        btn.normal.background = btnRedTex;
        btn.hover.background  = MakeTex(new Color(0.65f,0.15f,0.15f));
        if (GUI.Button(new Rect(bx, cy+46, bw, bh), "Вийти", btn))
            Application.Quit();

        var ver = new GUIStyle();
        ver.fontSize = 12; ver.normal.textColor = new Color(0.35f,0.38f,0.50f);
        GUI.Label(new Rect(10, Screen.height-24, 200, 20), "v1.0  |  Mini Life Simulator", ver);
    }

    void DrawAbout()
    {
        float pw = Mathf.Min(600, Screen.width - 60);
        float ph = 440;
        float px = (Screen.width - pw) / 2f, py = (Screen.height - ph) / 2f;

        GUI.DrawTexture(new Rect(px, py, pw, ph), panelTex);

        var hdr = new GUIStyle();
        hdr.fontSize = 26; hdr.fontStyle = FontStyle.Bold;
        hdr.alignment = TextAnchor.MiddleCenter;
        hdr.normal.textColor = new Color(0.40f, 0.80f, 1.00f);
        GUI.Label(new Rect(px, py+16, pw, 38), "Про гру", hdr);

        GUI.DrawTexture(new Rect(px+30, py+58, pw-60, 1), divTex);

        var auth = new GUIStyle();
        auth.fontSize = 18; auth.fontStyle = FontStyle.Bold;
        auth.alignment = TextAnchor.MiddleCenter;
        auth.normal.textColor = new Color(1f, 0.85f, 0.35f);
        GUI.Label(new Rect(px, py+70, pw, 28), "Яресько Юлія  |  ТТП-31", auth);

        GUI.DrawTexture(new Rect(px+30, py+102, pw-60, 1), divTex);

        var body = new GUIStyle();
        body.fontSize = 15; body.wordWrap = true;
        body.alignment = TextAnchor.UpperLeft;
        body.normal.textColor = new Color(0.88f, 0.90f, 0.95f);
        body.richText = true;

        string txt =
            "Mini Life Simulator — спрощений симулятор повсякденного\n" +
            "життя, натхненний грою The Sims.\n\n" +
            "Гравець керує персонажем у 3D кімнаті та підтримує\n" +
            "чотири потреби: <b>Енергію</b>, <b>Голод</b>, <b>Настрій</b> та <b>Гігієну</b>.\n\n" +
            "Щоб купити їжу у холодильнику — потрібні гроші.\n" +
            "Зароби їх, попрацювавши за комп'ютером.\n" +
            "Баланс між роботою та відпочинком — ключ до виживання!\n\n" +
            "<b>Керування:</b>\n" +
            "  WASD — рух     Миша — камера     E — взаємодія\n" +
            "  ESC — пауза / меню";
        GUI.Label(new Rect(px+28, py+114, pw-56, 270), txt, body);

        var back = new GUIStyle();
        back.fontSize = 17; back.fontStyle = FontStyle.Bold;
        back.alignment = TextAnchor.MiddleCenter;
        back.normal.background = btnTex;
        back.hover.background  = btnHoverTex;
        back.normal.textColor  = Color.white;
        back.hover.textColor   = Color.white;

        if (GUI.Button(new Rect(px+pw/2-100, py+ph-60, 200, 46), "Назад", back))
            showAbout = false;
    }
}
