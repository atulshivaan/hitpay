using HIT.Common.DTOs.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.Company
{
    public interface ICompanyService
    {
        Task<CompanyMasterResponse> CreateCompanyAsync(CompanyMasterRequest model, string CreatedBy);
        Task<IEnumerable<CompanyMasterResponse>> GetAllCompaniesAsync();
        Task<CompanyMasterResponse?> GetCompanyByIdAsync(int id);

    }
}
