using HIT.Common.DTOs.BankDetailss;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Interfaces.BankDetailss
{
    public interface IBankDetailService
    {
        Task<BankDetailsResponse>CreateBankDetails(BankDetailsRequest request);
        Task<IEnumerable<BankDetailsResponse>> GetAllBankDetailsAsync();
    }
}
