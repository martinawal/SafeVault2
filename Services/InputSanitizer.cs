// Services/InputSanitizer.cs
using System.Text.RegularExpressions;

public static class InputSanitizer {
    public static string SanitizeUsername(string username) {
        return Regex.Replace(username, @"[^a-zA-Z0-9]", "");
    }

    public static string SanitizeEmail(string email) {
        return Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$") ? email : string.Empty;
    }
}
