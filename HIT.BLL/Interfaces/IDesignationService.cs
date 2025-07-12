using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.DTOs.Designation;
namespace HIT.BLL.Interfaces
{
    public interface IDesignationService
    {
        Task<int> CreateAsync(DesignationRequest request);
        Task<bool> UpdateAsync(int id, DesignationRequest request);
        Task<bool> DeleteAsync(int id);
        Task<DesignationResponse?> GetByIdAsync(int id);
        Task<List<DesignationResponse>> GetAllAsync();
        Task<int[]> BulkInsertAsync(List<DesignationRequest> requests);
        Task<DesignationImportResult> ImportWithSummaryAsync(List<DesignationRequest> requests);
    }
}
