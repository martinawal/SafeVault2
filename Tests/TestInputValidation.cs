// Tests/TestInputValidation.cs
using NUnit.Framework;

[TestFixture]
public class TestInputValidation {
    [Test]
    public void TestForSQLInjection() {
        var handler = new DatabaseHandler();
        Assert.DoesNotThrow(() => handler.InsertUser("Robert'); DROP TABLE Users;--", "test@example.com", "hash", "user"));
    }

    [Test]
    public void TestForXSS() {
        string maliciousInput = "<script>alert('XSS');</script>";
        string sanitized = InputSanitizer.SanitizeUsername(maliciousInput);
        Assert.IsFalse(sanitized.Contains("<script>"));
    }
}
