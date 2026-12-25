using UnityEngine;

public class EnemyFactory : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;

    public Enemy SpawnEnemy(Vector3 position, int maxHp)
    {
        Enemy enemy = Instantiate(enemyPrefab, position, Quaternion.identity);
        enemy.Init(maxHp);
        return enemy;
    }
}
