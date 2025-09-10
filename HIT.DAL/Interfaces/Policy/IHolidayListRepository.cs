using HIT.DAL.Models.Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.Policy
{
    public interface IHolidayListRepository
    {
        Task<List<HolidayListMaster>> GetAllHolidaysAsync();
        Task<HolidayListMaster?> GetHolidayByIdAsync(int holidayId);
        Task<int> AddHolidayAsync(HolidayListMaster holiday);
        Task<bool> UpdateHolidayAsync(HolidayListMaster holiday);
        Task<bool> DeleteHolidayAsync(int holidayId);
    }
}
