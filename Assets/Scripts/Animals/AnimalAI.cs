
using UnityEngine;

public class AnimalAI : MonoBehaviour
{
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 2f;
    public float chaseSpeed = 4f;

    public bool isHostile;

    private Transform player;
    private float attackTimer;
    private AnimalMovement movement;

    private void Start()
    {
        movement = GetComponent<AnimalMovement>();

        GameObject foundPlayer = GameObject.FindGameObjectWithTag("Player");

        if (foundPlayer != null)
            player = foundPlayer.transform;
    }

    private void Update()
    {
        if (!isHostile || player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange)
            return;

        if (movement != null)
            movement.enabled = false;

        if (distance > attackRange)
        {
            Vector3 direction = player.position - transform.position;
            direction.y = 0;

            if (direction.sqrMagnitude > 0.01f)
            {
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(direction),
                    5f * Time.deltaTime
                );
            }

            transform.position += transform.forward *
                chaseSpeed * Time.deltaTime;
        }
        else
        {
            attackTimer -= Time.deltaTime;

            if (attackTimer <= 0)
            {
                PlayerHealth health = player.GetComponent<PlayerHealth>();

                if (health != null)
                    health.TakeDamage(attackDamage);

                attackTimer = attackCooldown;
            }
        }
    }
}
