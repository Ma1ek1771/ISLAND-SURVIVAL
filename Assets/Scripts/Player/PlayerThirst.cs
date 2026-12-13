
using UnityEngine;
using System;

public class PlayerThirst : MonoBehaviour
{
    [Header("Thirst Settings")]
    public float maxThirst = 100f;
    public float currentThirst;

    [Header("Settings")]
    public float thirstDrainRate = 0.7f;
    public float damageWhenThirsty = 5f;
    public float damageInterval = 5f;

    public event Action<float, float> OnThirstChanged;

    private float damageTimer;
    private PlayerHealth playerHealth;

    private void Start()
    {
        currentThirst = maxThirst;
        playerHealth = GetComponent<PlayerHealth>();

        OnThirstChanged?.Invoke(currentThirst, maxThirst);
    }

    private void Update()
    {
        currentThirst -= thirstDrainRate * Time.deltaTime;
        currentThirst = Mathf.Clamp(currentThirst, 0, maxThirst);

        OnThirstChanged?.Invoke(currentThirst, maxThirst);

        if (currentThirst <= 0)
        {
            damageTimer += Time.deltaTime;

            if (damageTimer >= damageInterval)
            {
                playerHealth?.TakeDamage(damageWhenThirsty);
                damageTimer = 0;
            }
        }
        else
        {
            damageTimer = 0;
        }
    }

    public void Drink(float amount)
    {
        if (amount <= 0) return;

        currentThirst = Mathf.Clamp(
            currentThirst + amount, 0, maxThirst
        );

        OnThirstChanged?.Invoke(currentThirst, maxThirst);
    }
}
