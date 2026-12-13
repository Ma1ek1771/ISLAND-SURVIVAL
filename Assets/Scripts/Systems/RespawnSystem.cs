
using UnityEngine;

public class RespawnSystem : MonoBehaviour
{
    public Transform respawnPoint;
    public PlayerHealth playerHealth;

    public float respawnDelay = 3f;

    private bool isRespawning;

    private void Start()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (playerHealth != null)
            playerHealth.OnDeath += HandleDeath;
    }

    private void OnDestroy()
    {
        if (playerHealth != null)
            playerHealth.OnDeath -= HandleDeath;
    }

    private void HandleDeath()
    {
        if (!isRespawning)
            StartCoroutine(Respawn());
    }

    private System.Collections.IEnumerator Respawn()
    {
        isRespawning = true;

        yield return new WaitForSecondsRealtime(respawnDelay);

        if (respawnPoint != null)
            transform.position = respawnPoint.position;

        if (playerHealth != null)
        {
            playerHealth.currentHealth = playerHealth.maxHealth;
            playerHealth.enabled = true;
        }

        isRespawning = false;
    }
}
