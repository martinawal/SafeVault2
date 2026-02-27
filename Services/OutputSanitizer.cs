// Services/OutputSanitizer.cs
using System.Web;

public static class OutputSanitizer {
    public static string EscapeOutput(string input) {
        return HttpUtility.HtmlEncode(input);
    }
}
