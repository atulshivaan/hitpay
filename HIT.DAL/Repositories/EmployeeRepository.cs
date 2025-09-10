using Dapper;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.EmployeeEntity;
using HIT.DAL.Models.RoleListMaster;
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
            string query = @"
                INSERT INTO Employees 
                (EmployeeCode, FullName, DateOfJoining, WorkEmail, MobileNumber, IsDirector, Gender, DepartmentId, DesignationId, WorkLocationId, PayScheduleId, PortalAccessEnabled, CompanyId)
                VALUES 
                (@EmployeeCode, @FullName, @DateOfJoining, @WorkEmail, @MobileNumber, @IsDirector, @Gender, @DepartmentId, @DesignationId, @WorkLocationId, @PayScheduleId, @PortalAccessEnabled, @CompanyId);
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
            string query = @"
                UPDATE Employees SET 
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
                    PortalAccessEnabled = @PortalAccessEnabled,
                    CompanyId = @CompanyId
                WHERE Id = @Id";

            return await _conn.ExecuteAsync(query, employee) > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            string query = "DELETE FROM Employees WHERE Id = @Id";
            return await _conn.ExecuteAsync(query, new { Id = id }) > 0;
        }
        public async Task<IEnumerable<Employee>> GetAllByCompanyIdAsync(int companyId)
        {
            const string query = "SELECT * FROM Employees WHERE CompanyId = @CompanyId";
           
            return await _conn.QueryAsync<Employee>(query, new { CompanyId = companyId });
        }

        // NEW: For login verification
        public async Task<EmployeeLogin?> GetByEmailAsync(string email)
        {
            const string query = @"
        SELECT el.Id, el.EmployeeId, el.FullName, el.Email, el.PasswordHash, 
               el.IsActive, e.CompanyId, el.CreatedAt
        FROM EmployeeLogin el
        INNER JOIN Employees e ON el.EmployeeId = e.Id
        WHERE el.Email = @Email AND el.IsActive = 1";

            return await _conn.QueryFirstOrDefaultAsync<EmployeeLogin>(query, new { Email = email });
        }


     
    }
}
