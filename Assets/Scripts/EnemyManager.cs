using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    private const int EnemiesPerWave = 5;

    [SerializeField] private EnemyFactory enemyFactory;
    [SerializeField] private BoxCollider2D spawnArea;
    [SerializeField, Min(1)] private int enemyMaxHp = 10;
    [SerializeField, Min(0f)] private float spawnInterval = 0.5f;

    private readonly HashSet<Enemy> aliveEnemies = new();
    public int wave;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    private IEnumerator SpawnWaves()
    {
        while (true)
        {
            wave++;

            for (int i = 0; i < EnemiesPerWave; i++)
            {
                Enemy enemy = enemyFactory.SpawnEnemy(GetRandomSpawnPosition(), enemyMaxHp);
                aliveEnemies.Add(enemy);
                enemy.Destroyed += OnEnemyDestroyed;

                if (spawnInterval > 0f && i < EnemiesPerWave - 1)
                    yield return new WaitForSeconds(spawnInterval);
            }

            while (aliveEnemies.Count > 0)
                yield return null;
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        Vector2 halfSize = spawnArea.size * 0.5f;
        Vector2 localPosition = spawnArea.offset + new Vector2(
            Random.Range(-halfSize.x, halfSize.x),
            Random.Range(-halfSize.y, halfSize.y));

        return spawnArea.transform.TransformPoint(localPosition);
    }

    private void OnEnemyDestroyed(Enemy enemy)
    {
        aliveEnemies.Remove(enemy);
        enemy.Destroyed -= OnEnemyDestroyed;
    }

    void OnDestroy()
    {
        foreach (Enemy enemy in aliveEnemies)
            enemy.Destroyed -= OnEnemyDestroyed;
    }
}
