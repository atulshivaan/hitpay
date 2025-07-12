using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Data;
using Dapper;
using HIT.DAL.Interfaces;
using HIT.DAL.Models.Employee;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories
{
    public class EmployeeLoginRepository : IEmployeeLoginRepository
    {
        private readonly IDbConnection _conn;

        public EmployeeLoginRepository(IDbConnection conn)
        {
            _conn = conn;
        }

        public async Task<EmployeeLogin?> GetByEmployeeIdAsync(int employeeId)
        {
            var sql = "SELECT * FROM EmployeeLogins WHERE EmployeeId = @EmployeeId";
            return await _conn.QueryFirstOrDefaultAsync<EmployeeLogin>(sql, new { employeeId });
        }

        public async Task<EmployeeLogin?> GetByEmailAsync(string email)
        {
            var sql = "SELECT * FROM EmployeeLogins WHERE Email = @Email";
            return await _conn.QueryFirstOrDefaultAsync<EmployeeLogin>(sql, new { email });
        }

        public async Task<bool> SavePasswordAsync(int employeeId, string hashedPassword)
        {
            var email = await GetEmailByEmployeeIdAsync(employeeId)
                ?? throw new Exception("Employee email not found.");

            var insertSql = @"INSERT INTO EmployeeLogins (EmployeeId, Email, PasswordHash, IsActive, CreatedAt)
                              VALUES (@EmployeeId, @Email, @PasswordHash, @IsActive, @CreatedAt)";

            var login = new EmployeeLogin
            {
                EmployeeId = employeeId,
                Email = email,
                PasswordHash = hashedPassword,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            return await _conn.ExecuteAsync(insertSql, login) > 0;
        }

        public async Task<string> GetEmployeeNameByIdAsync(int employeeId)
        {
            string sql = "SELECT FullName FROM Employees WHERE Id = @Id";
            return await _conn.QueryFirstOrDefaultAsync<string>(sql, new { Id = employeeId }) ?? "Unknown";
        }

        private async Task<string?> GetEmailByEmployeeIdAsync(int employeeId)
        {
            string query = "SELECT WorkEmail FROM Employees WHERE Id = @Id";
            return await _conn.QueryFirstOrDefaultAsync<string>(query, new { Id = employeeId });
        }

        public async Task<Employee> GetEmployeeByWorkEmailAsync(string workEmail)
        {
            var query = "SELECT * FROM Employees WHERE WorkEmail = @WorkEmail";
            return await _conn.QueryFirstOrDefaultAsync<Employee>(query, new { WorkEmail = workEmail });
        }
        public async Task<EmployeeLogin?> GetLoginWithEmployeeInfoAsync(string workEmail)
        {
            var sql = @"
        SELECT 
            el.*, e.FullName 
        FROM 
            EmployeeLogins el
        INNER JOIN 
            Employees e ON el.EmployeeId = e.Id
        WHERE 
            el.Email = @WorkEmail";

            return await _conn.QueryFirstOrDefaultAsync<EmployeeLogin>(sql, new { WorkEmail = workEmail });
        }
    }
}
