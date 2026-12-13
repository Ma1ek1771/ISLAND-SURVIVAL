using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimalSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject[] animalPrefabs;
    public int maxAnimals = 10;
    public float spawnRadius = 50f;
    public float spawnInterval = 10f;
    public LayerMask groundLayer;

    private readonly List<GameObject> spawnedAnimals = new();

    private void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            spawnedAnimals.RemoveAll(animal => animal == null);

            if (spawnedAnimals.Count < maxAnimals)
            {
                SpawnAnimal();
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnAnimal()
    {
        if (animalPrefabs == null || animalPrefabs.Length == 0)
            return;

        GameObject prefab = animalPrefabs[
            Random.Range(0, animalPrefabs.Length)
        ];

        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;

        Vector3 origin = transform.position +
            new Vector3(randomCircle.x, 100f, randomCircle.y);

        if (Physics.Raycast(origin, Vector3.down,
            out RaycastHit hit, 200f, groundLayer))
        {
            GameObject animal = Instantiate(
                prefab,
                hit.point,
                Quaternion.Euler(0, Random.Range(0, 360), 0)
            );

            spawnedAnimals.Add(animal);
        }
    }
}
