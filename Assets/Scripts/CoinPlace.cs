using UnityEngine;

public class CoinPlace : MonoBehaviour
{
    [Header("Coin Spawning")]
    public GameObject coinPrefab;
    public int pointsToAdd = 100;
    public LayerMask groundLayerMask;
    public float spawnPadding = 0.5f;
    public int maxSpawnAttempts = 20;
    public float respawnDelay = 2f;

    private Camera mainCamera;
    private float nextSpawnTime;

    void Start()
    {
        mainCamera = Camera.main;
        nextSpawnTime = Time.time + respawnDelay;
        SpawnCoin();
    }

    private void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnCoin();
            nextSpawnTime = Time.time + respawnDelay;
        }
    }

    public void SpawnCoin()
    {

        if (GameManager.Instance.isGameOver == false)
        {
            if (coinPrefab == null)
            {
                Debug.LogWarning("Coin prefab is not assigned on CoinPlace.");
                return;
            }

            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }

            Vector2 spawnPosition = GetValidSpawnPosition();
            GameObject coinInstance = Instantiate(coinPrefab, spawnPosition, Quaternion.identity);

            CoinPickup pickup = coinInstance.GetComponent<CoinPickup>();
            if (pickup == null)
            {
                pickup = coinInstance.AddComponent<CoinPickup>();
            }

            BoxCollider2D coinCollider = coinInstance.GetComponent<BoxCollider2D>();
            if (coinCollider == null)
            {
                coinCollider = coinInstance.AddComponent<BoxCollider2D>();
            }
            coinCollider.isTrigger = true;

            pickup.spawner = this;
            pickup.pointsToAdd = pointsToAdd;
        }
    }

    private Vector2 GetValidSpawnPosition()
    {
        if (mainCamera == null)
        {
            return Vector2.zero;
        }

        Bounds cameraBounds = GetCameraBounds();
        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 candidate = new Vector2(
                Random.Range(cameraBounds.min.x, cameraBounds.max.x),
                Random.Range(cameraBounds.min.y, cameraBounds.max.y)
            );

            if (IsValidSpawnPoint(candidate))
            {
                return candidate;
            }
        }

        return cameraBounds.center;
    }

    private bool IsValidSpawnPoint(Vector2 point)
    {
        if (groundLayerMask.value == 0)
        {
            int groundLayerId = LayerMask.NameToLayer("Ground");
            if (groundLayerId >= 0)
            {
                groundLayerMask = 1 << groundLayerId;
            }
        }

        if (groundLayerMask.value != 0 && Physics2D.OverlapCircle(point, 0.2f, groundLayerMask) != null)
        {
            return false;
        }

        return true;
    }

    private Bounds GetCameraBounds()
    {
        Vector3 bottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, Mathf.Abs(mainCamera.transform.position.z)));
        Vector3 topRight = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, Mathf.Abs(mainCamera.transform.position.z)));

        Vector3 min = new Vector3(bottomLeft.x + spawnPadding, bottomLeft.y + spawnPadding, 0f);
        Vector3 max = new Vector3(topRight.x - spawnPadding, topRight.y - spawnPadding, 0f);

        return new Bounds((min + max) * 0.5f, max - min);
    }

    private void OnCoinCollected(GameObject collectedCoin)
    {
        Destroy(collectedCoin);
        nextSpawnTime = Time.time + respawnDelay;
    }

    private class CoinPickup : MonoBehaviour
    {
        public CoinPlace spawner;
        public int pointsToAdd;

        private void Update()
        {
            if (!Input.GetMouseButtonDown(0))
            {
                return;
            }

            Camera camera = Camera.main;
            if (camera == null)
            {
                return;
            }

            Vector2 mouseWorldPosition = camera.ScreenToWorldPoint(Input.mousePosition);
            Collider2D hitCollider = Physics2D.OverlapPoint(mouseWorldPosition);
            if (hitCollider != null && hitCollider.gameObject == gameObject)
            {
                Collect();
            }
        }

        private void Collect()
        {
            if (GameManager.Instance.isGameOver == false)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.AddScore(pointsToAdd);
                }

                if (spawner != null)
                {
                    spawner.OnCoinCollected(gameObject);
                }
                else
                {
                    Destroy(gameObject);
                }
            }
        }
    }
}
