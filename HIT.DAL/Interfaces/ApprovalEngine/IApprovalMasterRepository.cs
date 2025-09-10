using HIT.DAL.Models.ApprovalEngine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Interfaces.ApprovalEngine
{
    public interface IApprovalMasterRepository
    {
        Task<int> CreateApprovalMasterAsync(ApprovalMasterModel approvalMaster);
        Task<IEnumerable<ApprovalMasterModel>> GetAllApprovalMastersAsync();
    }
}
