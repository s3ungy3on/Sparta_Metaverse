using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGameTrigger : MonoBehaviour
{
    public string miniGameSceneName;
    public KeyCode interactKey = KeyCode.F;

    private bool playerInRange = false;
    private Transform playerTransform;

    void Update()
    {
        if(playerInRange && Input.GetKeyDown(interactKey))
        {
            StartMiniGame();
        }
    }

    void StartMiniGame()
    {
        if(playerTransform != null)
        {
            GameManager.Instance.StartMiniGame(miniGameSceneName, playerTransform.position);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            playerTransform = collision.transform;
            Debug.Log("미니게임 영역 진입");
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            playerTransform = null;
            Debug.Log("미니게임 영역 이탈");
        }
    }
}
