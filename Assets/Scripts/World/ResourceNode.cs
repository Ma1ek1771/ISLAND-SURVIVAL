
using UnityEngine;

public class ResourceNode : MonoBehaviour, IInteractable
{
    [Header("Resource Settings")]
    public string itemId = "wood";
    public int resourcesPerHit = 2;
    public int maxResources = 10;

    [Header("Health")]
    public int maxHealth = 5;
    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void Interact(GameObject interactor)
    {
        if (interactor == null || currentHealth <= 0)
            return;

        PlayerInventory inventory =
            interactor.GetComponent<PlayerInventory>();

        if (inventory == null)
            return;

        currentHealth--;

        int amount = Mathf.Min(resourcesPerHit, maxResources);

        if (inventory.AddItem(itemId, amount))
        {
            maxResources -= amount;
        }
        else
        {
            currentHealth++;
            return;
        }

        if (maxResources <= 0 || currentHealth <= 0)
        {
            Destroy(gameObject);
        }
    }
}
