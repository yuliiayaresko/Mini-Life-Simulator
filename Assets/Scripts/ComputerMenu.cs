using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class ComputerMenu : MonoBehaviour
{
    [Header("Панель меню")]
    public GameObject menuPanel;

    [Header("Кнопки")]
    public Button moodButton;
    public Button workButton;
    public Button closeButton;

    [Header("Текст зворотного зв'язку")]
    public TextMeshProUGUI feedbackText;

    private bool isOpen = false;
    private float feedbackTimer = 0f;

    public bool IsOpen => isOpen;

    void Start()
    {
        if (menuPanel != null) menuPanel.SetActive(false);
        if (moodButton  != null) moodButton.onClick.AddListener(BoostMood);
        if (workButton  != null) workButton.onClick.AddListener(DoWork);
        if (closeButton != null) closeButton.onClick.AddListener(CloseMenu);
    }

    void Update()
    {
        // Закрити по Escape
        var kb = Keyboard.current;
        if (isOpen && kb != null && kb.escapeKey.wasPressedThisFrame)
            CloseMenu();

        if (feedbackTimer > 0f)
        {
            feedbackTimer -= Time.deltaTime;
            if (feedbackTimer <= 0f && feedbackText != null)
                feedbackText.text = "";
        }
    }

    public void OpenMenu()
    {
        if (menuPanel == null) return;
        menuPanel.SetActive(true);
        isOpen = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void CloseMenu()
    {
        if (menuPanel == null) return;
        menuPanel.SetActive(false);
        isOpen = false;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void BoostMood()
    {
        if (NeedsManager.Instance == null) return;
        NeedsManager.Instance.RestoreMood(40f);
        ShowFeedback("+40 Настрій!", new Color(0.3f, 0.5f, 0.9f));
    }

    void DoWork()
    {
        if (MoneyManager.Instance == null) return;
        float earned = 25f;
        MoneyManager.Instance.Earn(earned);
        NeedsManager.Instance?.RestoreMood(-5f);
        ShowFeedback($"+{earned}$ зароблено!", new Color(0.2f, 0.85f, 0.2f));
    }

    void ShowFeedback(string msg, Color color)
    {
        if (feedbackText == null) return;
        feedbackText.text = msg;
        feedbackText.color = color;
        feedbackTimer = 2.5f;
    }
}
