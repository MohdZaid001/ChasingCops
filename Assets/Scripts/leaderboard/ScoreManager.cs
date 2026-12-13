using UnityEngine;
using UnityEngine.Events;
using System;

public class ScoreManager : MonoBehaviour
{
    public UnityEvent<string, int> submitScoreEvent;

    public async void SubmitScore()
    {
        try
        {
            await UnityLeaderboardService
                .SyncProfileAsync();

            submitScoreEvent?.Invoke(
                PlayerPrefs.GetString("Name", "Guest"),
                PlayerPrefs.GetInt("HighScore", 0));
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                "[ScoreManager] " + exception.Message);
        }
    }
}