using UnityEngine;
using System.Collections.Generic;

public class EnemySpawner : MonoBehaviour
{
    public List<GameObject> enemyPrefabs; 
    public int totalEnemies = 50;
    public float spawnRange = 30f;

    void Start()
    {
        for (int i = 0; i < totalEnemies; i++)
        {
            // Escolhe um prefab aleatorio 
            GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Count)];

            // Define posiçao aleatoria no plano XZ
            Vector3 randomPos = new Vector3(
                Random.Range(-spawnRange, spawnRange),
                0,
                Random.Range(-spawnRange, spawnRange)
            );

            Instantiate(prefab, randomPos, Quaternion.Euler(0, Random.Range(0, 360), 0));
        }
    }
}