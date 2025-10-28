using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerData playerData;

    private string returnSceneName;
    private Vector2 returnPosition;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void InitializeGame()
    {
        LoadPlayerData();
    }
    public void StartMiniGame(string miniGameScene, Vector2 playerPos)
    {
        returnSceneName = SceneManager.GetActiveScene().name;
        returnPosition = playerPos;
        SceneManager.LoadScene(miniGameScene);
    }

    public void SaveMiniGameScore(string gameName, int score)
    {
        var existingScore = playerData.miniGameScores.Find(x => x.gameName == gameName);

        if (existingScore == null)
        {
            playerData.miniGameScores.Add(new PlayerData.MiniGameScore
            {
                gameName = gameName,
                score = score
            });
        }
        else
        {
            if (score > existingScore.score)
            {
                existingScore.score = score;
            }
        }

        playerData.totalScore += score;
        SavePlayerData();

        PlayerPrefs.SetInt("LastScore", score);
        PlayerPrefs.Save();
    }

    public void EndMiniGame(string gameName, int score)
    {
        SaveMiniGameScore(gameName, score);
        SceneManager.LoadScene(returnSceneName);
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == returnSceneName)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                player.transform.position = returnPosition;
            }
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void SavePlayerData()
    {
        string json = JsonUtility.ToJson(playerData);
        PlayerPrefs.SetString("PlayerData", json);
        PlayerPrefs.Save();
    }

    void LoadPlayerData()
    {
        if (PlayerPrefs.HasKey("PlayerData"))
        {
            string json = PlayerPrefs.GetString("PlayerData");
            playerData = JsonUtility.FromJson<PlayerData>(json);
        }
        else
        {
            playerData = new PlayerData();
            playerData.playerName = "Player";
        }
    }

    public int GetHighScore(string gameName)
    {
        var score = playerData.miniGameScores.Find(x => x.gameName == gameName);
        return score != null ? score.score : 0;
    }
}