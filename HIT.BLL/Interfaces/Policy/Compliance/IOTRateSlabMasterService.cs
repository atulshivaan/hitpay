using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HIT.Common.DTOs.Policy.Compliance;
namespace HIT.BLL.Interfaces.Policy.Compliance
{
    public interface IOTRateSlabMasterService
    {
        Task<OTRateSlabMasterResponse> CreateOTRateSlabAsync(OTRateSlabMasterRequest dto);
        Task<OTRateSlabMasterResponse> UpdateOTRateSlabAsync(int id, OTRateSlabMasterRequest dto);
        Task<IEnumerable<OTRateSlabMasterResponse>> GetAllOTRateSlabsAsync();
        Task<OTRateSlabMasterResponse?> GetOTRateSlabByIdAsync(int id);

    }
}
