using cDNPayroll.Application.Interfaces;
using cDNPayroll.Infrastructure.EmployeeNoGenerator;


namespace cDNPayroll.Domain.Employee
{
    public class Employee
    {
        private readonly IEmployeeNoGenerator _employeeNoGenerator;

        public Employee(IEmployeeNoGenerator employeeNoGenerator)
        {
            _employeeNoGenerator = employeeNoGenerator;
        }

        public int Id { get; set; } // Primary key

        private string __employeeNo{ get; set; } = null!; // Generated, unique'
        private string _firstName = null!;
        public string FirstName
        {
            get => _firstName;
            set
            {
                _firstName = value;
                // Run generator only if EmployeeNo is not already set
                if (string.IsNullOrEmpty(__employeeNo))
                {
                    __employeeNo = _employeeNoGenerator.Generate(_firstName);
                }
            }
        }
        public string EmployeeNo => __employeeNo;

        public string LastName { get; set; } = null!;
        public string NationalId { get; set; } = null!; // Unique

        public string? ContactNo { get; set; } // Optional
        public string? ResidenceAddress { get; set; } // Optional
        public DateTime Dob { get; set; }

        public decimal DailyRate { get; set; } = 0.00m; // Default value
        public List<DayOfWeek> WorkingDays { get; set; } = new List<DayOfWeek>
        {
            DayOfWeek.Monday,
            DayOfWeek.Tuesday,
            DayOfWeek.Wednesday,
            DayOfWeek.Thursday,
            DayOfWeek.Friday
        }; // Default working days
    }
}
