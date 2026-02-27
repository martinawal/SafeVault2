// Services/DatabaseHandler.cs
using MySql.Data.MySqlClient;

public class DatabaseHandler {
    private readonly string connectionString = "server=localhost;database=SafeVault;user=root;password=securePass;";

    public void InsertUser(string username, string email, string passwordHash, string role) {
        using (var conn = new MySqlConnection(connectionString)) {
            conn.Open();
            string query = "INSERT INTO Users (Username, Email, PasswordHash, Role) VALUES (@username, @email, @passwordHash, @role)";
            using (var cmd = new MySqlCommand(query, conn)) {
                cmd.Parameters.AddWithValue("@username", username);
                cmd.Parameters.AddWithValue("@email", email);
                cmd.Parameters.AddWithValue("@passwordHash", passwordHash);
                cmd.Parameters.AddWithValue("@role", role);
                cmd.ExecuteNonQuery();
            }
        }
    }
}
