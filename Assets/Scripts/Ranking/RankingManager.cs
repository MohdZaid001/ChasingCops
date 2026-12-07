using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.UIElements;

public class RankingManager : MonoBehaviour
{
    public ScoreManager scoreManager;
    bool back;
    public GameObject playerRankingView;
    public TMP_Text[] playerName;

    [Header("Sign in")]
    public GameObject playerSigninPanel;
    public TMP_InputField playerNameIP;
    public UnityEngine.UI.Button viewRankingsBtn;
    [Header("Sign in")]
    public GameObject playerUpdatePanel;
    public TMP_InputField playerUpdateName;
    public UnityEngine.UI.Button UpdateBtn;

    // Update is called once per frame
    void Update()
    {
        foreach(var playerName in playerName)
        {
            playerName.text = PlayerPrefs.GetString("Name");
        }
        if (!PlayerPrefs.HasKey("Name"))
        {
            playerSigninPanel.SetActive(true);
            playerRankingView.SetActive(false);
        }
        if (!string.IsNullOrWhiteSpace(playerNameIP.text))
        {
            viewRankingsBtn.interactable = true;
        }
        else
        {
            viewRankingsBtn.interactable = false;
        }

        if (string.IsNullOrEmpty(playerUpdateName.text))
        {
            UpdateBtn.GetComponentInChildren<TMP_Text>().text = "Back";
            back = true;
        }
        else if (playerUpdateName.text == PlayerPrefs.GetString("Name"))
        {
            UpdateBtn.GetComponentInChildren<TMP_Text>().text = "Back";
            back = true;
        }
        else
        {
            UpdateBtn.GetComponentInChildren<TMP_Text>().text = "Update";
            back=false;
        }
    }

    public void OnClickViewRankings()
    {
        PlayerPrefs.SetString("Name", playerNameIP.text);
        scoreManager.SubmitScore();
        playerSigninPanel.SetActive(false);
        playerRankingView.SetActive(true);
    }

    public void OpenUpdateNamePanel()
    {
        playerUpdateName.text = PlayerPrefs.GetString("Name");
        playerSigninPanel.SetActive(false);
        playerUpdatePanel.SetActive(true);
    }

    public void OnClickUpdate()
    {
        if (!back)
        {
            PlayerPrefs.SetString("Name", playerUpdateName.text);
            scoreManager.SubmitScore();
            playerSigninPanel.SetActive(false);
            playerUpdatePanel.SetActive(false);
        }
        else
        {
            playerSigninPanel.SetActive(false);
            playerUpdatePanel.SetActive(false);
        }

    }
}
