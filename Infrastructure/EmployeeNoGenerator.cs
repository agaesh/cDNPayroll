using cDNPayroll.Application.Interfaces;
namespace cDNPayroll.Infrastructure.EmployeeNoGenerator
{
    public class EmployeeNoGenerator : IEmployeeNoGenerator
    {
        public string Generate(string firstName)
        {
            // Take first 3 letters
            var prefix = firstName.Substring(0, Math.Min(3, firstName.Length)).ToUpper();

            // Generate a 5-digit random number
            var random = new Random();
            var randomNumber = random.Next(10000, 100000); // 10000 to 99999

            // Combine with timestamp
            return $"{prefix}{randomNumber}{DateTime.UtcNow.Ticks}";
        }
    }
}
