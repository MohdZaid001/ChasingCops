using System.Text.RegularExpressions;

public static class NameModeration
{
    private static readonly string[] bannedWords =
    {
        "fuck",
        "shit",
        "bitch",
        "asshole",
        "bastard",
        "madarchod",
        "behenchod",
        "bhenchod",
        "chutiya",
        "gandu",
        "bsdk"
    };

    public static bool IsAllowed(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return false;

        name = name.Trim();

        if (name.Length < 3 || name.Length > 20)
            return false;

        if (!Regex.IsMatch(name, @"^[a-zA-Z0-9_-]+$"))
            return false;

        string cleanName = name.ToLowerInvariant();

        cleanName = cleanName
            .Replace("_", "")
            .Replace("-", "")
            .Replace("0", "o")
            .Replace("1", "i")
            .Replace("3", "e")
            .Replace("4", "a")
            .Replace("5", "s")
            .Replace("7", "t");

        foreach (string word in bannedWords)
        {
            if (cleanName.Contains(word))
                return false;
        }

        return true;
    }
}