using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class UIManager : MonoBehaviour
{
    [Header("Need Sliders")]
    public Slider energySlider;
    public Slider hungerSlider;
    public Slider moodSlider;
    public Slider hygieneSlider;

    [Header("Need Fill Images (для підсвічування)")]
    public Image energyFill;
    public Image hungerFill;
    public Image moodFill;
    public Image hygieneFill;

    [Header("Timer & Money")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI moneyText;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI gameOverText;
    public Button restartButton;

    // Кольори шкал у нормальному стані
    private readonly Color colEnergy  = new Color(0.2f, 0.7f, 0.3f);
    private readonly Color colHunger  = new Color(0.9f, 0.6f, 0.1f);
    private readonly Color colMood    = new Color(0.3f, 0.5f, 0.9f);
    private readonly Color colHygiene = new Color(0.1f, 0.75f, 0.9f);

    private float survivalTime = 0f;
    private bool  isGameOver   = false;

    void Start()
    {
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        if (NeedsManager.Instance != null)
            NeedsManager.Instance.onGameOver.AddListener(ShowGameOver);
        if (restartButton != null)
            restartButton.onClick.AddListener(RestartGame);
    }

    void Update()
    {
        if (isGameOver || NeedsManager.Instance == null) return;

        // Таймер виживання
        survivalTime += Time.deltaTime;
        if (timerText != null)
        {
            int m = (int)(survivalTime / 60f);
            int s = (int)(survivalTime % 60f);
            timerText.text = $"Час: {m:00}:{s:00}";
        }

        // Гроші
        if (moneyText != null && MoneyManager.Instance != null)
            moneyText.text = $"Гроші: {MoneyManager.Instance.money:0} грн";

        // Оновлення шкал з попередженням < 20%
        UpdateSlider(energySlider,  energyFill,  NeedsManager.Instance.energy.value,  colEnergy);
        UpdateSlider(hungerSlider,  hungerFill,  NeedsManager.Instance.hunger.value,  colHunger);
        UpdateSlider(moodSlider,    moodFill,    NeedsManager.Instance.mood.value,    colMood);
        UpdateSlider(hygieneSlider, hygieneFill, NeedsManager.Instance.hygiene.value, colHygiene);
    }

    void UpdateSlider(Slider slider, Image fill, float value, Color normalColor)
    {
        if (slider != null) slider.value = value / 100f;
        if (fill == null) return;

        if (value < 20f)
        {
            // Мигає між червоним і нормальним кольором
            float t = Mathf.PingPong(Time.time * 4f, 1f);
            fill.color = Color.Lerp(Color.red, normalColor, t);
        }
        else
        {
            fill.color = normalColor;
        }
    }

    void ShowGameOver()
    {
        isGameOver = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(true);

        int m = (int)(survivalTime / 60f);
        int s = (int)(survivalTime % 60f);

        string reason = "невідома причина";
        var nm = NeedsManager.Instance;
        if      (nm.energy.IsEmpty())  reason = "Енергія закінчилась!";
        else if (nm.hunger.IsEmpty())  reason = "Персонаж помер з голоду!";
        else if (nm.mood.IsEmpty())    reason = "Персонаж впав у депресію!";
        else if (nm.hygiene.IsEmpty()) reason = "Персонаж занехаяв гігієну!";

        float finalMoney = MoneyManager.Instance != null ? MoneyManager.Instance.money : 0f;

        if (gameOverText != null)
            gameOverText.text = $"Гра завершена!\n{reason}\n\nЧас виживання: {m:00}:{s:00}\nЗароблено: {finalMoney:0}$";

        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
    }

    void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
