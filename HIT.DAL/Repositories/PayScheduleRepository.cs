using Dapper;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.DbRaw;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories
{
    public class PayScheduleRepository : IPayScheduleRepository, IRepository<PaySchedule>
    {
        private readonly IDbConnection _db;

        public PayScheduleRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<int> CreateAsync(PaySchedule ps)
        {
            var sql = @"INSERT INTO PaySchedules 
                        (Name, WorkWeekDays, SalaryBasedOn, OrganizationWorkingDays, PayOnType, SpecificPayDay, FirstPayrollStartFrom, PayFrequency) 
                        VALUES (@Name, @WorkWeekDays, @SalaryBasedOn, @OrganizationWorkingDays, @PayOnType, @SpecificPayDay, @FirstPayrollStartFrom, @PayFrequency);
                        SELECT CAST(SCOPE_IDENTITY() as int)";

            var param = new
            {
                ps.Name,
                WorkWeekDays = string.Join(",", ps.WorkWeekDays ?? new List<string>()),
                ps.SalaryBasedOn,
                ps.OrganizationWorkingDays,
                ps.PayOnType,
                ps.SpecificPayDay,
                ps.FirstPayrollStartFrom,
                ps.PayFrequency
            };

            return await _db.ExecuteScalarAsync<int>(sql, param);
        }

        // IRepository<T> implementation
        Task<int> IRepository<PaySchedule>.CreateAsync(PaySchedule entity) => CreateAsync(entity);

        public async Task<PaySchedule?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM PaySchedules WHERE Id = @Id";
            var result = await _db.QueryFirstOrDefaultAsync<PayScheduleDbRaw>(sql, new { Id = id });

            if (result == null) return null;

            return new PaySchedule
            {
                Id = result.Id,
                Name = result.Name,
                WorkWeekDays = result.WorkWeekDays?.Split(',').ToList() ?? new List<string>(),
                SalaryBasedOn = result.SalaryBasedOn,
                OrganizationWorkingDays = result.OrganizationWorkingDays,
                PayOnType = result.PayOnType,
                SpecificPayDay = result.SpecificPayDay,
                FirstPayrollStartFrom = result.FirstPayrollStartFrom,
                PayFrequency = result.PayFrequency
            };
        }

        public async Task<List<PaySchedule>> GetAllAsync()
        {
            var sql = "SELECT * FROM PaySchedules";
            var rawList = await _db.QueryAsync<PayScheduleDbRaw>(sql);

            return rawList.Select(result => new PaySchedule
            {
                Id = result.Id,
                Name = result.Name,
                WorkWeekDays = result.WorkWeekDays?.Split(',').ToList() ?? new List<string>(),
                SalaryBasedOn = result.SalaryBasedOn,
                OrganizationWorkingDays = result.OrganizationWorkingDays,
                PayOnType = result.PayOnType,
                SpecificPayDay = result.SpecificPayDay,
                FirstPayrollStartFrom = result.FirstPayrollStartFrom,
                PayFrequency = result.PayFrequency
            }).ToList();
        }

        // IRepository<T> implementation
        Task<List<PaySchedule>> IRepository<PaySchedule>.GetAllAsync() => GetAllAsync();

        public async Task<bool> UpdateAsync(PaySchedule ps)
        {
            var sql = @"UPDATE PaySchedules SET 
                        Name = @Name,
                        WorkWeekDays = @WorkWeekDays,
                        SalaryBasedOn = @SalaryBasedOn,
                        OrganizationWorkingDays = @OrganizationWorkingDays,
                        PayOnType = @PayOnType,
                        SpecificPayDay = @SpecificPayDay,
                        FirstPayrollStartFrom = @FirstPayrollStartFrom,
                        PayFrequency = @PayFrequency
                        WHERE Id = @Id";

            var param = new
            {
                ps.Id,
                ps.Name,
                WorkWeekDays = string.Join(",", ps.WorkWeekDays ?? new List<string>()),
                ps.SalaryBasedOn,
                ps.OrganizationWorkingDays,
                ps.PayOnType,
                ps.SpecificPayDay,
                ps.FirstPayrollStartFrom,
                ps.PayFrequency
            };

            var rows = await _db.ExecuteAsync(sql, param);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var sql = "DELETE FROM PaySchedules WHERE Id = @Id";
            var rows = await _db.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }
    }
}
