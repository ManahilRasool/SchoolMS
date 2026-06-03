using System;

namespace SchoolManagementSystem.Models
{
    public class Fee
    {
        public int FeeId { get; set; }
        public string StudentName { get; set; } = string.Empty;
        public string MonthlyFee { get; set; } = string.Empty;
        public string PaidStatus { get; set; } = string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }
}