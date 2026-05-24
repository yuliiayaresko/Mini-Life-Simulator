using UnityEngine;
using UnityEngine.InputSystem;

public enum NeedType { Energy, Hunger, Mood, Hygiene }

public class Interactable : MonoBehaviour
{
    public string objectName = "Об'єкт";
    public NeedType needType;
    public float restoreAmount = 40f;
    public float interactDistance = 2.5f;

    [Header("Платна взаємодія (холодильник)")]
    public bool requiresMoney = false;
    public float moneyCost = 15f;

    private Transform player;
    private bool playerNear = false;

    void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        float dist = Vector3.Distance(transform.position, player.position);
        playerNear = dist <= interactDistance;

        var kb = Keyboard.current;
        if (playerNear && kb != null && kb.eKey.wasPressedThisFrame)
            Interact();
    }

    void Interact()
    {
        if (NeedsManager.Instance == null) return;

        // Перевірка грошей для платних взаємодій (холодильник)
        if (requiresMoney)
        {
            if (MoneyManager.Instance == null || !MoneyManager.Instance.TrySpend(moneyCost))
            {
                ShowMessage($"Недостатньо грошей! Потрібно {moneyCost}$");
                return;
            }
        }

        switch (needType)
        {
            case NeedType.Energy:  NeedsManager.Instance.RestoreEnergy(restoreAmount);  break;
            case NeedType.Hunger:  NeedsManager.Instance.RestoreHunger(restoreAmount);  break;
            case NeedType.Mood:    NeedsManager.Instance.RestoreMood(restoreAmount);    break;
            case NeedType.Hygiene: NeedsManager.Instance.RestoreHygiene(restoreAmount); break;
        }

        string moneyInfo = requiresMoney ? $" (-{moneyCost}$)" : "";
        Debug.Log($"Взаємодія з {objectName}: +{restoreAmount} {needType}{moneyInfo}");
    }

    private string currentMessage = "";
    private float messageTimer = 0f;

    void ShowMessage(string msg)
    {
        currentMessage = msg;
        messageTimer = 2f;
    }

    void Update_Message()
    {
        if (messageTimer > 0f) messageTimer -= Time.deltaTime;
    }

    void OnGUI()
    {
        if (playerNear)
        {
            string hint = requiresMoney
                ? $"[E] {objectName}  ({moneyCost}$)"
                : $"[E] Взаємодіяти з {objectName}";
            GUI.Label(new Rect(Screen.width / 2 - 130, Screen.height - 80, 260, 30), hint);
        }

        if (messageTimer > 0f)
        {
            var style = new GUIStyle(GUI.skin.label);
            style.normal.textColor = Color.red;
            style.fontSize = 16;
            style.alignment = TextAnchor.MiddleCenter;
            GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 120, 300, 35),
                currentMessage, style);
        }
    }
}
