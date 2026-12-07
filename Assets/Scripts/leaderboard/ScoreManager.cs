using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class ScoreManager : MonoBehaviour
{
    public UnityEvent<string, int> submitScoreEvent;

    public void SubmitScore()
    {
        submitScoreEvent.Invoke(PlayerPrefs.GetString("Name","Guest"), PlayerPrefs.GetInt("HighScore",0));
    }

}
