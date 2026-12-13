
using UnityEngine;

public class PlayerMedicine : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public PlayerBleeding playerBleeding;
    public PlayerInjury playerInjury;

    private void Awake()
    {
        if (playerHealth == null)
            playerHealth = GetComponent<PlayerHealth>();

        if (playerBleeding == null)
            playerBleeding = GetComponent<PlayerBleeding>();

        if (playerInjury == null)
            playerInjury = GetComponent<PlayerInjury>();
    }

    public void UseBandage()
    {
        if (playerBleeding != null)
            playerBleeding.StopBleeding();

        if (playerInjury != null)
            playerInjury.HealInjury();

        if (playerHealth != null)
            playerHealth.Heal(10f);
    }

    public void UseMedkit()
    {
        if (playerHealth != null)
            playerHealth.Heal(50f);

        if (playerBleeding != null)
            playerBleeding.StopBleeding();
    }
}
