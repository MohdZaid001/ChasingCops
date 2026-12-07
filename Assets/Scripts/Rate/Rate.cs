using UnityEngine;
using System;
using System.Globalization;

public class Rate : MonoBehaviour
{
    public GameObject rateUsPanel;

    private void Start()
    {
        rateUsPanel.SetActive(false);

        if (!PlayerPrefs.HasKey("Rate"))
        {
            PlayerPrefs.SetInt("Rate", 0);
        }
        PlayerPrefs.SetInt("Rate", PlayerPrefs.GetInt("Rate") + 1);
        if (PlayerPrefs.GetInt("Rate") >= 8)
        {
            rateUsPanel.SetActive(true);
            PlayerPrefs.SetInt("Rate", 0);
        }
    }
    

    private void OpenPlayStore()
    {
        string packageName = "com.PlayStoneStudios.ChasingCops";

        string playStoreUrl = "market://details?id=" + packageName;

        Application.OpenURL(playStoreUrl);
    }
    public void OnRateUsButtonClick()
    {
        OpenPlayStore();
    }

   
}

