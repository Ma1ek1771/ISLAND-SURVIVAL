
using UnityEngine;

public class PlayerTool : MonoBehaviour
{
    [Header("Tool Settings")]
    public ToolData equippedTool;
    public ToolDurability toolDurability;

    [Header("References")]
    public Camera playerCamera;

    private float attackTimer;

    private void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    private void Update()
    {
        if (attackTimer > 0)
            attackTimer -= Time.deltaTime;

        if (Input.GetMouseButtonDown(0))
            Attack();
    }

    private void Attack()
    {
        if (equippedTool == null || playerCamera == null)
            return;

        if (toolDurability != null && toolDurability.IsBroken())
            return;

        if (attackTimer > 0)
            return;

        attackTimer = equippedTool.attackCooldown;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        if (Physics.Raycast(ray, out RaycastHit hit, equippedTool.attackRange))
        {
            ResourceHealth resource = hit.collider.GetComponent<ResourceHealth>();

            if (resource != null)
            {
                resource.TakeDamage(equippedTool.damage);

                if (toolDurability != null)
                    toolDurability.UseTool(1);
            }
        }
    }
}
