using System.Data.SQLite;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Database
{
    public class UserRepository : BaseRepository
    {
        public User Authenticate(string username, string password)
        {
            string sql = @"
                SELECT user_id, username, password_hash, full_name, user_type, is_active, created_date
                FROM Users WHERE username = @username AND is_active = 1";

            var user = ExecuteSingle(sql, MapUser,
                new[] { new SQLiteParameter("@username", username) });

            if (user != null && BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return user;

            return null;
        }

        public User GetUserById(int id)
        {
            string sql = "SELECT user_id, username, password_hash, full_name, user_type, is_active, created_date FROM Users WHERE user_id = @id";
            return ExecuteSingle(sql, MapUser, new[] { new SQLiteParameter("@id", id) });
        }

        public bool ChangePassword(int userId, string currentPassword, string newPassword)
        {
            var user = GetUserById(userId);
            if (user == null || !BCrypt.Net.BCrypt.Verify(currentPassword, user.PasswordHash))
                return false;

            string newHash = BCrypt.Net.BCrypt.HashPassword(newPassword, workFactor: 11);
            return ExecuteNonQuery(
                "UPDATE Users SET password_hash = @hash WHERE user_id = @id",
                new[] { new SQLiteParameter("@hash", newHash), new SQLiteParameter("@id", userId) }
            ) > 0;
        }

        private User MapUser(SQLiteDataReader r) => new User
        {
            UserId = GetInt(r, "user_id"),
            Username = GetString(r, "username"),
            PasswordHash = GetString(r, "password_hash"),
            FullName = GetString(r, "full_name"),
            UserType = GetString(r, "user_type"),
            IsActive = GetBoolean(r, "is_active"),
            CreatedDate = GetDateTime(r, "created_date")
        };
    }
}