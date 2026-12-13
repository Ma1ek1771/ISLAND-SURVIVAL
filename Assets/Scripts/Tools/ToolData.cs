
using UnityEngine;

[CreateAssetMenu(fileName = "NewTool", menuName = "Island Survival/Tool")]
public class ToolData : ScriptableObject
{
    public string toolId;
    public string toolName;
    public Sprite icon;

    [Header("Damage")]
    public int damage = 1;
    public int woodDamage = 2;
    public int stoneDamage = 1;

    [Header("Settings")]
    public float attackRange = 2f;
    public float attackCooldown = 0.5f;

    [Header("Durability")]
    public int maxDurability = 100;
}
