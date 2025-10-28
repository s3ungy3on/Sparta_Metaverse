using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCController : MonoBehaviour
{
    [Header("Dialogue")]
    public DialogueData dialogueData;

    [Header("Settings")]
    public float dialogueCooldown = 1f;

    private bool canStartDialogue = true;
    private DialogueUI dialogueUI;

    void Start()
    {
        dialogueUI = FindObjectOfType<DialogueUI>();

        if (dialogueUI == null)
        {
            Debug.LogError("DialogueUI를 찾을 수 없습니다!");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (canStartDialogue && !dialogueUI.IsDialogueActive())
            {
                StartDialogue();
            }
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            canStartDialogue = true;
        }
    }

    void StartDialogue()
    {
        if (dialogueData != null && dialogueUI != null)
        {
            dialogueUI.ShowDialogue(dialogueData);
            canStartDialogue = false;

            Invoke(nameof(ResetDialogueCooldown), dialogueCooldown);
        }
    }

    void ResetDialogueCooldown()
    {
        canStartDialogue = true;
    }
}