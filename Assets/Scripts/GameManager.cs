using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public bool isGameOver;
    public int score { get; private set; }

    public UIManager uiManager;
    public float scoreIncreasePerSecond = 10f;
    private float scoreAccumulator;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void EnsureInstanceExists()
    {
        if (Instance != null)
        {
            return;
        }

        GameObject existing = GameObject.Find("GameManager");
        if (existing != null)
        {
            GameManager found = existing.GetComponent<GameManager>();
            if (found != null)
            {
                Instance = found;
                return;
            }
        }

        GameObject go = new GameObject("GameManager");
        Instance = go.AddComponent<GameManager>();
        DontDestroyOnLoad(go);
        Debug.Log("GameManager auto-created at runtime because none was present in the scene.");
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        InitializeGame();
    }

    private void InitializeGame()
    {
        isGameOver = false;
        score = 0;
        scoreAccumulator = 0f;

        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
        }

        if (uiManager == null)
        {
            GameObject uiObject = GameObject.Find("UIManager");
            if (uiObject != null)
            {
                uiManager = uiObject.GetComponent<UIManager>();
            }
        }

        if (uiManager != null && uiManager.gameObject != null)
        {
            uiManager.UpdateScore(score);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this)
        {
            return;
        }

        uiManager = null;
        InitializeGame();
    }

    void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    void Update()
    {
        if (isGameOver)
        {
            return;
        }

        scoreAccumulator += scoreIncreasePerSecond * Time.deltaTime;
        int gained = (int)scoreAccumulator;
        if (gained > 0)
        {
            score += gained;
            scoreAccumulator -= gained;
        }

        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
        }
    }

    public void AddScore(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        score += amount;

        if (uiManager != null)
        {
            uiManager.UpdateScore(score);
        }
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;

        if (uiManager != null)
        {
            uiManager.ShowGameOver(score);
        }
    }

    public void Retry()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
