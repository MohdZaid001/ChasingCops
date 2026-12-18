using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Unity.Services.Core;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;

public static class UnityLeaderboardService
{
    private const string LeaderboardId = "global_highscore";

    // Week starts Saturday 00:00 India time. UGS must use the same boundary.
    public static int Week
    {
        get
        {
            var today = System.DateTime.UtcNow.AddMinutes(330).Date;
            return (int)((today - new System.DateTime(1970, 1, 3)).Days / 7);
        }
    }

    public static int WeeklyBest =>
        PlayerPrefs.GetInt("CC_BestWeek", -1) == Week
            ? PlayerPrefs.GetInt("CC_WeeklyBest", 0) : 0;

    public static bool RecordWeekly(int score, int runWeek)
    {
        if (runWeek != Week || score <= WeeklyBest) return false;
        PlayerPrefs.SetInt("CC_BestWeek", runWeek);
        PlayerPrefs.SetInt("CC_WeeklyBest", score);
        PlayerPrefs.SetInt("LeaderboardPending", 1);
        return true;
    }

    private static readonly SemaphoreSlim serviceLock =
        new SemaphoreSlim(1, 1);

    public static async Task InitializeAsync()
    {
        await serviceLock.WaitAsync();

        try
        {
            if (UnityServices.State !=
                ServicesInitializationState.Initialized)
            {
                await UnityServices.InitializeAsync();
            }

            if (!AuthenticationService.Instance.IsSignedIn)
            {
                await AuthenticationService.Instance
                    .SignInAnonymouslyAsync();
            }
        }
        finally
        {
            serviceLock.Release();
        }
    }

    public static async Task SyncProfileAsync()
    {
        if (PlayerPrefs.GetInt("LeaderboardJoined", 0) != 1)
            return;

        await InitializeAsync();

        string name = PlayerPrefs
            .GetString("Name", "").Trim();



        string playerId =
            AuthenticationService.Instance.PlayerId;

        string nameKey = "UGS_Name_" + playerId;
        string scoreKey = "CC_GlobalWeeklyUpload_" + playerId;

        await serviceLock.WaitAsync();

        try
        {
            if (!string.IsNullOrWhiteSpace(name) &&
                PlayerPrefs.GetString(nameKey, "") != name)
            {
                await AuthenticationService.Instance
                    .UpdatePlayerNameAsync(name);

                PlayerPrefs.SetString(nameKey, name);
                PlayerPrefs.Save();
            }

            int week = Week;
            int score = WeeklyBest;
            if (score > 0 && week == Week &&
                (PlayerPrefs.GetInt(scoreKey + "_Week", -1) != week ||
                 score > PlayerPrefs.GetInt(scoreKey, 0)))
            {
                await LeaderboardsService.Instance
                    .AddPlayerScoreAsync(
                        LeaderboardId, score);

                PlayerPrefs.SetInt(scoreKey + "_Week", week);
                PlayerPrefs.SetInt(scoreKey, score);
                PlayerPrefs.Save();
            }
        }
        finally
        {
            serviceLock.Release();
        }
    }

    public static async Task<LeaderboardScoresPage>
        GetScoresAsync(int limit)
    {
        await InitializeAsync();

        return await LeaderboardsService.Instance
            .GetScoresAsync(
                LeaderboardId,
                new GetScoresOptions
                {
                    Offset = 0,
                    Limit = limit
                });
    }

    public static async Task<LeaderboardEntry>
        GetPlayerScoreAsync()
    {
        await InitializeAsync();

        return await LeaderboardsService.Instance
            .GetPlayerScoreAsync(LeaderboardId);
    }

    public static string DisplayName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return "Guest";

        int index = name.LastIndexOf('#');

        if (index > 0)
            return name.Substring(0, index);

        return name;
    }
}