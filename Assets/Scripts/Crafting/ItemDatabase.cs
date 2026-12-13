
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Island Survival/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<PlayerItem> items = new List<PlayerItem>();

    public PlayerItem GetItem(string itemId)
    {
        return items.Find(item => item != null && item.itemId == itemId);
    }
}
