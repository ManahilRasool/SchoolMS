using System;
using System.Data.SQLite;
using System.IO;

namespace SchoolManagementSystem.Database
{
    public static class DBInitialize
    {
        public static void InitializeAll()
        {
            string dbFolder = Path.GetDirectoryName(DBConnection.DatabasePath);
            if (!Directory.Exists(dbFolder))
                Directory.CreateDirectory(dbFolder);

            if (!File.Exists(DBConnection.DatabasePath))
                SQLiteConnection.CreateFile(DBConnection.DatabasePath);

            CreateUsersTable();
            CreateTeacherTable();
            CreateStudentTable();
            CreateClassTable();
            CreateFeeTable();
            SeedDefaultAdmin();
        }

        private static void CreateUsersTable()
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Users (
                    user_id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    username      TEXT    NOT NULL UNIQUE,
                    password_hash TEXT    NOT NULL,
                    full_name     TEXT    NOT NULL,
                    user_type     TEXT    NOT NULL DEFAULT 'user',
                    is_active     INTEGER NOT NULL DEFAULT 1,
                    created_date  TEXT    NOT NULL
                );";
            Execute(sql);
        }

        private static void CreateTeacherTable()
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Teacher (
                    teacher_id   INTEGER PRIMARY KEY AUTOINCREMENT,
                    name         TEXT NOT NULL,
                    subject      TEXT NOT NULL,
                    salary       TEXT NOT NULL,
                    is_active    INTEGER NOT NULL DEFAULT 1,
                    created_date TEXT NOT NULL
                );";
            Execute(sql);
        }

        private static void CreateStudentTable()
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Student (
                    student_id   INTEGER PRIMARY KEY AUTOINCREMENT,
                    name         TEXT NOT NULL,
                    roll_no      TEXT NOT NULL,
                    age          TEXT,
                    class_name   TEXT NOT NULL,
                    is_active    INTEGER NOT NULL DEFAULT 1,
                    created_date TEXT NOT NULL
                );";
            Execute(sql);
        }

        private static void CreateClassTable()
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Class (
                    class_id      INTEGER PRIMARY KEY AUTOINCREMENT,
                    class_name    TEXT NOT NULL,
                    section       TEXT NOT NULL,
                    class_teacher TEXT NOT NULL,
                    is_active     INTEGER NOT NULL DEFAULT 1,
                    created_date  TEXT NOT NULL
                );";
            Execute(sql);
        }

        private static void CreateFeeTable()
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Fee (
                    fee_id       INTEGER PRIMARY KEY AUTOINCREMENT,
                    student_name TEXT NOT NULL,
                    monthly_fee  TEXT NOT NULL,
                    paid_status  TEXT NOT NULL,
                    created_date TEXT NOT NULL
                );";
            Execute(sql);
        }

        private static void SeedDefaultAdmin()
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand("SELECT COUNT(*) FROM Users;", conn))
                {
                    long count = (long)cmd.ExecuteScalar();
                    if (count > 0) return;
                }

                string passwordHash = BCrypt.Net.BCrypt.HashPassword("admin123", workFactor: 11);
                string insertSql = @"
                    INSERT INTO Users (username, password_hash, full_name, user_type, is_active, created_date)
                    VALUES ('admin', @hash, 'Administrator', 'admin', 1, @date);";

                using (var cmd = new SQLiteCommand(insertSql, conn))
                {
                    cmd.Parameters.AddWithValue("@hash", passwordHash);
                    cmd.Parameters.AddWithValue("@date", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void Execute(string sql)
        {
            using (var conn = DBConnection.GetConnection())
            {
                conn.Open();
                using (var cmd = new SQLiteCommand(sql, conn))
                    cmd.ExecuteNonQuery();
            }
        }
    }
}