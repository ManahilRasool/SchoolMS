using System;
using System.Data;
using System.Data.SQLite;
using SchoolManagementSystem.Models;

namespace SchoolManagementSystem.Database
{
    public class FeeRepository : BaseRepository
    {
        public DataTable GetFeesAsTable()
        {
            string sql = "SELECT fee_id AS Id, student_name AS StudentName, monthly_fee AS MonthlyFee, paid_status AS PaidStatus FROM Fee";
            return ExecuteReader(sql);
        }

        public bool AddFee(Fee f)
        {
            string sql = @"
                INSERT INTO Fee (student_name, monthly_fee, paid_status, created_date)
                VALUES (@name, @fee, @status, @date)";
            return ExecuteNonQuery(sql, new[]
            {
                new SQLiteParameter("@name",   f.StudentName),
                new SQLiteParameter("@fee",    f.MonthlyFee),
                new SQLiteParameter("@status", f.PaidStatus),
                new SQLiteParameter("@date",   DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"))
            }) > 0;
        }

        public bool UpdateFee(Fee f)
        {
            string sql = "UPDATE Fee SET student_name=@name, monthly_fee=@fee, paid_status=@status WHERE fee_id=@id";
            return ExecuteNonQuery(sql, new[]
            {
                new SQLiteParameter("@name",   f.StudentName),
                new SQLiteParameter("@fee",    f.MonthlyFee),
                new SQLiteParameter("@status", f.PaidStatus),
                new SQLiteParameter("@id",     f.FeeId)
            }) > 0;
        }

        public bool DeleteFee(int id)
        {
            return ExecuteNonQuery(
                "DELETE FROM Fee WHERE fee_id = @id",
                new[] { new SQLiteParameter("@id", id) }
            ) > 0;
        }
    }
}