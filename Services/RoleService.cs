
// Services/RoleService.cs
public class RoleService {
    public bool CanAccessAdminDashboard(string role) {
        return role == "admin";
    }
}
