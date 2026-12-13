
using UnityEngine;
using System;

public class ToolDurability : MonoBehaviour
{
    public int maxDurability = 100;
    public int currentDurability;

    public event Action<int, int> OnDurabilityChanged;
    public event Action OnToolBroken;

    private bool isBroken;

    private void Awake()
    {
        currentDurability = maxDurability;
    }

    public void UseTool(int amount = 1)
    {
        if (isBroken || amount <= 0)
            return;

        currentDurability = Mathf.Max(0, currentDurability - amount);

        OnDurabilityChanged?.Invoke(currentDurability, maxDurability);

        if (currentDurability <= 0)
        {
            isBroken = true;
            OnToolBroken?.Invoke();
            Debug.Log("Tool broken!");
        }
    }

    public void RepairTool(int amount)
    {
        if (amount <= 0 || isBroken && currentDurability <= 0)
            return;

        currentDurability = Mathf.Min(maxDurability, currentDurability + amount);

        if (currentDurability > 0)
            isBroken = false;

        OnDurabilityChanged?.Invoke(currentDurability, maxDurability);
    }

    public bool IsBroken()
    {
        return isBroken;
    }
}
