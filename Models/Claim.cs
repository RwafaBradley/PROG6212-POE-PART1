namespace ClaimSystem.Models
{
    public class Claim
    {
        public int Id { get; set; }
        public string Month { get; set; }
        public int Year { get; set; }
        public double HoursWorked { get; set; }
        public decimal HourlyRate { get; set; }
        public string LecturerName { get; set; }
        public string Status { get; set; }
        public bool CoordinatorValidated { get; set; }
        public string ManagerDecision { get; set; }
    }
}
