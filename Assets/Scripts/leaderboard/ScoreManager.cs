using UnityEngine;
using UnityEngine.Events;

public class ScoreManager : MonoBehaviour
{
    // Keep the existing Game.unity binding to Leaderboard.SetLeaderboardEntry.
    public UnityEvent<string, int> submitScoreEvent;

    public void SubmitScore()
    {
        if (PlayerPrefs.GetInt("LeaderboardJoined", 0) != 1)
            return;

        string name = PlayerPrefs.GetString("Name", "").Trim();
        if (string.IsNullOrWhiteSpace(name))
            return;

        // The listener owns the sync, loading UI, 10-second scene timeout
        // and retry path. A separate network call here bypasses that UI.
        submitScoreEvent?.Invoke(name, PlayerPrefs.GetInt("HighScore", 0));
    }
}
