using HIT.Common.DTOs.WorkLocation;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces
{
    public interface IWorkLocationService
    {
        Task<WorkLocationResponse?> CreateAsync(WorkLocationRequest request, int userId);
        Task<bool> UpdateAsync(int id, WorkLocationRequest request, int userId);
        Task<bool> DeleteAsync(int id);
        Task<WorkLocationResponse?> GetByIdAsync(int id);
        Task<List<WorkLocationResponse>> GetAllAsync();
    }
}
