
using UnityEngine;
using System.IO;

public class WorldSaveSystem : MonoBehaviour
{
    private string SavePath =>
        Path.Combine(Application.persistentDataPath, "island_save.json");

    [System.Serializable]
    public class SaveData
    {
        public int day;
        public float timeOfDay;
        public float playerHealth;
        public float playerHunger;
        public float playerThirst;
        public Vector3 playerPosition;
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();

        DayNightCycle dayNight = FindFirstObjectByType<DayNightCycle>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (dayNight != null)
        {
            data.day = dayNight.currentDay;
            data.timeOfDay = dayNight.timeOfDay;
        }

        if (player != null)
        {
            PlayerHealth health = player.GetComponent<PlayerHealth>();
            PlayerHunger hunger = player.GetComponent<PlayerHunger>();
            PlayerThirst thirst = player.GetComponent<PlayerThirst>();

            data.playerPosition = player.transform.position;

            if (health != null)
                data.playerHealth = health.currentHealth;

            if (hunger != null)
                data.playerHunger = hunger.currentHunger;

            if (thirst != null)
                data.playerThirst = thirst.currentThirst;
        }

        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(SavePath, json);

        Debug.Log("Game saved!");
    }

    public void LoadGame()
    {
        if (!File.Exists(SavePath))
        {
            Debug.Log("No save found!");
            return;
        }

        SaveData data = JsonUtility.FromJson<SaveData>(
            File.ReadAllText(SavePath)
        );

        DayNightCycle dayNight = FindFirstObjectByType<DayNightCycle>();
        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (dayNight != null)
        {
            dayNight.currentDay = data.day;
            dayNight.timeOfDay = data.timeOfDay;
        }

        if (player != null)
        {
            player.transform.position = data.playerPosition;

            PlayerHealth health = player.GetComponent<PlayerHealth>();
            PlayerHunger hunger = player.GetComponent<PlayerHunger>();
            PlayerThirst thirst = player.GetComponent<PlayerThirst>();

            if (health != null)
                health.currentHealth = data.playerHealth;

            if (hunger != null)
                hunger.currentHunger = data.playerHunger;

            if (thirst != null)
                thirst.currentThirst = data.playerThirst;
        }

        Debug.Log("Game loaded!");
    }
}
