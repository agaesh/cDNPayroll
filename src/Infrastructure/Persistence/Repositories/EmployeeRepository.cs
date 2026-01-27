using cDNPayroll.Application.Interfaces;
using cDNPayroll.Domain;
using Dapper;

namespace cDNPayroll.Infrastructure.Persistence.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DapperContext _dapper;
        public EmployeeRepository(DapperContext dapper)
        {
            _dapper = dapper;
        }

        // Repository methods to interact with the database would go here

        public async Task<IEnumerable<Employee>> GetAllEmployees()
        {
            using var connection = _dapper.CreateConnection();

            var sql = "SELECT * FROM Employees";

            return await connection.QueryAsync<Employee>(sql);
        }

        public async Task<Employee?> GetEmployeeById(int id)
        {
            using var connection = _dapper.CreateConnection();
            var sql = "SELECT * FROM Employees WHERE Id = @Id";
            return await connection.QuerySingleOrDefaultAsync<Employee>(sql, new { Id = id });
        }

        public async Task<int> CreateEmployee(Employee employee)
        {
            using var connection = _dapper.CreateConnection();

            EmployeeNoGenerator generator = new EmployeeNoGenerator();
            employee.EmployeeNo = generator.Generate(employee.FirstName);

            var sql = @"
                INSERT INTO Employees (employee_no, firstname, lastname, national_id, contact_no, ResidenceAddress, dob, WorkingDays, SkillSets, daily_rate)
                VALUES (@EmployeeNo, @FirstName, @LastName, @NationalId, @ContactNo, @ResidenceAddress, @Dob, @WorkingDays, @SkillSets, @DailyRate);
                SELECT LAST_INSERT_ID();";
            var id = await connection.ExecuteScalarAsync<int>(sql, employee);
            return id;
        }
        public async Task<int> UpdateEmployee(Employee employee)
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
                    WorkingDays = @WorkingDays,
                    SkillSets = @SkillSetsJson,
                    daily_rate = @DailyRate
                WHERE Id = @Id";
            return await connection.ExecuteAsync(sql, employee);
        }
        public async Task<int> DeleteEmployee(int id)
        {
            using var connection = _dapper.CreateConnection();
            var sql = "DELETE FROM Employees WHERE Id = @Id";
            return await connection.ExecuteAsync(sql, new { Id = id });
        }
        public async Task<IEnumerable<Employee>> GetEmployeesBySearchAsync(string? search, int page, int pageSize)
        {
            using var connection = _dapper.CreateConnection();

            // Base SQL
            string sql = "SELECT id, FirstName, LastName, employee_no EmployeeNo,national_id NationalId, contact_no ContactNo, ResidenceAddress,dob, WorkingDays, SkillSets, daily_rate DailyRate" +
                " FROM Employees";

            // Dapper parameters
            var parameters = new DynamicParameters();

            if (!string.IsNullOrWhiteSpace(search))
            {
                sql += @"
                WHERE firstname LIKE @Query
                   OR lastname LIKE @Query
                   OR national_id LIKE @Query
                   OR contact_no LIKE @Query
                   OR ResidenceAddress LIKE @Query
                   OR SkillSets LIKE @Query
            ";
                parameters.Add("Query", $"%{search}%");
            }

            // Add ORDER BY + pagination (LIMIT for MySQL)
            sql += " ORDER BY id LIMIT @Offset, @PageSize";
            parameters.Add("Offset", (page - 1) * pageSize);
            parameters.Add("PageSize", pageSize);

            // Execute query using Dapper
            var employees = await connection.QueryAsync<Employee>(sql, parameters);

            return employees;
        }
    }
}
