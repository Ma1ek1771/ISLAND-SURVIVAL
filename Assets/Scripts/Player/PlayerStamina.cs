
using UnityEngine;
using System;

public class PlayerStamina : MonoBehaviour
{
    [Header("Stamina Settings")]
    public float maxStamina = 100f;
    public float currentStamina;

    public float drainRate = 20f;
    public float recoveryRate = 15f;

    public bool isRunning;

    public event Action<float, float> OnStaminaChanged;

    private void Start()
    {
        currentStamina = maxStamina;
        OnStaminaChanged?.Invoke(currentStamina, maxStamina);
    }

    private void Update()
    {
        if (isRunning && currentStamina > 0)
        {
            currentStamina -= drainRate * Time.deltaTime;
        }
        else
        {
            currentStamina += recoveryRate * Time.deltaTime;
        }

        currentStamina = Mathf.Clamp(currentStamina, 0, maxStamina);

        OnStaminaChanged?.Invoke(currentStamina, maxStamina);

        if (currentStamina <= 0)
        {
            isRunning = false;
        }
    }
}
