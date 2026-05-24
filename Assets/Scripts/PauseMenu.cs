using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    private bool paused = false;
    private Texture2D overlayTex;
    private Texture2D panelTex;
    private Texture2D btnTex;
    private Texture2D btnRedTex;

    void Start()
    {
        overlayTex = MakeTex(new Color(0f, 0f, 0f, 0.65f));
        panelTex   = MakeTex(new Color(0.07f, 0.09f, 0.16f, 0.98f));
        btnTex     = MakeTex(new Color(0.18f, 0.38f, 0.62f, 1f));
        btnRedTex  = MakeTex(new Color(0.55f, 0.12f, 0.12f, 1f));
    }

    Texture2D MakeTex(Color c)
    {
        var t = new Texture2D(1,1); t.SetPixel(0,0,c); t.Apply(); return t;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;
        if (kb.escapeKey.wasPressedThisFrame)
        {
            paused = !paused;
            Time.timeScale = paused ? 0f : 1f;
            Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
        }
    }

    void OnGUI()
    {
        if (!paused) return;

        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height), overlayTex);

        float pw = 340, ph = 320;
        float px = (Screen.width - pw) / 2f, py = (Screen.height - ph) / 2f;

        GUI.DrawTexture(new Rect(px, py, pw, ph), panelTex);

        var title = new GUIStyle();
        title.fontSize = 30; title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.normal.textColor = Color.white;
        GUI.Label(new Rect(px, py+18, pw, 44), "ПАУЗА", title);

        GUI.color = new Color(1,1,1,0.15f);
        GUI.DrawTexture(new Rect(px+20, py+66, pw-40, 1), Texture2D.whiteTexture);
        GUI.color = Color.white;

        var btn = new GUIStyle();
        btn.fontSize = 18; btn.fontStyle = FontStyle.Bold;
        btn.alignment = TextAnchor.MiddleCenter;
        btn.normal.textColor = Color.white;

        btn.normal.background = btnTex;
        if (GUI.Button(new Rect(px+30, py+84, pw-60, 52), "▶  Продовжити", btn))
        {
            paused = false;
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
        }

        if (GUI.Button(new Rect(px+30, py+150, pw-60, 52), "⌂  Головне меню", btn))
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            SceneManager.LoadScene("MainMenu");
        }

        btn.normal.background = btnRedTex;
        if (GUI.Button(new Rect(px+30, py+216, pw-60, 52), "✕  Вийти з гри", btn))
        {
            Application.Quit();
        }

        var hint = new GUIStyle();
        hint.fontSize = 12; hint.alignment = TextAnchor.MiddleCenter;
        hint.normal.textColor = new Color(0.6f,0.6f,0.7f);
        GUI.Label(new Rect(px, py+ph-26, pw, 22), "ESC — закрити меню", hint);
    }
}
