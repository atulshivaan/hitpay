using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using HIT.DAL.Interfaces;
using HIT.DAL.Models;
using HIT.DAL.Models.ShiftModles;
using HIT.DAL.Models.ShiftRelations;

namespace HIT.DAL.Repositories
{
    public class ShiftRepository: IShiftRepository
    {
        private readonly IDbConnection _db;
        
        public ShiftRepository(IDbConnection db)
        {
            _db = db;
        }

        public async Task<int> CreateShiftAsync(Shift shift , List<int>departmentIds)
        {
            var sql = @"INSERT INTO Shifts (ShiftName, ShiftStart , ShiftEnd, IsShiftMarginEnabled , MarginBeforeShift , MarginAfterShift, IsCoreHoursEnabled , CoreStart, CoreEnd , IsWeekendBasedOnLocation , HasShiftAllowance , ShiftAllowanceAmount, CreatedAt , CreatedBy)
                      Values(@ShiftName , @ShiftStart , @ShiftEnd , @IsShiftMarginEnabled , @MarginBeforeShift , @MarginAfterShift , @IsCoreHoursEnabled , @CoreStart , @CoreEnd, @IsWeekendBasedOnLocation , @HasShiftAllowance , @ShiftAllowanceAmount , @CreatedAt , @CreatedBy)
                      SELECT CAST (SCOPE_IDENTITY() as int)";

            var shiftId = await _db.ExecuteScalarAsync<int>(sql, shift);
            if(departmentIds.Any())
            {
                foreach(var deptId in departmentIds)
                {
                    await _db.ExecuteAsync("INSERT INTO DepartmentShifts(DepartmentId , ShiftId) VALUES (@deptId,@shiftId)", new { deptId, shiftId });

                }
            }
            return shiftId;


        }
        public async Task<bool> UpdateShiftAsync(int id, Shift shift, List<int> departmentIds)
        {
            var sql = @"UPDATE Shifts SET
                            ShiftName = @ShiftName,
                            ColorHex = @ColorHex,
                            ShiftStart = @ShiftStart,
                            ShiftEnd = @ShiftEnd,
                            IsShiftMarginEnabled = @IsShiftMarginEnabled,
                            MarginBeforeShift = @MarginBeforeShift,
                            MarginAfterShift = @MarginAfterShift,
                            IsCoreHoursEnabled = @IsCoreHoursEnabled,
                            CoreStart = @CoreStart,
                            CoreEnd = @CoreEnd,
                            IsWeekendBasedOnLocation = @IsWeekendBasedOnLocation,
                            HasShiftAllowance = @HasShiftAllowance,
                            ShiftAllowanceAmount = @ShiftAllowanceAmount,
                            UpdatedAt = GETUTCDATE()
                        WHERE Id = @Id";

            var rows = await _db.ExecuteAsync(sql, new
            {
                shift.ShiftName,
                
                shift.ShiftStart,
                shift.ShiftEnd,
                shift.IsShiftMarginEnabled,
                shift.MarginBeforeShift,
                shift.MarginAfterShift,
                shift.IsCoreHoursEnabled,
                shift.CoreStart,
                shift.CoreEnd,
                shift.IsWeekendBasedOnLocation,
                shift.HasShiftAllowance,
                shift.ShiftAllowanceAmount,
                Id = id
            });

            await _db.ExecuteAsync("DELETE FROM DepartmentShifts WHERE ShiftId = @id", new { id });

            foreach (var deptId in departmentIds)
            {
                await _db.ExecuteAsync("INSERT INTO DepartmentShifts (DepartmentId, ShiftId) VALUES (@deptId, @id)", new { deptId, id });
            }

            return rows > 0;
        }

        public async Task<bool> DeleteShiftAsync(int id)
        {
            await _db.ExecuteAsync("DELETE FROM DepartmentShifts WHERE ShiftId = @id", new { id });
            return await _db.ExecuteAsync("DELETE FROM Shifts WHERE Id = @id", new { id }) > 0;
        }

        public async Task<Shift?> GetShiftByIdAsync(int id)
        {
            var shift = await _db.QueryFirstOrDefaultAsync<Shift>("SELECT * FROM Shifts WHERE Id = @id", new { id });

            if (shift != null)
            {
                var deptIds = await _db.QueryAsync<int>("SELECT DepartmentId FROM DepartmentShifts WHERE ShiftId = @id", new { id });
                shift.DepartmentShifts = deptIds.Select(did => new DepartmentShift { DepartmentId = did, ShiftId = id }).ToList();
            }

            return shift;
        }

        public async Task<List<Shift>> GetAllShiftAsync()
        {
            var shifts = (await _db.QueryAsync<Shift>("SELECT * FROM Shifts")).ToList();

            foreach (var shift in shifts)
            {
                var deptIds = await _db.QueryAsync<int>("SELECT DepartmentId FROM DepartmentShifts WHERE ShiftId = @id", new { id = shift.Id });
                shift.DepartmentShifts = deptIds.Select(did => new DepartmentShift { DepartmentId = did, ShiftId = shift.Id }).ToList();
            }

            return shifts;
        }

        public async Task<int[]> BulkInsertShiftAsync(List<Shift> shifts)
        {
            var ids = new List<int>();
            foreach (var shift in shifts)
            {
                var id = await CreateShiftAsync(shift, new List<int>()); // skip department on bulk import for now
                ids.Add(id);
            }

            return ids.ToArray();
        }



    }
}
