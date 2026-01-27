using System.Text.Json;
using System.Text.Json.Serialization;

namespace cDNPayroll.Domain
{
    public class Employee
    {
        // Primary key
        public int Id { get; set; }

        public string EmployeeNo { get; set; } = null!;

        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string NationalId { get; set; } = null!; // Unique

        public string? ContactNo { get; set; } // Optional
        public string? ResidenceAddress { get; set; } // Optional
        public DateTime Dob { get; set; }

        public int WorkingDays { get; set; }

        public string SkillSets { get; set; } = "[]"; // DB column (JSON)

        [JsonIgnore]
        public List<string> SkillList
        {
            set => SkillSets = JsonSerializer.Serialize(value);
        }
        public decimal DailyRate { get; set; } = 0.00m; // Default value

        public Employee() { }
    }
}