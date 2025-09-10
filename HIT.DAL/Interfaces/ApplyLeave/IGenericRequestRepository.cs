using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApplyLeave
{
    public interface IGenericRequestRepository
    {
        Task<int> CreateGeneraicMastersync(GenericRequestMaster model);
        Task<IEnumerable<GenericRequestMaster>> GetAllGenericRequestMastersAsync();
    }
}
