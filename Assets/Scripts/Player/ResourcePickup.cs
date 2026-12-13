
using UnityEngine;

public class ResourcePickup : MonoBehaviour, IInteractable
{
    [Header("Resource Settings")]
    public string itemId = "wood";
    public int amount = 1;

    private bool collected;

    public void Interact(GameObject interactor)
    {
        if (collected || interactor == null)
            return;

        PlayerInventory inventory =
            interactor.GetComponent<PlayerInventory>();

        if (inventory == null)
            return;

        if (inventory.AddItem(itemId, amount))
        {
            collected = true;
            Destroy(gameObject);
        }
    }
}
