using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGameManager : MonoBehaviour
{
    public static MiniGameManager Instance { get; private set; }

    [Header("Game Settings")]
    public string gameName = "FlappyBird";

    private int currentScore = 0;
    private bool isGameActive = false;
    private bool isGameOver = false;

    private MiniGameUIManager uiManager;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        uiManager = FindObjectOfType<MiniGameUIManager>();

        if (uiManager == null)
        {
            Debug.LogError("MiniGameUIManager를 찾을 수 없습니다.");
        }

        ShowStartPanel();
    }

    void ShowStartPanel()
    {
        Time.timeScale = 0;
        isGameActive = false;
        isGameOver = false;

        if (uiManager != null)
        {
            uiManager.ShowStartPanel();
        }
    }
    public void StartGame()
    {
        Time.timeScale = 1;
        currentScore = 0;
        isGameActive = true;
        isGameOver = false;

        if (uiManager != null)
        {
            uiManager.HideStartPanel();
            uiManager.UpdateScore(currentScore);
        }
    }

    public void AddScore(int points)
    {
        if (!isGameActive) return;

        currentScore += points;

        if (uiManager != null)
        {
            uiManager.UpdateScore(currentScore);
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        Time.timeScale = 0;
        isGameActive = false;
        isGameOver = true;

        int highScore = GameManager.Instance.GetHighScore(gameName);

        if (uiManager != null)
        {
            uiManager.ShowEndPanel(currentScore, highScore);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1;
        GameManager.Instance.SaveMiniGameScore(gameName, currentScore);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ExitGame()
    {
        Time.timeScale = 1;
        GameManager.Instance.EndMiniGame(gameName, currentScore);
    }

    public bool IsGameActive()
    {
        return isGameActive;
    }

    public int GetCurrentScore()
    {
        return currentScore;
    }
}