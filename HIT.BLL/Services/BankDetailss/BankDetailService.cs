using HIT.BLL.Interfaces.BankDetailss;
using HIT.Common.DTOs.BankDetailss;
using HIT.Common.Interfaces;
using HIT.DAL.Interfaces.BankDetailss;
using HIT.DAL.Models.Bank_Details;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.BLL.Services.BankDetailss
{
    public class BankDetailService :IBankDetailService
    {

        private readonly IBankDetailsRepository _bankDetailsRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly ITokenHelper _tokenHelper;

        public  BankDetailService(IBankDetailsRepository bankDetailsRepository, IHttpContextAccessor httpContextAccessor, ITokenHelper tokenHelper)
        {
            _bankDetailsRepository = bankDetailsRepository;
            _httpContextAccessor = httpContextAccessor;
            _tokenHelper = tokenHelper;
        }


        public async Task<BankDetailsResponse> CreateBankDetails(BankDetailsRequest request)
        {
            try
            {
                int companyId = GetCurrentCompanyId();
                if (string.IsNullOrEmpty(request.BankName) || string.IsNullOrEmpty(request.AccountNumber) || string.IsNullOrEmpty(request.IFSCCode) || string.IsNullOrEmpty(request.BranchName))
                {
                    throw new ArgumentException("Bank details fields cannot be empty");
                }
                var model = new BankDetails
                {
                    BankName = request.BankName,
                    AccountNumber = request.AccountNumber,
                    IFSCCode = request.IFSCCode,
                    AccountType = request.AccountType,
                    BranchName = request.BranchName,
                    BranchAddress = request.BranchAddress,
                    AccountHolderName = request.AccountHolderName,
                    PaymnetMode = request.PaymnetMode,
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId

                };
                int BankDetailsId = await _bankDetailsRepository.CreateBankDetailsAsync(model);
                return new BankDetailsResponse
                {
                    BankDetailId = BankDetailsId,
                    BankName = request.BankName,
                    AccountNumber = request.AccountNumber,
                    IFSCCode = request.IFSCCode,
                    BranchName = request.BranchName,
                    BranchAddress = request.BranchAddress,
                    AccountHolderName = request.AccountHolderName,
                    PaymnetMode = request.PaymnetMode,
                    EmployeeId = request.EmployeeId,
                    CompanyId = companyId


                };
            }
            catch (Exception ex)
            {

                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }

                throw;
            }
        }


        public async Task<IEnumerable<BankDetailsResponse>> GetAllBankDetailsAsync()
        {
            try
            {
                int companyId = GetCurrentCompanyId(); // Fetch companyId from token
                var BankDetails = await _bankDetailsRepository.GetAllBankDetailssAsync(companyId);

                return BankDetails.Select(x => new BankDetailsResponse
                {
                    BankDetailId = x.BankDetailId,
                    BankName = x.BankName,
                    AccountNumber = x.AccountNumber,
                    IFSCCode = x.IFSCCode,
                    BranchName = x.BranchName,
                    BranchAddress = x.BranchAddress,
                    AccountHolderName = x.AccountHolderName,
                    PaymnetMode = x.PaymnetMode,
                    EmployeeId = x.EmployeeId,
                    CompanyId = x.CompanyId
                }).ToList();
            }
            catch (Exception ex)
            {
                if (ex.InnerException != null)
                {
                    Console.WriteLine("[INNER EXCEPTION]");
                    Console.WriteLine(ex.InnerException.Message);
                    Console.WriteLine(ex.InnerException.StackTrace);
                }
                throw;
            }
        }




        private int GetCurrentCompanyId()
        {
            var companyId = _tokenHelper.GetCompanyIdFromHttpContext(_httpContextAccessor.HttpContext);

            // Debug logging for claims
            var claims = _httpContextAccessor.HttpContext?.User?.Claims;
            if (claims != null)
            {
                Console.WriteLine("[DEBUG] Claims in HttpContext:");
                foreach (var c in claims)
                    Console.WriteLine($"{c.Type} = {c.Value}");
            }

            if (!companyId.HasValue)
                throw new UnauthorizedAccessException("Company context missing");

            return companyId.Value;
        }
    }
}
