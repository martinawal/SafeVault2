// Tests/TestAuth.cs
[TestFixture]
public class TestAuth {
    [Test]
    public void TestInvalidLogin() {
        var auth = new AuthService();
        string hashed = auth.HashPassword("securePass");
        Assert.IsFalse(auth.VerifyPassword("wrongPass", hashed));
    }

    [Test]
    public void TestAdminAccess() {
        var roleService = new RoleService();
        Assert.IsTrue(roleService.CanAccessAdminDashboard("admin"));
        Assert.IsFalse(roleService.CanAccessAdminDashboard("user"));
    }
}
