using System.Collections;
using UnityEngine;

public class WaveSpawner : MonoBehaviour
{
    [Header("Cấu hình Wave")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int enemiesPerWave = 5;
    [SerializeField] private int extraEnemiesPerWave = 2;
    [SerializeField] private float spawnInterval = 0.7f;
    [SerializeField] private float timeBetweenWaves = 2.5f;
    [SerializeField] private float spawnY = 6f;

    private float minSpawnX;
    private float maxSpawnX;
    private int currentWave = 1;

    private void Start()
    {
        Camera mainCam = Camera.main;
        minSpawnX = mainCam.ViewportToWorldPoint(new Vector2(0.1f, 0f)).x;
        maxSpawnX = mainCam.ViewportToWorldPoint(new Vector2(0.9f, 0f)).x;

        StartCoroutine(SpawnWavesRoutine());
    }

    private IEnumerator SpawnWavesRoutine()
    {
        while (GameManager.Instance == null || !GameManager.Instance.IsGameOver)
        {
            int count = enemiesPerWave + (currentWave - 1) * extraEnemiesPerWave;
            Debug.Log($"[WaveSpawner] Bắt đầu Wave {currentWave} ({count} quái)");

            for (int i = 0; i < count; i++)
            {
                if (GameManager.Instance != null && GameManager.Instance.IsGameOver)
                    yield break;

                SpawnEnemy();
                yield return new WaitForSeconds(spawnInterval);
            }

            currentWave++;
            yield return new WaitForSeconds(timeBetweenWaves);
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        float randomX = Random.Range(minSpawnX, maxSpawnX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}
