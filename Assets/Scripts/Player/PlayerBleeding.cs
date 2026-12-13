
using UnityEngine;
using System;

public class PlayerBleeding : MonoBehaviour
{
    [Header("Bleeding Settings")]
    public bool isBleeding = false;
    public float bleedingDamage = 2f;
    public float damageInterval = 2f;

    [Header("References")]
    public PlayerHealth playerHealth;

    public event Action<bool> OnBleedingChanged;

    private float damageTimer;

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (!isBleeding || playerHealth == null)
            return;

        damageTimer += Time.deltaTime;

        if (damageTimer >= damageInterval)
        {
            playerHealth.TakeDamage(bleedingDamage);
            damageTimer = 0f;
        }
    }

    public void StartBleeding()
    {
        if (isBleeding) return;

        isBleeding = true;
        damageTimer = 0f;

        OnBleedingChanged?.Invoke(true);
    }

    public void StopBleeding()
    {
        if (!isBleeding) return;

        isBleeding = false;
        damageTimer = 0f;

        OnBleedingChanged?.Invoke(false);
    }
}
