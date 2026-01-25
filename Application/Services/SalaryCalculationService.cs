using cDNPayroll.Application.Interfaces;
using cDNPayroll.Domain.Employee;
using static cDNPayroll.Domain.Employee.Employee;
namespace cDNPayroll.Application.Services
{
    public class SalaryCalculationService : ISalaryCalculationService
    {
        public decimal CalculateSalary(Employee employee, DateTime from, DateTime to)
        {
            decimal total = 0;

            for (var date = from.Date; date <= to.Date; date = date.AddDays(1))
            {
                // working day → double pay
                if (employee.WorkingDays.Contains((DaysOfWeek)date.DayOfWeek))
                {
                    total += employee.DailyRate * 2;
                }

                // birthday bonus
                if (date.Month == employee.Dob.Month &&
                    date.Day == employee.Dob.Day)
                {
                    total += employee.DailyRate;
                }
            }

            return total;
        }
    }

}
