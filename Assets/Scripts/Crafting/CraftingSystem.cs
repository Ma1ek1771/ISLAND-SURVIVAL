
using UnityEngine;

public class CraftingSystem : MonoBehaviour
{
    public PlayerInventory inventory;

    public bool Craft(CraftingRecipe recipe)
    {
        if (recipe == null || inventory == null)
            return false;

        if (!recipe.CanCraft(inventory))
            return false;

        foreach (CraftingIngredient ingredient in recipe.ingredients)
        {
            if (!inventory.RemoveItem(ingredient.itemId, ingredient.amount))
                return false;
        }

        if (!inventory.AddItem(recipe.resultItemId, recipe.resultAmount))
        {
            Debug.LogWarning("Not enough inventory space!");
            return false;
        }

        Debug.Log("Crafted: " + recipe.resultItemId);
        return true;
    }
}
