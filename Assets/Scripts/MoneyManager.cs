using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }
    public float money = 50f;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void Earn(float amount) => money += amount;

    public bool Spend(float amount)
    {
        if (money >= amount) { money -= amount; return true; }
        return false;
    }

    // Псевдонім для сумісності
    public bool TrySpend(float amount) => Spend(amount);
}
