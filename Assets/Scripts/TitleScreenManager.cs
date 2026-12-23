using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System;
using System.Diagnostics;
using DG.Tweening;

public class TitleScreenManager : MonoBehaviour
{
    [Header("Screen Variables")]
    public GameObject mainScreen;
    public GameObject page1Screen;
    public GameObject page2Screen;
    public GameObject redeemCodeScreen;
    [Header("Notification Settings")]
    public Text notificationText;
    public GameObject notificationPanel;
    public float notificationSpeed = 5f;
    public float notificationStop = 1f;
    public bool notificationValue = false;
    public float notificationAmount = 300f;
    private float timer;
    private bool hasDown = false;
    private bool hasUp = false;
    private RectTransform notificationRectTransform;
    private Tween notificationTween;
    [Header("Saving")]
    public PlayerSaveData _saveData;
    [Header("Misc")]
    public Camera backgroundCamera;
    public InputField answerInput;



    void Start()
    {
        _saveData = SaveSystem.Load();
        hasUp = false;
        hasDown = false;
        timer = 0f;
        notificationValue = false;
        notificationRectTransform = notificationPanel != null
            ? notificationPanel.GetComponent<RectTransform>()
            : null;
    }

    void Update()
    {
        if (notificationValue == true)
        {
            timer += Time.deltaTime;
            if (timer < 1)
            {
                if (!hasDown) MoveY(-notificationAmount, notificationSpeed);
                hasDown = true;
            }
            else if (timer >= 2)
            {
                if (!hasUp)
                {
                    MoveY(notificationAmount, notificationSpeed);
                    hasUp = true;
                }
                if (timer >= 3)
                {
                    notificationValue = false;
                    hasUp = false;
                    hasDown = false;
                    timer = 0f;
                }
            }
        }
    }

    private void SetBackgroundColor(Color color)
    {
        Camera cam = backgroundCamera != null ? backgroundCamera : Camera.main;

        if (cam != null)
        {
            cam.backgroundColor = color;
        }
    }

    public void Play()
    {
        SceneManager.LoadScene("MainGame");
    }

    public void GoToTitleScreen()
    {
        SceneManager.LoadScene("TitleScreen");
    }

    public void Exit()
    {
        Application.Quit();
    }

    public void TransitionToPg1()
    {
        mainScreen.SetActive(false);
        page1Screen.SetActive(true);
        page2Screen.SetActive(false);
        SetBackgroundColor(new Color(0.45f, 0f, 0f, 1f));
    }

    public void TransitionToPg2()
    {
        mainScreen.SetActive(false);
        page1Screen.SetActive(false);
        page2Screen.SetActive(true);
        SetBackgroundColor(new Color(0.45f, 0f, 0f, 1f));
    }

    public void TransitionToRedeemCodes()
    {
        mainScreen.SetActive(false);
        page1Screen.SetActive(false);
        page2Screen.SetActive(false);
        redeemCodeScreen.SetActive(true);
    }

    public void CheckRedeemCodes()
    {
        string submitted = answerInput.text;

        submitted = submitted.Trim();
        if (string.Equals(submitted, "The Pirates Peg", StringComparison.OrdinalIgnoreCase))
        {
            const string rewardId = "pirate_peg_icon";
            if (!_saveData.unlockedIcons.Contains(rewardId))
            {
                _saveData.unlockedIcons.Add(rewardId);
                SaveSystem.Save(_saveData);
            }
            UnityEngine.Debug.Log("Correct!");
            notificationValue = true;
            notificationText.text = "Notification: Correct, you get an icon!";
        }
        else
        {
            UnityEngine.Debug.Log("Incorrect");
        }
    }
    public void OpenUrl(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out Uri? uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("URL must be a valid HTTP or HTTPS link.", nameof(url));
        }

        Process.Start(new ProcessStartInfo
        {
            FileName = uri.AbsoluteUri,
            UseShellExecute = true
        });
    }

    void MoveY(float deltaY, float speed)
    {
        if (notificationRectTransform == null)
            return;

        notificationTween?.Kill();
        notificationTween = notificationRectTransform.DOAnchorPosY(
            notificationRectTransform.anchoredPosition.y + deltaY,
            speed
        ).SetSpeedBased();
    }
}
