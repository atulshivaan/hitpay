
using HIT.Common.DTOs.PaySchedule;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface IPayScheduleService
    {
        Task<int> CreateAsync(PayScheduleRequest request);
        Task<PayScheduleResponse?> GetByIdAsync(int id);
        Task<List<int>> CreateBulkAsync(PayScheduleBulkRequest request);
        Task<List<PayScheduleResponse>> GetAllAsync();
        Task<bool> UpdateAsync(PayScheduleRequest request, int id);
        Task<bool> DeleteAsync(int id);
        Task<int> ImportFromExcelAsync(IFormFile file);
        Task<byte[]> ExportToExcelAsync();
    }
}
