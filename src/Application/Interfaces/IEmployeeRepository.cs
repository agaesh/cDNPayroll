using cDNPayroll.Domain;
namespace cDNPayroll.Application.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<IEnumerable<Employee>> GetAllEmployees();
        Task<Employee?> GetEmployeeById(int id);
        Task<int> CreateEmployee(Employee employee);
        Task<int> UpdateEmployee(Employee employee);
        Task<int> DeleteEmployee(int id);
        Task<IEnumerable<Employee>> GetEmployeesBySearchAsync(String? search, int page, int pageSize);
    }
}
