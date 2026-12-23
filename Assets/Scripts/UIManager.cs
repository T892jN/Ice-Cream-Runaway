using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public Text scoreText;
    public GameObject gameOverPanel;
    public Text finalScoreText;
    public Button retryButton;

    void Start()
    {
        if (gameOverPanel == null)
        {
            gameOverPanel = GameObject.Find("GameOverPanel");
        }

        if (scoreText == null)
        {
            GameObject scoreObject = GameObject.Find("ScoreText");
            if (scoreObject != null)
            {
                scoreText = scoreObject.GetComponent<Text>();
            }
        }

        if (finalScoreText == null)
        {
            GameObject finalScoreObject = GameObject.Find("FinalScoreText");
            if (finalScoreObject != null)
            {
                finalScoreText = finalScoreObject.GetComponent<Text>();
            }
        }

        if (retryButton == null)
        {
            GameObject retryObject = GameObject.Find("RetryButton");
            if (retryObject != null)
            {
                retryButton = retryObject.GetComponent<Button>();
            }
            else if (gameOverPanel != null)
            {
                retryButton = gameOverPanel.GetComponentInChildren<Button>(true);
            }
        }

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        if (retryButton != null)
        {
            var colors = retryButton.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.85f, 0.8f, 0.65f, 1f);
            colors.pressedColor = new Color(0.65f, 0.55f, 0.3f, 1f);
            colors.selectedColor = new Color(0.85f, 0.8f, 0.65f, 1f);
            colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.6f);
            colors.colorMultiplier = 1.5f;
            colors.fadeDuration = 0.1f;
            retryButton.colors = colors;

            retryButton.onClick.RemoveAllListeners();
            retryButton.onClick.AddListener(OnRetryPressed);
        }

        if (scoreText != null)
        {
            scoreText.text = "0";
        }
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    public void ShowGameOver(int finalScore)
    {
        Debug.Log("UIManager.ShowGameOver finalScore=" + finalScore);

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("UIManager: activated gameOverPanel");
        }
        else
        {
            Debug.LogWarning("UIManager: cannot activate Game Over panel because gameOverPanel is null.");
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = "Score: " + finalScore;
            Debug.Log("UIManager: updated finalScoreText=" + finalScoreText.name);
        }
        else
        {
            Debug.LogWarning("UIManager: finalScoreText is not assigned.");
        }
    }

    void OnRetryPressed()
    {
        if (GameManager.Instance != null)
        {
            StartCoroutine(PressAndRetry());
        }
    }

    private IEnumerator PressAndRetry()
    {
        if (retryButton != null)
        {
            retryButton.interactable = false;
        }

        yield return new WaitForSeconds(0.1f);

        if (GameManager.Instance != null)
        {
            GameManager.Instance.Retry();
        }
    }
}
