
using UnityEngine;

public class BuildingPiece : MonoBehaviour
{
    [Header("Building Settings")]
    public string pieceName;
    public int maxHealth = 200;
    public int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || currentHealth <= 0)
            return;

        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (currentHealth <= 0)
            Destroy(gameObject);
    }

    public void Repair(int amount)
    {
        if (amount <= 0 || currentHealth <= 0)
            return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }
}
