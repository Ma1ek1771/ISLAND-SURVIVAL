
using UnityEngine;

public class BeachDecorationSpawner : MonoBehaviour
{
    public GameObject[] decorations;
    public int decorationCount = 50;
    public float spawnRadius = 45f;
    public float groundHeight = 0.1f;

    private void Start()
    {
        SpawnDecorations();
    }

    private void SpawnDecorations()
    {
        if (decorations == null || decorations.Length == 0)
            return;

        for (int i = 0; i < decorationCount; i++)
        {
            Vector2 randomPosition =
                Random.insideUnitCircle * spawnRadius;

            Vector3 position = new Vector3(
                randomPosition.x,
                groundHeight,
                randomPosition.y
            );

            GameObject prefab = decorations[
                Random.Range(0, decorations.Length)
            ];

            GameObject decoration = Instantiate(
                prefab,
                position,
                Quaternion.Euler(0, Random.Range(0, 360), 0)
            );

            float scale = Random.Range(0.7f, 1.3f);
            decoration.transform.localScale *= scale;
        }
    }
}
