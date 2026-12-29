using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    
    private float enemySpawnTimerMax = 3;
    private float enemySpawnTimer;
    
    void Update()
    {
        enemySpawnTimer += Time.deltaTime;
        if (enemySpawnTimer >= enemySpawnTimerMax)
        {
            //spawn enemy
            Instantiate(enemyPrefab, transform.position, transform.rotation);
        }
    }
}
