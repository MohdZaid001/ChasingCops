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

    // All-time highest score
    public static int BestScore =>
        PlayerPrefs.GetInt("HighScore", 0);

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

        await serviceLock.WaitAsync();

        try
        {
            string name = PlayerPrefs
                .GetString("Name", "").Trim();

            if (string.IsNullOrWhiteSpace(name))
                return;

            string playerId =
                AuthenticationService.Instance.PlayerId;

            string nameKey = "UGS_Name_" + playerId;

            string scoreKey =
                "CC_AllTimeUpload_" + playerId;

            // Update player name only when changed
            if (PlayerPrefs.GetString(nameKey, "") != name)
            {
                await AuthenticationService.Instance
                    .UpdatePlayerNameAsync(name);

                PlayerPrefs.SetString(nameKey, name);
                PlayerPrefs.Save();
            }

            // Upload all-time highest score
            int score = BestScore;

            if (score > 0 &&
                score > PlayerPrefs.GetInt(scoreKey, 0))
            {
                await LeaderboardsService.Instance
                    .AddPlayerScoreAsync(
                        LeaderboardId, score);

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