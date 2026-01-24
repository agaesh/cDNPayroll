namespace cDNPayroll.Domain.Employee
{
      public class Employee
    {
        public int Id { get; set; } // Primary key

        public string EmployeeNo { get; set; } = null!; // Generated, unique
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string NationalId { get; set; } = null!; // Unique

        public string? ContactNo { get; set; } // Optional
        public string? ResidenceAddress { get; set; } // Optional
        public DateTime Dob { get; set; }

        public decimal DailyRate { get; set; } = 0.00m; // Default value
    }
}
