
using UnityEngine;

public class AnimalLoot : MonoBehaviour
{
    [Header("Loot Settings")]
    public string meatItemId = "raw_meat";
    public int meatAmount = 3;

    public string hideItemId = "animal_hide";
    public int hideAmount = 2;

    private bool harvested;

    public void Harvest(GameObject player)
    {
        if (harvested || player == null)
            return;

        PlayerInventory inventory =
            player.GetComponent<PlayerInventory>();

        if (inventory == null)
            return;

        bool meatAdded = inventory.AddItem(meatItemId, meatAmount);

        if (!meatAdded)
            return;

        bool hideAdded = inventory.AddItem(hideItemId, hideAmount);

        if (!hideAdded)
        {
            inventory.RemoveItem(meatItemId, meatAmount);
            return;
        }

        harvested = true;

        Debug.Log("Animal harvested!");
        Destroy(gameObject);
    }
}
