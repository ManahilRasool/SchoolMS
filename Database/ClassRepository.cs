using System;
using System.Data;
using System.Data.SQLite;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Database
{
    public class ClassRepository : BaseRepository
    {
        public DataTable GetClassesAsTable()
        {
            string sql = "SELECT class_id AS Id, class_name AS ClassName, section AS Section, class_teacher AS ClassTeacher FROM Class WHERE is_active = 1";
            return ExecuteReader(sql);
        }

        public bool AddClass(Class c)
        {
            string sql = @"
                INSERT INTO Class (class_name, section, class_teacher, is_active, created_date)
                VALUES (@name, @section, @teacher, 1, @date)";
            return ExecuteNonQuery(sql, new[]
            {
                new SQLiteParameter("@name",    c.ClassName),
                new SQLiteParameter("@section", c.Section),
                new SQLiteParameter("@teacher", c.ClassTeacher),
                new SQLiteParameter("@date",    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            }) > 0;
        }

        public bool UpdateClass(Class c)
        {
            string sql = "UPDATE Class SET class_name=@name, section=@section, class_teacher=@teacher WHERE class_id=@id";
            return ExecuteNonQuery(sql, new[]
            {
                new SQLiteParameter("@name",    c.ClassName),
                new SQLiteParameter("@section", c.Section),
                new SQLiteParameter("@teacher", c.ClassTeacher),
                new SQLiteParameter("@id",      c.ClassId)
            }) > 0;
        }

        public bool DeleteClass(int id)
        {
            return ExecuteNonQuery(
                "UPDATE Class SET is_active = 0 WHERE class_id = @id",
                new[] { new SQLiteParameter("@id", id) }
            ) > 0;
        }

        public int GetClassCount()
        {
            object result = ExecuteScalar("SELECT COUNT(*) FROM Class WHERE is_active = 1");
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}