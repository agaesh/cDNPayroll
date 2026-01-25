using cDNPayroll.Application.Interfaces;
using cDNPayroll.Infrastructure.EmployeeNoGenerator;
using System.Text.Json.Serialization;


namespace cDNPayroll.Domain.Employee
{
    public class Employee
    {
        private readonly IEmployeeNoGenerator _employeeNoGenerator;

        public Employee(IEmployeeNoGenerator employeeNoGenerator)
        {
            _employeeNoGenerator = employeeNoGenerator;
        }
        // Enum for days of the week
        public enum DaysOfWeek
        {
            Sunday = 0,
            Monday = 1,
            Tuesday = 2,
            Wednesday = 3,
            Thursday = 4,
            Friday = 5,
            Saturday = 6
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

        [JsonConverter(typeof(JsonStringEnumConverter))]
        public List<DaysOfWeek> WorkingDays { get; set; } = new List<DaysOfWeek>();

        public List<String> SkillSets { get; set; } = new List<String>();
        public decimal DailyRate { get; set; } = 0.00m; // Default value

    }
}
