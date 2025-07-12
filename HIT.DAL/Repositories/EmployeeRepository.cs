using Dapper;
using HIT.DAL.Interfaces;
using HIT.DAL.Models.Employee;
using System.Data;

namespace HIT.DAL.Repositories
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly IDbConnection _conn;

        public EmployeeRepository(IDbConnection conn)
        {
            _conn = conn;
        }

        public async Task<int> CreateAsync(Employee employee)
        {
            string query = @"INSERT INTO Employees 
                            (EmployeeCode, FullName, DateOfJoining, WorkEmail, MobileNumber, IsDirector, Gender, DepartmentId, DesignationId, WorkLocationId, PayScheduleId, PortalAccessEnabled)
                             VALUES 
                            (@EmployeeCode, @FullName, @DateOfJoining, @WorkEmail, @MobileNumber, @IsDirector, @Gender, @DepartmentId, @DesignationId, @WorkLocationId, @PayScheduleId, @PortalAccessEnabled);
                            SELECT CAST(SCOPE_IDENTITY() as int)";
            return await _conn.ExecuteScalarAsync<int>(query, employee);
        }

        public async Task<Employee?> GetByIdAsync(int id)
        {
            string query = "SELECT * FROM Employees WHERE Id = @Id";
            return await _conn.QueryFirstOrDefaultAsync<Employee>(query, new { Id = id });
        }

        public async Task<List<Employee>> GetAllAsync()
        {
            string query = "SELECT * FROM Employees";
            var result = await _conn.QueryAsync<Employee>(query);
            return result.ToList();
        }

        public async Task<bool> UpdateAsync(Employee employee)
        {
            string query = @"UPDATE Employees SET 
                EmployeeCode = @EmployeeCode,
                FullName = @FullName,
                DateOfJoining = @DateOfJoining,
                WorkEmail = @WorkEmail,
                MobileNumber = @MobileNumber,
                IsDirector = @IsDirector,
                Gender = @Gender,
                DepartmentId = @DepartmentId,
                DesignationId = @DesignationId,
                WorkLocationId = @WorkLocationId,
                PayScheduleId = @PayScheduleId,
                PortalAccessEnabled = @PortalAccessEnabled
            WHERE Id = @Id";

            return await _conn.ExecuteAsync(query, employee) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string query = "DELETE FROM Employees WHERE Id = @Id";
            return await _conn.ExecuteAsync(query, new { Id = id }) > 0;
        }
    }
}
