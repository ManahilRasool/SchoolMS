using System;
using System.Data;
using System.Data.SQLite;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Database
{
    public class TeacherRepository : BaseRepository
    {
        public DataTable GetTeachersAsTable()
        {
            string sql = "SELECT teacher_id AS Id, name AS Name, subject AS Subject, salary AS Salary FROM Teacher WHERE is_active = 1";
            return ExecuteReader(sql);
        }

        public bool AddTeacher(Teacher t)
        {
            string sql = @"
                INSERT INTO Teacher (name, subject, salary, is_active, created_date)
                VALUES (@name, @subject, @salary, 1, @date)";
            return ExecuteNonQuery(sql, new[]
            {
                new SQLiteParameter("@name",    t.Name),
                new SQLiteParameter("@subject", t.Subject),
                new SQLiteParameter("@salary",  t.Salary),
                new SQLiteParameter("@date",    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            }) > 0;
        }

        public bool UpdateTeacher(Teacher t)
        {
            string sql = "UPDATE Teacher SET name=@name, subject=@subject, salary=@salary WHERE teacher_id=@id";
            return ExecuteNonQuery(sql, new[]
            {
                new SQLiteParameter("@name",    t.Name),
                new SQLiteParameter("@subject", t.Subject),
                new SQLiteParameter("@salary",  t.Salary),
                new SQLiteParameter("@id",      t.TeacherId)
            }) > 0;
        }

        public bool DeleteTeacher(int id)
        {
            return ExecuteNonQuery(
                "UPDATE Teacher SET is_active = 0 WHERE teacher_id = @id",
                new[] { new SQLiteParameter("@id", id) }
            ) > 0;
        }

        public int GetTeacherCount()
        {
            object result = ExecuteScalar("SELECT COUNT(*) FROM Teacher WHERE is_active = 1");
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}