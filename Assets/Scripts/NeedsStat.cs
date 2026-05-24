using UnityEngine;

[System.Serializable]
public class NeedsStat
{
    public string name;
    [Range(0f, 100f)]
    public float value = 100f;
    public float decayRate = 2f; // per second

    public void Decay(float deltaTime)
    {
        value -= decayRate * deltaTime;
        value = Mathf.Clamp(value, 0f, 100f);
    }

    public void Restore(float amount)
    {
        value += amount;
        value = Mathf.Clamp(value, 0f, 100f);
    }

    public bool IsEmpty() => value <= 0f;
}
