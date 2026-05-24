using UnityEngine;
using UnityEngine.Events;

public class NeedsManager : MonoBehaviour
{
    public static NeedsManager Instance { get; private set; }

    public NeedsStat energy  = new NeedsStat { name = "Енергія", decayRate = 0.5f };
    public NeedsStat hunger  = new NeedsStat { name = "Голод",   decayRate = 0.8f };
    public NeedsStat mood    = new NeedsStat { name = "Настрій", decayRate = 0.4f };
    public NeedsStat hygiene = new NeedsStat { name = "Гігієна", decayRate = 0.3f };

    public UnityEvent onGameOver;

    private bool gameOver = false;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Update()
    {
        if (gameOver) return;

        energy.Decay(Time.deltaTime);
        hunger.Decay(Time.deltaTime);
        mood.Decay(Time.deltaTime);
        hygiene.Decay(Time.deltaTime);

        if (energy.IsEmpty() || hunger.IsEmpty() || mood.IsEmpty() || hygiene.IsEmpty())
        {
            gameOver = true;
            onGameOver?.Invoke();
        }
    }

    public void RestoreEnergy(float amount)  => energy.Restore(amount);
    public void RestoreHunger(float amount)  => hunger.Restore(amount);
    public void RestoreMood(float amount)    => mood.Restore(amount);
    public void RestoreHygiene(float amount) => hygiene.Restore(amount);
}
