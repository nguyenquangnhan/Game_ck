using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

/// <summary>
/// Hệ thống lưu trữ dữ liệu bền vững (JSON + PlayerPrefs):
/// Lưu Điểm cao nhất (High Score), số lượt thắng, tổng lượt chơi và Top 5 Bảng Xếp Hạng.
/// </summary>
public static class SaveManager
{
    private const string SaveKey = "BananaCat_SaveData_v1";
    private const int MaxLeaderboardEntries = 5;

    [Serializable]
    public class ScoreEntry
    {
        public int score;
        public bool won;
        public string stage;
        public string date;
    }

    [Serializable]
    public class SaveData
    {
        public int highScore;
        public int totalWins;
        public int totalRuns;
        public List<ScoreEntry> topScores = new List<ScoreEntry>();
    }

    public static SaveData LoadData()
    {
        if (!PlayerPrefs.HasKey(SaveKey))
            return new SaveData();

        string json = PlayerPrefs.GetString(SaveKey, "");
        if (string.IsNullOrEmpty(json))
            return new SaveData();

        try
        {
            var data = JsonUtility.FromJson<SaveData>(json);
            if (data == null) return new SaveData();
            if (data.topScores == null) data.topScores = new List<ScoreEntry>();
            return data;
        }
        catch
        {
            return new SaveData();
        }
    }

    public static void SaveRunResult(int score, bool won, string stageName)
    {
        var data = LoadData();
        data.totalRuns++;
        if (won) data.totalWins++;
        if (score > data.highScore) data.highScore = score;

        data.topScores.Add(new ScoreEntry
        {
            score = score,
            won = won,
            stage = string.IsNullOrEmpty(stageName) ? "level 1" : stageName,
            date = DateTime.Now.ToString("dd/MM HH:mm")
        });

        // Sort descending by score and keep top 5
        data.topScores.Sort((a, b) => b.score.CompareTo(a.score));
        if (data.topScores.Count > MaxLeaderboardEntries)
            data.topScores.RemoveRange(MaxLeaderboardEntries, data.topScores.Count - MaxLeaderboardEntries);

        string json = JsonUtility.ToJson(data);
        PlayerPrefs.SetString(SaveKey, json);
        PlayerPrefs.Save();
    }

    public static string FormatLeaderboardText()
    {
        var data = LoadData();
        var sb = new StringBuilder();
        sb.AppendLine($"<color=#FFE066><b>ĐIỂM CAO NHẤT:</b></color> {data.highScore} điểm    •    <color=#5CF2A4><b>CHIẾN THẮNG:</b></color> {data.totalWins}/{data.totalRuns} lượt\n");

        if (data.topScores.Count == 0)
        {
            sb.AppendLine("Chưa có kỷ lục nào được lưu.");
            sb.AppendLine("Hãy bấm <b>CHƠI NGAY</b> để bắt đầu hành trình giải cứu Apple Cat!");
            return sb.ToString();
        }

        sb.AppendLine("<b>TOP 5 KỶ LỤC CAO NHẤT:</b>");
        for (int i = 0; i < data.topScores.Count; i++)
        {
            var e = data.topScores[i];
            string status = e.won ? "<color=#5CF2A4>Thắng</color>" : "<color=#FF7A85>Thua</color>";
            sb.AppendLine($"  #{i + 1}   <b>{e.score} điểm</b>   ({status} • {e.stage} • {e.date})");
        }
        return sb.ToString();
    }

    public static void ClearAllData()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        PlayerPrefs.Save();
    }
}
