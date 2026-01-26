using cDNPayroll.Application.Interfaces;
using cDNPayroll.Domain;
namespace cDNPayroll.Application.Services
{
    public class EmployeeService : IEmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository;
        }

        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _employeeRepository.GetAllEmployees();
        }
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _employeeRepository.GetEmployeeById(id);
        }
        public async Task<int> CreateEmployeeAsync(Employee employee)
        {
            return await _employeeRepository.CreateEmployee(employee);
        }
        public async Task<int> UpdateEmployeeAsync(Employee employee)
        {
            return await _employeeRepository.UpdateEmployee(employee);
        }
        public async Task<int> DeleteEmployeeAsync(int id)
        {
            return await _employeeRepository.DeleteEmployee(id);
        }

        public async Task <IEnumerable<Employee?>> GetEmployeeBySearchAsync(string? search, int page, int pageSize)
        {
            return await _employeeRepository.GetEmployeesBySearchAsync(search, page, pageSize);
        }
    }
}