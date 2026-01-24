using cDNPayroll.Domain.Employee;
using Dapper;
using System.Collections.Generic;
namespace cDNPayroll.Infrastructure.Persistence.Repositories
{
    public class EmployeeRepository
    {
        private readonly DapperContext _dapper;
        public EmployeeRepository(DapperContext dapper)
        {
            _dapper = dapper;
        }

        // Repository methods to interact with the database would go here

        private async Task<IEnumerable<Employee>> GetAllEmployees()
        {
            using var connection = _dapper.CreateConnection();

            var sql = "SELECT * FROM Employees";

            return await connection.QueryAsync<Employee>(sql);
        }

        private async Task<Employee?> GetEmployeeById(int id)
        {
            using var connection = _dapper.CreateConnection();
            var sql = "SELECT * FROM Employees WHERE Id = @Id";
            return await connection.QuerySingleOrDefaultAsync<Employee>(sql, new { Id = id });
        }

        private async Task<int> CreateEmployee(Employee employee)
        {
            using var connection = _dapper.CreateConnection();
            var sql = @"
                INSERT INTO Employees (employee_no, firstname, lastname, national_id, contact_no, ResidenceAddress, dob, daily_rate)
                VALUES (@EmployeeNo, @FirstName, @LastName, @NationalId, @ContactNo, @ResidenceAddress, @Dob, @DailyRate);
                SELECT LAST_INSERT_ID();";
            var id = await connection.ExecuteScalarAsync<int>(sql, employee);
            return id;
        }
        private async Task<int> UpdateEmployee(Employee employee)
        {
            using var connection = _dapper.CreateConnection();
            var sql = @"
                UPDATE Employees
                SET employee_no = @EmployeeNo,
                    firstname = @FirstName,
                    lastname = @LastName,
                    national_id = @NationalId,
                    contact_no = @ContactNo,
                    ResidenceAddress = @ResidenceAddress,
                    dob = @Dob,
                    daily_rate = @DailyRate
                WHERE Id = @Id";
            return await connection.ExecuteAsync(sql, employee);
        }
        private async Task<int> DeleteEmployee(int id)
        {
            using var connection = _dapper.CreateConnection();
            var sql = "DELETE FROM Employees WHERE Id = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id });
        }
    }
}
