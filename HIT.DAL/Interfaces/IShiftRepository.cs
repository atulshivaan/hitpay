using HIT.DAL.Models.ShiftModles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces
{
    public interface IShiftRepository
    {
        Task<int> CreateShiftAsync(Shift shift, List<int> departmentIds);
        Task<bool> UpdateShiftAsync(int id, Shift shift, List<int> departmentIds);
        Task<bool> DeleteShiftAsync(int id);
        Task<Shift?> GetShiftByIdAsync(int id);
        Task<List<Shift>> GetAllShiftAsync();
        Task<int[]> BulkInsertShiftAsync(List<Shift> shifts);



    }
}
