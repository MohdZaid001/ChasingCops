using System;
using UnityEngine;

public static class AdFreeService
{
    private const string ExpiryKey = "AdFreeExpiry";
    private const int Duration = 86400;

    public static long RemainingSeconds
    {
        get
        {
            long.TryParse(
                PlayerPrefs.GetString(ExpiryKey, "0"),
                out long expiry
            );

            long now = DateTimeOffset.UtcNow
                .ToUnixTimeSeconds();

            return Math.Max(0, expiry - now);
        }
    }

    public static bool IsAdFree =>
        RemainingSeconds > 0;

    public static void Activate24Hours()
    {
        long expiry = DateTimeOffset.UtcNow
            .ToUnixTimeSeconds() + Duration;

        PlayerPrefs.SetString(
            ExpiryKey, expiry.ToString());

        PlayerPrefs.SetInt("AD_Free_24", 1);
        PlayerPrefs.Save();
    }

    public static void Clear()
    {
        PlayerPrefs.DeleteKey(ExpiryKey);
        PlayerPrefs.SetInt("AD_Free_24", 0);
        PlayerPrefs.Save();
    }

    public static string TimeRemaining()
    {
        TimeSpan time = TimeSpan.FromSeconds(
            RemainingSeconds);

        return $"{(int)time.TotalHours:D2}h " +
               $"{time.Minutes:D2}m " +
               $"{time.Seconds:D2}s";
    }
}