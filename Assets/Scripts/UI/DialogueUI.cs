using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DialogueUI : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject dialogueBox;
    public TextMeshProUGUI dialogueText;

    private DialogueData currentDialogue;
    private bool isDialogueActive = false;

    void Start()
    {
        dialogueBox.SetActive(false);
    }

    void Update()
    {
        if (isDialogueActive)
        {
            if (Input.GetKeyDown(KeyCode.F) || Input.GetMouseButtonDown(0))
            {
                ShowNextLine();
            }
        }
    }

    public void ShowDialogue(DialogueData dialogue)
    {
        if (dialogue == null || dialogue.GetTotalLines() == 0)
        {
            return;
        }

        currentDialogue = dialogue;
        currentDialogue.ResetDialogue();
        isDialogueActive = true;

        dialogueBox.SetActive(true);
        Time.timeScale = 0;

        ShowNextLine();
    }

    void ShowNextLine()
    {
        if (currentDialogue.IsDialogueComplete())
        {
            EndDialogue();
            return;
        }

        string line = currentDialogue.GetDialogue();

        if (line != null)
        {
            dialogueText.text = line;
        }
        else
        {
            EndDialogue();
        }
    }

    void EndDialogue()
    {
        dialogueBox.SetActive(false);
        isDialogueActive = false;
        currentDialogue = null;
        Time.timeScale = 1;
    }

    public bool IsDialogueActive()
    {
        return isDialogueActive;
    }
}