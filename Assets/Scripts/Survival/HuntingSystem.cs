
using UnityEngine;

public class HuntingSystem : MonoBehaviour
{
    public Camera playerCamera;
    public float huntingRange = 3f;
    public KeyCode harvestKey = KeyCode.E;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        if (Input.GetKeyDown(harvestKey))
            HarvestAnimal();
    }

    private void HarvestAnimal()
    {
        if (playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (!Physics.Raycast(ray, out RaycastHit hit, huntingRange))
            return;

        AnimalLoot loot = hit.collider.GetComponent<AnimalLoot>();

        if (loot != null)
            loot.Harvest(gameObject);
    }
}
