using cDNPayroll.Domain;
namespace cDNPayroll.Application.Interfaces
{
    public interface ISalaryCalculationService
    {
        decimal CalculateSalary(Employee employee, DateTime from, DateTime to);
    }
}
