using HIT.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces
{
    public interface IPayScheduleRepository
    {
        Task<int> CreateAsync(PaySchedule paySchedule);
        Task<PaySchedule?> GetByIdAsync(int id);
        Task<List<PaySchedule>> GetAllAsync();
        Task<bool> UpdateAsync(PaySchedule ps);
        Task<bool> DeleteAsync(int id);
    }
}
