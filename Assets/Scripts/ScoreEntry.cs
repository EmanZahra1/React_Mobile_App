using System;

[System.Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
    public string timestamp;

    public ScoreEntry(string name, int scoreValue)
    {
        playerName = name;
        score = scoreValue;
        timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    }
}

