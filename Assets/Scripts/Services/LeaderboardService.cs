using System.Threading.Tasks;
using Unity.Services.Authentication;
using Unity.Services.Leaderboards;
using Unity.Services.Leaderboards.Models;

public static class LeaderboardService
{
    private const string LeaderboardId =
        "global_highscore";

    public static async Task SubmitScoreAsync(int score)
    {
        if (score <= 0)
            return;

        await UnityServicesManager.InitializeAsync();

        await LeaderboardsService.Instance
            .AddPlayerScoreAsync(LeaderboardId, score);
    }

    public static async Task<LeaderboardScoresPage>
        GetTopScoresAsync()
    {
        await UnityServicesManager.InitializeAsync();

        return await LeaderboardsService.Instance
            .GetScoresAsync(
                LeaderboardId,
                new GetScoresOptions
                {
                    Offset = 0,
                    Limit = 20
                });
    }

    public static async Task<LeaderboardEntry>
        GetPlayerScoreAsync()
    {
        await UnityServicesManager.InitializeAsync();

        return await LeaderboardsService.Instance
            .GetPlayerScoreAsync(LeaderboardId);
    }

    public static async Task UpdateNameAsync(string name)
    {
        await UnityServicesManager.InitializeAsync();

        await AuthenticationService.Instance
            .UpdatePlayerNameAsync(name.Trim());
    }
}