using UnityEngine;
using UnityEngine.InputSystem;

public class FridgeInteractable : MonoBehaviour
{
    public float foodCost = 15f;
    public float hungerRestore = 50f;
    public float interactDistance = 2.5f;

    private Transform player;
    private bool playerNear = false;
    private string message = "";
    private float msgTimer = 0f;
    private Texture2D msgTex;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
        msgTex = new Texture2D(1,1);
        msgTex.SetPixel(0,0,new Color(0,0,0,0.6f));
        msgTex.Apply();
    }

    void Update()
    {
        if (player == null) return;
        playerNear = Vector3.Distance(transform.position, player.position) <= interactDistance;
        if (msgTimer > 0) msgTimer -= Time.deltaTime;

        var kb = Keyboard.current;
        if (playerNear && kb != null && kb.eKey.wasPressedThisFrame)
            Eat();
    }

    void Eat()
    {
        if (MoneyManager.Instance == null) return;
        if (MoneyManager.Instance.Spend(foodCost))
        {
            NeedsManager.Instance?.RestoreHunger(hungerRestore);
            message = "Поїв!  -" + foodCost + " грн";
        }
        else
        {
            message = "Немає грошей!  Попрацюй за комп'ютером!";
        }
        msgTimer = 2.5f;
    }

    void OnGUI()
    {
        if (!playerNear) return;

        var style = new GUIStyle(GUI.skin.label);
        style.fontSize = 15; style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        float hw = 300, hh = 30;
        float hx = (Screen.width - hw) / 2f, hy = Screen.height - 70f;
        GUI.color = new Color(0,0,0,0.5f);
        GUI.DrawTexture(new Rect(hx-8, hy-4, hw+16, hh+8), Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(hx, hy, hw, hh), "[E]  Холодильник  —  " + foodCost + " грн", style);

        if (msgTimer > 0)
        {
            float mw = 380, mh = 34;
            float mx = (Screen.width - mw) / 2f, my = Screen.height - 115f;
            bool noMoney = message.Contains("Немає");
            GUI.color = noMoney ? new Color(0.6f,0.1f,0.1f,0.85f) : new Color(0.1f,0.45f,0.1f,0.85f);
            GUI.DrawTexture(new Rect(mx-10, my-4, mw+20, mh+8), Texture2D.whiteTexture);
            GUI.color = Color.white;
            GUI.Label(new Rect(mx, my, mw, mh), message, style);
        }
    }
}
