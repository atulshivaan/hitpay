using Dapper;
using HIT.DAL.Interfaces.EmployeeAdditional;
using HIT.DAL.Models.EmployeeEntity;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace HIT.DAL.Repositories.EmployeeAdditional
{
    public class PersonalDetailsRepository : IPersonalDetailsRepository
    {
        private readonly string _connectionString;

        public PersonalDetailsRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<bool> AddAsync(EmployeePersonalDetails model)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();
            parameters.Add("@EmployeeId", model.EmployeeId);
            parameters.Add("@DateOfBirth", model.DateOfBirth);
            
            parameters.Add("@FatherName", model.FatherName);
            parameters.Add("@PAN", model.PAN);
            parameters.Add("@DifferentlyAbledType", model.DifferentlyAbledType);
            parameters.Add("@PersonalEmailAddress", model.PersonalEmailAddress);
            parameters.Add("@AddressLine1", model.AddressLine1);
            parameters.Add("@AddressLine2", model.AddressLine2);
            parameters.Add("@City", model.City);
            parameters.Add("@State", model.State);
            parameters.Add("@PINCode", model.PINCode);
            var rows = await conn.ExecuteAsync("usp_AddPersonalDetails", parameters, commandType: CommandType.StoredProcedure);
            return rows > 0;
        }

        public async Task<bool> UpdateAsync(EmployeePersonalDetails model)
        {
            using var conn = new SqlConnection(_connectionString);
            var parameters = new DynamicParameters();

            parameters.Add("@EmployeeId", model.EmployeeId);
            parameters.Add("@DateOfBirth", model.DateOfBirth);
           
            parameters.Add("@FatherName", model.FatherName);
            parameters.Add("@PAN", model.PAN);
            parameters.Add("@DifferentlyAbledType", model.DifferentlyAbledType);
            parameters.Add("@PersonalEmailAddress", model.PersonalEmailAddress);
            parameters.Add("@AddressLine1", model.AddressLine1);
            parameters.Add("@AddressLine2", model.AddressLine2);
            parameters.Add("@City", model.City);
            parameters.Add("@State", model.State);
            parameters.Add("@PINCode", model.PINCode);

            var rows = await conn.ExecuteAsync("usp_UpdatePersonalDetails", parameters, commandType: CommandType.StoredProcedure);
            return rows > 0;
        }

        public async Task<EmployeePersonalDetails?> GetByEmployeeIdAsync(int employeeId)
        {
            using var conn = new SqlConnection(_connectionString);
            return await conn.QueryFirstOrDefaultAsync<EmployeePersonalDetails>(
                "usp_GetPersonalDetailsByEmployeeId",
                new { EmployeeId = employeeId },
                commandType: CommandType.StoredProcedure
            );
        }
    }
}
