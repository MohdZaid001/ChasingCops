using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Dan.Main;

public class Leaderboard : MonoBehaviour
{
    [Header("Leaderboard UI")]
    [SerializeField] public List<TextMeshProUGUI> names;
    [SerializeField] public List<TextMeshProUGUI> scores;

    public TMP_Text[] rankingPlayer;

    [Header("Loading and Error UI")]
    public GameObject loading_Checking;
    public GameObject no_Internet;

    [Header("Configuration")]
    [SerializeField]
    private string leaderboardPublicKey =
        "8caacec331bd68c6352849d8bc3c94b0b74b0ff7b22f8ddd53bab809e280567c";

    [SerializeField] private float requestTimeout = 10f;

    private float timer;
    private bool isLoading;
    private int requestId;

    private void Start()
    {
        UpdateRankingUI();

        loading_Checking.SetActive(false);
        no_Internet.SetActive(false);
    }

    private void Update()
    {
        if (!isLoading)
            return;

        timer += Time.unscaledDeltaTime;

        if (timer >= requestTimeout)
        {
            requestId++;
            ShowError("Leaderboard request timed out.");
        }
    }

    private void StartLoading()
    {
        timer = 0f;
        isLoading = true;

        loading_Checking.SetActive(true);
        no_Internet.SetActive(false);
    }

    private void StopLoading()
    {
        timer = 0f;
        isLoading = false;

        loading_Checking.SetActive(false);
    }

    private void ShowError(string message)
    {
        StopLoading();
        no_Internet.SetActive(true);

        Debug.LogWarning(message);
    }

    private void UpdateRankingUI()
    {
        int rank = PlayerPrefs.GetInt("PlayerRanking", 0);

        string rankText = rank > 0
            ? "#" + rank
            : "20+";

        foreach (TMP_Text text in rankingPlayer)
        {
            if (text != null)
                text.text = rankText;
        }
    }

    public void GetLeaderboard()
    {
        if (isLoading)
            return;

        StartLoading();

        int currentRequest = ++requestId;

        LeaderboardCreator.GetLeaderboard(
            leaderboardPublicKey,

            (msg) =>
            {
                if (currentRequest != requestId || !isLoading)
                    return;

                int count = Mathf.Min(
                    names.Count,
                    scores.Count
                );

                string username =
                    PlayerPrefs.GetString("Name", "");

                int highScore =
                    PlayerPrefs.GetInt("HighScore", 0);

                int playerRank = 0;

                // Update leaderboard UI
                for (int i = 0; i < count; i++)
                {
                    if (i < msg.Length)
                    {
                        names[i].text = msg[i].Username;
                        scores[i].text =
                            msg[i].Score.ToString();
                    }
                    else
                    {
                        names[i].text = "Name";
                        scores[i].text = "0";
                    }
                }

                // Find player's ranking
                for (int i = 0; i < msg.Length; i++)
                {
                    if (!string.IsNullOrEmpty(username) &&
                        msg[i].Username == username &&
                        msg[i].Score == highScore)
                    {
                        playerRank = i + 1;
                        break;
                    }
                }

                PlayerPrefs.SetInt(
                    "PlayerRanking",
                    playerRank
                );

                PlayerPrefs.Save();

                UpdateRankingUI();
                StopLoading();
            },

            (msg) =>
            {
                if (currentRequest != requestId || !isLoading)
                    return;

                ShowError(
                    "Failed to get leaderboard: " + msg
                );
            }
        );
    }

    public void SetLeaderboardEntry(
        string username,
        int score)
    {
        if (isLoading)
            return;

        if (string.IsNullOrWhiteSpace(username) ||
            score <= 0)
        {
            GetLeaderboard();
            return;
        }

        StartLoading();

        int currentRequest = ++requestId;

        LeaderboardCreator.UploadNewEntry(
            leaderboardPublicKey,
            username,
            score,

            (msg) =>
            {
                if (currentRequest != requestId || !isLoading)
                    return;

                StopLoading();
                GetLeaderboard();
            },

            (msg) =>
            {
                if (currentRequest != requestId || !isLoading)
                    return;

                ShowError(
                    "Failed to upload score: " + msg
                );
            }
        );
    }

    public void OnClickRetryBtn()
    {
        if (isLoading)
            return;

        no_Internet.SetActive(false);

        OnLeaderboardClick();
    }

    public void OnLeaderboardClick()
    {
        if (isLoading)
            return;

        string username =
            PlayerPrefs.GetString("Name", "");

        int highScore =
            PlayerPrefs.GetInt("HighScore", 0);

        if (!string.IsNullOrWhiteSpace(username) &&
            highScore > 0)
        {
            SetLeaderboardEntry(username, highScore);
        }
        else
        {
            GetLeaderboard();
        }
    }

    private void OnDisable()
    {
        // Ignore pending callbacks when disabled
        requestId++;
        isLoading = false;
        timer = 0f;
    }
}