using System;

namespace LeaveManagementSystem.Models
{
    public class LeaveRequest
    {
        public int RequestID { get; set; }
        public int UserID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Type { get; set; } // Vacation, Sick, Study
        public string Status { get; set; } // Pending, Approved, Rejected
    }
}
