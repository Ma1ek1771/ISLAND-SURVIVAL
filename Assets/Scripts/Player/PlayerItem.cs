
using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Survival Island/Item")]
public class PlayerItem : ScriptableObject
{
    [Header("Item Information")]
    public string itemId;
    public string itemName;

    [TextArea]
    public string description;

    [Header("Item Settings")]
    public Sprite icon;
    public GameObject worldPrefab;

    public int maxStackSize = 100;

    public bool isConsumable;
    public float hungerRestore;
    public float thirstRestore;
    public float healthRestore;

    public void Use(GameObject player)
    {
        if (player == null || !isConsumable)
            return;

        PlayerHunger hunger = player.GetComponent<PlayerHunger>();
        PlayerThirst thirst = player.GetComponent<PlayerThirst>();
        PlayerHealth health = player.GetComponent<PlayerHealth>();

        if (hunger != null && hungerRestore > 0)
            hunger.Eat(hungerRestore);

        if (thirst != null && thirstRestore > 0)
            thirst.Drink(thirstRestore);

        if (health != null && healthRestore > 0)
            health.Heal(healthRestore);
    }
}
