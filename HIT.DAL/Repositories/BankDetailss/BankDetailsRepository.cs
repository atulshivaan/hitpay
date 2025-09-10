using Dapper;
using HIT.DAL.Interfaces.BankDetailss;
using HIT.DAL.Models.Bank_Details;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.BankDetailss
{
    public class BankDetailsRepository: BaseRepository, IBankDetailsRepository
    {

        public async Task<int> CreateBankDetailsAsync(BankDetails bankDetails)
        {
            try
            {
                using var connection = CreateConnection();
                var parameters = new DynamicParameters();
                parameters.Add("@BankName", bankDetails.BankName);
                parameters.Add("@AccountNumber", bankDetails.AccountNumber);
                parameters.Add("@IFSCCode", bankDetails.IFSCCode);
                parameters.Add("@BranchName", bankDetails.BranchName);
                parameters.Add("@AccountType", bankDetails.AccountType);
                parameters.Add("@BranchAddress", bankDetails.BranchAddress);
                parameters.Add("@AccountHolderName", bankDetails.AccountHolderName);
                parameters.Add("@PaymentMode", bankDetails.PaymnetMode);
                parameters.Add("@EmployeeId", bankDetails.EmployeeId);
                parameters.Add("@CompanyId", bankDetails.CompanyId);

                string sql = @"
                INSERT INTO BankDetails 
                (BankName, AccountNumber, IFSCCode, BranchName,AccountType,BranchAddress,AccountHolderName, PaymentMode, CompanyId , EmployeeId )
                VALUES 
                (@BankName, @AccountNumber, @IFSCCode, @BranchName, @AccountType, @BranchAddress , @AccountHolderName , @PaymentMode ,@CompanyId ,@EmployeeId);
                SELECT CAST(SCOPE_IDENTITY() as int)";
                return await connection.ExecuteScalarAsync<int>(sql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }
       
        public async Task<IEnumerable<BankDetails>> GetAllBankDetailssAsync(int companyId)
        {
            try
            {
                using var connection = CreateConnection();
                string sql = "SELECT * FROM BankDetails WHERE CompanyId = @CompanyId";
                return await connection.QueryAsync<BankDetails>(sql, new { CompanyId = companyId });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"An error occurred: {ex.Message}");
                throw;
            }
        }

    }
}
