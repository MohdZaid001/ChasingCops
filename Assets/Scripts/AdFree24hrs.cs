using System;
using UnityEngine;

public class AdFree24hrs : MonoBehaviour
{
    public static AdFree24hrs instance;
    public float timeValue = 60; // 24 hours in seconds
    private float timeLeft;
    private bool timerRunning = false;


    void Start()
    {
        if (PlayerPrefs.GetInt("AD_Free_24", 0) == 1)
        {
            if (PlayerPrefs.HasKey("TimeLeft"))
            {
                timeLeft = PlayerPrefs.GetFloat("TimeLeft");
            }
            if (DateTime.Now >= LoadDate("ThatDate"))
            {
                TimeSpan diff = DateTime.Now - LoadDate("ThatDate");
                Debug.Log(diff);

                timeValue = (float)(timeLeft - diff.TotalSeconds);
            }
            else
            {
                timeValue = 0;

            }
        }       
    }

    void Update()
    {
        if (PlayerPrefs.GetInt("AD_Free_24", 0) == 1 && !timerRunning)
        {
            InvokeRepeating("CountDown", 0, 1); // Call CountDown() every second
            timerRunning = true;
        }
    }

    private void CountDown()
    {
        timeValue = timeValue - 1; // Deduct one second

        PlayerPrefs.SetFloat("TimeLeft", timeValue);
        SaveDate("ThatDate", DateTime.Now);

        if (timeValue <= 0)
        {
            PlayerPrefs.SetInt("AD_Free_24", 0);
            Debug.Log("NO ADs FREE");
            timeValue = 60; // Reset to 24 hours
            CancelInvoke("CountDown");
            timerRunning = false;
            PlayerPrefs.DeleteKey("TimeLeft");
            if(GetComponent<GameManager>().play == false)
            {
                GetComponent<AdsManager>().LoadBanner();
                GetComponent<AdsManager>().LoadInterstitial();
                GetComponent<AdsManager>().InterstitialADWatch();

            }
        }
    }

    public string TimeRemaining()
    {
        int hours = Mathf.FloorToInt(timeValue / 3600);
        int minutes = Mathf.FloorToInt((timeValue % 3600) / 60);
        int seconds = Mathf.FloorToInt(timeValue % 60);

        return string.Format("{0:D2}h {1:D2}m {2:D2}s", hours, minutes, seconds);
    }

    // Method to save a date in PlayerPrefs
    void SaveDate(string key, DateTime date)
    {
        PlayerPrefs.SetString(key, date.ToString());
        PlayerPrefs.Save();
    }

    // Method to load a date from PlayerPrefs
    DateTime LoadDate(string key)
    {
        string dateString = PlayerPrefs.GetString(key);
        if (!string.IsNullOrEmpty(dateString))
        {
            return DateTime.Parse(dateString);
        }
        else
        {
            return DateTime.MinValue; // Return a default value if no date is found
        }
    }


}
