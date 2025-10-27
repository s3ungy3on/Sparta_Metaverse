using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class PlayerData
{
    public string playerName;
    public int totalScore;

    public List<MiniGameScore> miniGameScores = new List<MiniGameScore>();

    [Serializable]
    public class MiniGameScore
    {
        public string gameName;
        public int score;
    }
}
