using HIT.BLL.Interfaces.Policy;
using HIT.DAL.Models.Policy;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.DAL.Interfaces.Policy;

namespace HIT.BLL.Services.Policy
{
    public class HolidayListService : IHolidayListService
    {
        private readonly IHolidayListRepository _holidayRepo;

        public HolidayListService(IHolidayListRepository holidayRepo)
        {
            _holidayRepo = holidayRepo;
        }



        public async Task<int> CreateOrUpdateHolidayAsync(HolidayListMaster holiday)
        {
            if (holiday.HolidayId > 0)
            {
                var updated = await _holidayRepo.UpdateHolidayAsync(holiday);
                return updated ? holiday.HolidayId : 0;
            }
            else
            {
                return await _holidayRepo.AddHolidayAsync(holiday);
            }
        }

        public async Task<List<HolidayListMaster>> GetAllHolidaysAsync()
        {
            return await _holidayRepo.GetAllHolidaysAsync();
        }

        public async Task<HolidayListMaster?> GetHolidayByIdAsync(int holidayId)
        {
            return await _holidayRepo.GetHolidayByIdAsync(holidayId);
        }

        public async Task<int> AddHolidayAsync(HolidayListMaster holiday)
        {
            return await _holidayRepo.AddHolidayAsync(holiday);
        }

        public async Task<bool> UpdateHolidayAsync(HolidayListMaster holiday)
        {
            return await _holidayRepo.UpdateHolidayAsync(holiday);
        }

        public async Task<bool> DeleteHolidayAsync(int holidayId)
        {
            return await _holidayRepo.DeleteHolidayAsync(holidayId);
        }
    }
}
