using UnityEngine;

public class CreateObstacle : MonoBehaviour
{
    [Header("Spawn Prefabs")]
    public GameObject obstacle1;
    public GameObject obstacle2;
    public GameObject obstacle3;

    [Header("Spawn Point")]
    public Transform spawnPoint;

    [Header("Spawn Settings")]
    public float spawnInterval = 1.5f;
    public float spawnOffsetY = 0f;

    private float timer;
    private float levelUpTimer;
    public float levelUpInterval = 10f;
    public float levelUpAmount = 0.1f;
    private readonly string obstacleTag = "Obstacle";

    private void Update()
    {
        levelUpTimer += Time.deltaTime;
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnRandomObstacle();
            timer = 0f;
        }

        if (levelUpTimer >= levelUpInterval)
        {
            spawnInterval -= levelUpAmount;
            levelUpTimer = 0;
        }
    }

    public void SpawnRandomObstacle()
    {
        if (GameManager.Instance.isGameOver == false)
        {
            if (spawnPoint == null)
            {
                Debug.LogWarning("CreateObstacle: spawnPoint is not assigned.");
                return;
            }

            GameObject[] prefabs = { obstacle1, obstacle2, obstacle3 };
            GameObject chosenPrefab = null;

            int attemptCount = 0;
            while (attemptCount < prefabs.Length)
            {
                int randomIndex = UnityEngine.Random.Range(0, prefabs.Length);
                chosenPrefab = prefabs[randomIndex];
                if (chosenPrefab != null)
                {
                    break;
                }
                attemptCount++;
            }

            if (chosenPrefab == null)
            {
                Debug.LogWarning("CreateObstacle: no obstacle prefabs assigned.");
                return;
            }

            Vector3 spawnPosition = spawnPoint.position + new Vector3(0f, spawnOffsetY, 0f);
            GameObject spawnedObstacle = Instantiate(chosenPrefab, spawnPosition, Quaternion.identity);

            if (spawnedObstacle != null)
            {
                if (spawnedObstacle.GetComponent<MoveLeft>() == null)
                {
                    spawnedObstacle.AddComponent<MoveLeft>();
                }

                if (spawnedObstacle.tag != obstacleTag)
                {
                    spawnedObstacle.tag = obstacleTag;
                    Debug.Log("CreateObstacle: assigned tag 'Obstacle' to spawned " + spawnedObstacle.name);
                }
            }
        }
    }
}
