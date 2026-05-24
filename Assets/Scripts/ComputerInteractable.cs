using UnityEngine;
using UnityEngine.InputSystem;

public class ComputerInteractable : MonoBehaviour
{
    public float interactDistance = 2.5f;
    public float workEarnings = 25f;
    public float moodRestore = 40f;
    public float workDuration = 4f;

    private Transform player;
    private bool playerNear = false;
    private bool menuOpen = false;
    private bool working = false;
    private float workTimer = 0f;

    private Texture2D panelTex;
    private Texture2D btnTex;
    private Texture2D btnHoverTex;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;

        panelTex = MakeTex(new Color(0.08f, 0.10f, 0.18f, 0.96f));
        btnTex      = MakeTex(new Color(0.18f, 0.38f, 0.62f, 1f));
        btnHoverTex = MakeTex(new Color(0.25f, 0.50f, 0.80f, 1f));
    }

    Texture2D MakeTex(Color c)
    {
        var t = new Texture2D(1, 1);
        t.SetPixel(0, 0, c);
        t.Apply();
        return t;
    }

    void Update()
    {
        if (player == null) return;
        playerNear = Vector3.Distance(transform.position, player.position) <= interactDistance;

        if (working)
        {
            workTimer += Time.deltaTime;
            if (workTimer >= workDuration)
            {
                working = false;
                workTimer = 0f;
                MoneyManager.Instance?.Earn(workEarnings);
            }
            return;
        }

        var kb = Keyboard.current;
        if (playerNear && kb != null && kb.eKey.wasPressedThisFrame)
        {
            menuOpen = !menuOpen;
            Cursor.lockState = menuOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible   = menuOpen;
        }
        if (menuOpen && kb != null && kb.escapeKey.wasPressedThisFrame)
        {
            menuOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible   = false;
        }
    }

    void OnGUI()
    {
        if (!playerNear || working) return;

        var hint = new GUIStyle(GUI.skin.label);
        hint.fontSize = 15; hint.fontStyle = FontStyle.Bold;
        hint.alignment = TextAnchor.MiddleCenter;
        hint.normal.textColor = Color.white;

        if (!menuOpen)
        {
            float hw = 280, hh = 30;
            float hx = (Screen.width - hw) / 2f, hy = Screen.height - 70f;
            GUI.color = new Color(0,0,0,0.5f);
            GUI.DrawTexture(new Rect(hx-8, hy-4, hw+16, hh+8), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(hx, hy, hw, hh), "[E]  Взаємодіяти з комп'ютером", hint);
            return;
        }

        float pw = 360, ph = 220;
        float px = (Screen.width - pw) / 2f, py = (Screen.height - ph) / 2f;

        GUI.color = new Color(0,0,0,0.55f);
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height), Texture2D.whiteTexture);
        GUI.color = Color.white;

        GUI.DrawTexture(new Rect(px, py, pw, ph), panelTex);

        var title = new GUIStyle();
        title.fontSize = 22; title.fontStyle = FontStyle.Bold;
        title.alignment = TextAnchor.MiddleCenter;
        title.normal.textColor = new Color(0.4f, 0.8f, 1f);
        GUI.Label(new Rect(px, py+14, pw, 36), "Комп'ютер", title);

        GUI.color = new Color(0.4f, 0.8f, 1f, 0.35f);
        GUI.DrawTexture(new Rect(px+20, py+54, pw-40, 1), Texture2D.whiteTexture);
        GUI.color = Color.white;

        var btn = new GUIStyle();
        btn.fontSize = 17; btn.fontStyle = FontStyle.Bold;
        btn.alignment = TextAnchor.MiddleCenter;
        btn.normal.background = btnTex;
        btn.hover.background  = btnHoverTex;
        btn.normal.textColor  = Color.white;
        btn.hover.textColor   = Color.white;

        if (GUI.Button(new Rect(px+24, py+70, pw-48, 52), "Грати  —  +" + moodRestore + " Настрій", btn))
        {
            NeedsManager.Instance?.RestoreMood(moodRestore);
            menuOpen = false;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible   = false;
        }

        if (GUI.Button(new Rect(px+24, py+134, pw-48, 52), "Попрацювати  —  +" + workEarnings + " грн", btn))
        {
            menuOpen = false;
            working  = true;
            workTimer = 0f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible   = false;
        }
    }
}
