using Mono.Cecil;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int numberOfEnemies = 10;
    [SerializeField] private float spawnRadius = 100f;
    [SerializeField] private float enemyRadius = 2f;

    [SerializeField] private LayerMask spawnLayer;
    [SerializeField] private LayerMask enemyLayer;

    // Update is called once per frame
    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Return))
        {
            SpawnEnemies();
            Debug.Log("Spawning enemies.");
        }
    }

    private void SpawnEnemies()
    {
        int enemiesSpawned = 0;
        int attempts = 0;

        int maxAttempts = 1000;

        while(attempts < maxAttempts && enemiesSpawned < numberOfEnemies)
        {
            attempts++;

            Vector3 randomPosition = new Vector3(
                transform.position.x + Random.Range(-spawnRadius / 2f, spawnRadius / 2), 
                20f, 
                transform.position.z + Random.Range(-spawnRadius / 2f, spawnRadius / 2)
                );

            if(Physics.Raycast(randomPosition, Vector3.down, out RaycastHit hit, Mathf.Infinity, spawnLayer))
            {
                if(!Physics.CheckSphere(hit.point, enemyRadius, enemyLayer))
                {
                    Instantiate(enemyPrefab, hit.point, enemyPrefab.transform.rotation);
                    enemiesSpawned++;

                    Physics.SyncTransforms();
                }
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(transform.position, new Vector3(spawnRadius, 1, spawnRadius));
    }
}
