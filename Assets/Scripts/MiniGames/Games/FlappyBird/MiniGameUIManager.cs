using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class MiniGameUIManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject startPanel;
    public GameObject endPanel;

    [Header("Game UI")]
    public TextMeshProUGUI scoreText;

    [Header("End Panel")]
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    public Button restartButton;
    public Button exitButton;

    void Start()
    {
        SetupButtons();

        if (endPanel != null)
            endPanel.SetActive(false);
    }

    void Update()
    {
        if (startPanel != null && startPanel.activeSelf)
        {
            if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.Space))
            {
                MiniGameManager.Instance.StartGame();
            }
        }
    }

    void SetupButtons()
    {
        if (restartButton != null)
        {
            restartButton.onClick.AddListener(() => MiniGameManager.Instance.RestartGame());
        }

        if (exitButton != null)
        {
            exitButton.onClick.AddListener(() => MiniGameManager.Instance.ExitGame());
        }
    }

    public void ShowStartPanel()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(true);
        }

        if (endPanel != null)
        {
            endPanel.SetActive(false);
        }
    }

    public void HideStartPanel()
    {
        if (startPanel != null)
        {
            startPanel.SetActive(false);
        }
    }

    public void UpdateScore(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
        }
    }

    public void ShowEndPanel(int finalScore, int highScore)
    {
        if (endPanel != null)
        {
            endPanel.SetActive(true);
        }

        if (finalScoreText != null)
        {
            finalScoreText.text = $"점수: {finalScore}";
        }

        if (highScoreText != null)
        {
            if (finalScore > highScore)
            {
                highScoreText.text = $"신기록! (이전: {highScore})";
            }
            else
            {
                highScoreText.text = $"최고 점수: {highScore}";
            }
        }
    }
}