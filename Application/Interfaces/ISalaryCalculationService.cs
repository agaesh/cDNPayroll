namespace cDNPayroll.Application.Interfaces
{
    public interface ISalaryCalculationService
    {
        decimal CalculateSalary(Domain.Employee.Employee employee, DateTime from, DateTime to);
    }
}
