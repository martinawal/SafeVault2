// Tests/TestSecurityFixes.cs
[TestFixture]
public class TestSecurityFixes {
    [Test]
    public void TestSQLInjectionAttempt() {
        var handler = new DatabaseHandler();
        Assert.DoesNotThrow(() => handler.InsertUser("Robert'); DROP TABLE Users;--", "safe@example.com", "hash", "user"));
    }

    [Test]
    public void TestXSSAttempt() {
        string malicious = "<script>alert('XSS');</script>";
        string safeOutput = OutputSanitizer.EscapeOutput(malicious);
        Assert.IsFalse(safeOutput.Contains("<script>"));
    }
}
