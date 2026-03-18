using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private bool IsOn;
    private float timer = 0f;

    private void Start()
    {
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval && IsOn)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        Vector3 spawnPos = transform.position + new Vector3 (0, 1, 0);
        Instantiate(enemyPrefab, spawnPos , Quaternion.identity);
    }
}
