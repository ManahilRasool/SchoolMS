using System;
using System.Data.SQLite;
using System.IO;

namespace SchoolManagementSystem.Database
{
    public static class DBConnection
    {
        private static string _databasePath = string.Empty;
        private static string _connectionString = string.Empty;

        public static string DatabasePath
        {
            get
            {
                if (string.IsNullOrEmpty(_databasePath))
                {
                    string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
                    _databasePath = Path.Combine(baseDirectory, "Database", "SchoolSystem.db");
                }
                return _databasePath;
            }
        }

        public static string ConnectionString
        {
            get
            {
                if (string.IsNullOrEmpty(_connectionString))
                {
                    _connectionString = $"Data Source={DatabasePath};Version=3;Journal Mode=WAL;";
                }
                return _connectionString;
            }
        }

        public static SQLiteConnection GetConnection()
        {
            return new SQLiteConnection(ConnectionString);
        }

        public static bool TestConnection()
        {
            try
            {
                if (!File.Exists(DatabasePath))
                    return false;
                using (var conn = GetConnection())
                {
                    conn.Open();
                    return conn.State == System.Data.ConnectionState.Open;
                }
            }
            catch { return false; }
        }
    }
}