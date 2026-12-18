using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using TMPro;

public class Leaderboard : MonoBehaviour
{
    [Header("Leaderboard UI")]
    [SerializeField]
    public List<TextMeshProUGUI> names;

    [SerializeField]
    public List<TextMeshProUGUI> scores;

    public TMP_Text[] rankingPlayer;

    [Header("Loading and Error UI")]
    public GameObject loading_Checking;
    public GameObject no_Internet;

    [Header("Configuration")]
    [SerializeField, Min(1f)]
    private float requestTimeout = 15f;

    private bool isLoading;
    private int requestId;

    private void Start()
    {
        UpdateRankingUI();

        SetPanelActive(loading_Checking, false);
        SetPanelActive(no_Internet, false);
    }

    #region UI Management

    private void SetPanelActive(GameObject panel, bool state)
    {
        if (panel != null && panel.activeSelf != state)
        {
            panel.SetActive(state);
        }
    }

    private void StartLoading()
    {
        isLoading = true;

        SetPanelActive(loading_Checking, true);
        SetPanelActive(no_Internet, false);
    }

    private void StopLoading()
    {
        isLoading = false;

        SetPanelActive(loading_Checking, false);
    }

    private void ShowError(string message)
    {
        StopLoading();

        SetPanelActive(no_Internet, true);

        Debug.LogWarning("[Leaderboard] " + message);
    }

    private void UpdateRankingUI()
    {
        int rank = PlayerPrefs.GetInt("CC_RankWeek", -1) == UnityLeaderboardService.Week
            ? PlayerPrefs.GetInt("PlayerRanking", 0) : 0;

        string rankText = rank > 0
            ? "#" + rank
            : "--";

        if (rankingPlayer == null)
            return;

        foreach (TMP_Text text in rankingPlayer)
        {
            if (text != null)
            {
                text.text = rankText;
            }
        }
    }

    #endregion

    #region Public Methods

    public void GetLeaderboard()
    {
        RefreshLeaderboard(false);
    }

    public void SetLeaderboardEntry(string username, int score)
    {
        RefreshLeaderboard(true);
    }

    public void OnLeaderboardClick()
    {
        RefreshLeaderboard(true);
    }

    public void OnClickRetryBtn()
    {
        RefreshLeaderboard(true);
    }

    #endregion

    #region Leaderboard Requests

    private bool IsRequestValid(int currentRequest)
    {
        return this != null &&
               isActiveAndEnabled &&
               currentRequest == requestId &&
               isLoading;
    }

    private async void RefreshLeaderboard(bool sync)
    {
        if (this == null ||
            isLoading ||
            !isActiveAndEnabled)
        {
            return;
        }

        int currentRequest = ++requestId;

        StartLoading();

        if (!IsRequestValid(currentRequest))
            return;

        try
        {
            await WithTimeout(
                LoadLeaderboardAsync(sync, currentRequest)
            );

            if (!IsRequestValid(currentRequest))
                return;

            StopLoading();
        }
        catch (Exception exception)
        {
            if (!IsRequestValid(currentRequest))
                return;

            requestId++;

            ShowError(exception.Message);
        }
    }

    private async Task LoadLeaderboardAsync(
        bool sync,
        int currentRequest)
    {
        if (!IsRequestValid(currentRequest))
            return;

        if (sync)
        {
            await UnityLeaderboardService.SyncProfileAsync();

            if (!IsRequestValid(currentRequest))
                return;
        }

        int loadedWeek = UnityLeaderboardService.Week;
        int count = Mathf.Min(
            names != null ? names.Count : 0,
            scores != null ? scores.Count : 0
        );

        var result = await UnityLeaderboardService
            .GetScoresAsync(Mathf.Clamp(count, 1, 100));

        if (!IsRequestValid(currentRequest))
            return;

        if (result == null || result.Results == null)
        {
            throw new InvalidOperationException(
                "Invalid leaderboard response."
            );
        }

        for (int i = 0; i < count; i++)
        {
            if (i < result.Results.Count)
            {
                var entry = result.Results[i];

                if (names[i] != null)
                {
                    names[i].text =
                        UnityLeaderboardService.DisplayName(
                            entry.PlayerName
                        );
                }

                if (scores[i] != null)
                {
                    scores[i].text =
                        entry.Score.ToString("0");
                }
            }
            else
            {
                if (names[i] != null)
                    names[i].text = "---";

                if (scores[i] != null)
                    scores[i].text = "0";
            }
        }

        if (!IsRequestValid(currentRequest))
            return;

        int playerRank = 0;

        if (UnityLeaderboardService.WeeklyBest > 0)
        {
            var playerEntry = await UnityLeaderboardService
                .GetPlayerScoreAsync();

            if (!IsRequestValid(currentRequest))
                return;

            if (playerEntry != null)
            {
                // Unity leaderboard ranks start from zero.
                playerRank = playerEntry.Rank + 1;
            }
        }

        if (!IsRequestValid(currentRequest))
            return;

        PlayerPrefs.SetInt("CC_RankWeek", loadedWeek);
        PlayerPrefs.SetInt("PlayerRanking", playerRank);
        PlayerPrefs.Save();

        UpdateRankingUI();
    }

    #endregion

    #region Timeout Management

    private async Task WithTimeout(Task task)
    {
        float timeoutSeconds = Mathf.Max(1f, requestTimeout);

        Task timeout = Task.Delay(
            TimeSpan.FromSeconds(timeoutSeconds)
        );

        Task completed = await Task.WhenAny(task, timeout);

        if (completed != task)
        {
            // Observe errors from unfinished requests.
            _ = ObserveTaskAsync(task);

            throw new TimeoutException(
                "Leaderboard request timed out."
            );
        }

        await task;
    }

    private async Task ObserveTaskAsync(Task task)
    {
        try
        {
            await task;
        }
        catch (Exception exception)
        {
            Debug.LogWarning(
                "[Leaderboard] Background request: " +
                exception.Message
            );
        }
    }

    #endregion

    #region Unity Lifecycle

    private void OnDisable()
    {
        // Invalidate all pending requests.
        requestId++;
        isLoading = false;

        SetPanelActive(loading_Checking, false);
        SetPanelActive(no_Internet, false);
    }

    private void OnDestroy()
    {
        // Do not access destroyed UI objects here.
        requestId++;
        isLoading = false;
    }

    #endregion
}