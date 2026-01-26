using cDNPayroll.Domain;

namespace cDNPayroll.Application.Interfaces
{
    public interface IEmployeeService
    {
        public Task<IEnumerable<Employee>> GetAllEmployeesAsync();
        public Task<Employee?> GetEmployeeByIdAsync(int id);
        public Task<int> CreateEmployeeAsync(Employee employee);
        public Task<int> UpdateEmployeeAsync(Employee employee);
        public Task<int> DeleteEmployeeAsync(int id);

        public Task<IEnumerable<Employee?>> GetEmployeeBySearchAsync(string? search, int page, int pageSize);

    }
}
