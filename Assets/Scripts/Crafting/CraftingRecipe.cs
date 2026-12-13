
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CraftingIngredient
{
    public string itemId;
    public int amount;
}

[CreateAssetMenu(fileName = "NewRecipe", menuName = "Island Survival/Crafting Recipe")]
public class CraftingRecipe : ScriptableObject
{
    public string recipeId;
    public string resultItemId;
    public int resultAmount = 1;

    public List<CraftingIngredient> ingredients =
        new List<CraftingIngredient>();

    public bool CanCraft(PlayerInventory inventory)
    {
        if (inventory == null)
            return false;

        foreach (CraftingIngredient ingredient in ingredients)
        {
            if (inventory.GetItemCount(ingredient.itemId) < ingredient.amount)
                return false;
        }

        return true;
    }
}
