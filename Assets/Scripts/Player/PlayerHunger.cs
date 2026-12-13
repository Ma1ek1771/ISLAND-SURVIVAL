
using UnityEngine;
using System;

public class PlayerHunger : MonoBehaviour
{
    [Header("Hunger Settings")]
    public float maxHunger = 100f;
    public float currentHunger;

    [Header("Settings")]
    public float hungerDrainRate = 0.5f;
    public float damageWhenStarving = 5f;
    public float damageInterval = 5f;

    public event Action<float, float> OnHungerChanged;

    private float damageTimer;
    private PlayerHealth playerHealth;

    private void Start()
    {
        currentHunger = maxHunger;
        playerHealth = GetComponent<PlayerHealth>();

        OnHungerChanged?.Invoke(currentHunger, maxHunger);
    }

    private void Update()
    {
        currentHunger -= hungerDrainRate * Time.deltaTime;
        currentHunger = Mathf.Clamp(currentHunger, 0, maxHunger);

        OnHungerChanged?.Invoke(currentHunger, maxHunger);

        if (currentHunger <= 0)
        {
            damageTimer += Time.deltaTime;

            if (damageTimer >= damageInterval)
            {
                playerHealth?.TakeDamage(damageWhenStarving);
                damageTimer = 0;
            }
        }
        else
        {
            damageTimer = 0;
        }
    }

    public void Eat(float amount)
    {
        if (amount <= 0) return;

        currentHunger = Mathf.Clamp(
            currentHunger + amount, 0, maxHunger
        );

        OnHungerChanged?.Invoke(currentHunger, maxHunger);
    }
}
