namespace LeaveManagementSystem.Models
{
    public class LeaveBalance
    {
        public int BalanceID { get; set; }
        public int UserID { get; set; }
        public string LeaveType { get; set; }
        public int RemainingDays { get; set; }
    }
}
