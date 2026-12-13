
using UnityEngine;
using System;

public class PlayerInjury : MonoBehaviour
{
    public bool hasInjury;
    public float movementPenalty = 0.5f;

    public event Action<bool> OnInjuryChanged;

    public void ApplyInjury()
    {
        if (hasInjury)
            return;

        hasInjury = true;
        OnInjuryChanged?.Invoke(true);

        Debug.Log("Player injured!");
    }

    public void HealInjury()
    {
        if (!hasInjury)
            return;

        hasInjury = false;
        OnInjuryChanged?.Invoke(false);

        Debug.Log("Injury healed!");
    }
}
