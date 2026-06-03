using System;
using System.Data;
using System.Data.SQLite;
using System.Collections.Generic;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Database
{
    public class StudentRepository : BaseRepository
    {
        public DataTable GetStudentsAsTable()
        {
            string sql = "SELECT student_id AS Id, name AS Name, roll_no AS RollNo, age AS Age, class_name AS Class FROM Student WHERE is_active = 1";
            return ExecuteReader(sql);
        }

        public bool AddStudent(Student s)
        {
            string sql = @"
                INSERT INTO Student (name, roll_no, age, class_name, is_active, created_date)
                VALUES (@name, @rollno, @age, @class, 1, @date)";
            return ExecuteNonQuery(sql, new[]
            {
                new SQLiteParameter("@name",   s.Name),
                new SQLiteParameter("@rollno", s.RollNo),
                new SQLiteParameter("@age",    s.Age),
                new SQLiteParameter("@class",  s.ClassName),
                new SQLiteParameter("@date",   DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            }) > 0;
        }

        public bool UpdateStudent(Student s)
        {
            string sql = "UPDATE Student SET name=@name, roll_no=@rollno, age=@age, class_name=@class WHERE student_id=@id";
            return ExecuteNonQuery(sql, new[]
            {
                new SQLiteParameter("@name",   s.Name),
                new SQLiteParameter("@rollno", s.RollNo),
                new SQLiteParameter("@age",    s.Age),
                new SQLiteParameter("@class",  s.ClassName),
                new SQLiteParameter("@id",     s.StudentId)
            }) > 0;
        }

        public bool DeleteStudent(int id)
        {
            return ExecuteNonQuery(
                "UPDATE Student SET is_active = 0 WHERE student_id = @id",
                new[] { new SQLiteParameter("@id", id) }
            ) > 0;
        }

        public int GetStudentCount()
        {
            object result = ExecuteScalar("SELECT COUNT(*) FROM Student WHERE is_active = 1");
            return result != null ? Convert.ToInt32(result) : 0;
        }
    }
}