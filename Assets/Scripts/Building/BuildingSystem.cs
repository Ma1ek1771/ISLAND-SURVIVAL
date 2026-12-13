
using UnityEngine;

public class BuildingSystem : MonoBehaviour
{
    [Header("Building Settings")]
    public GameObject selectedBuildingPrefab;
    public BuildingPreview preview;

    public PlayerInventory inventory;

    public string requiredItemId = "wood";
    public int requiredWood = 10;

    public KeyCode buildKey = KeyCode.B;

    private void Update()
    {
        if (Input.GetKeyDown(buildKey))
            TryBuild();
    }

    private void TryBuild()
    {
        if (selectedBuildingPrefab == null || preview == null || inventory == null)
            return;

        if (!preview.TryGetBuildPosition(out Vector3 position))
            return;

        if (inventory.GetItemCount(requiredItemId) < requiredWood)
            return;

        if (!inventory.RemoveItem(requiredItemId, requiredWood))
            return;

        Instantiate(
            selectedBuildingPrefab,
            position,
            Quaternion.identity
        );
    }
}
