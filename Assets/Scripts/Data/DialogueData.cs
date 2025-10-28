using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class DialogueData
{
    [TextArea(2, 5)]
    public string[] dialogues;

    private int dialogueStep = 0;


    public string GetDialogue()
    {
        if (dialogues == null || dialogues.Length == 0)
        {
            return "...";
        }

        if (dialogues.Length <= dialogueStep)
        {
            return null;
        }

        return dialogues[dialogueStep++];
    }

    public void ResetDialogue()
    {
        dialogueStep = 0;
    }

    public bool IsDialogueComplete()
    {
        return dialogues == null || dialogues.Length <= dialogueStep;
    }

    public int GetCurrentStep()
    {
        return dialogueStep;
    }

    public int GetTotalLines()
    {
        return dialogues != null ? dialogues.Length : 0;
    }
}
