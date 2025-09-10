using HIT.DAL.Interfaces.Salary;
using HIT.DAL.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace HIT.DAL.Repositories.Salary
{
    public class SalaryRepository : ISalaryRepository
    {
        private readonly string _connectionString;

        public SalaryRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public async Task<SalaryEntity> InsertOrUpdateSalaryAsync(SalaryEntity request)
        {
            var result = new SalaryEntity();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_InsertOrUpdateSalaryDetails", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                // 🔗 Input Parameters
                cmd.Parameters.AddWithValue("@EmployeeId", request.EmployeeId);
                cmd.Parameters.AddWithValue("@Month", request.Month);
                cmd.Parameters.AddWithValue("@Year", request.Year);
                cmd.Parameters.AddWithValue("@BasicSalary", request.BasicSalary);
                cmd.Parameters.AddWithValue("@EmployeeCategory", request.EmployeeCategory);
                cmd.Parameters.AddWithValue("@HRA", request.HRA);
                cmd.Parameters.AddWithValue("@ConveyanceAllowance", request.ConveyanceAllowance);
                cmd.Parameters.AddWithValue("@FixedAllowance", request.FixedAllowance);
                cmd.Parameters.AddWithValue("@Bonus", request.Bonus);
                cmd.Parameters.AddWithValue("@Arrears", request.Arrears);
                cmd.Parameters.AddWithValue("@OvertimeHours", request.OvertimeHours);
                cmd.Parameters.AddWithValue("@OvertimeRate", request.OvertimeRate);
                cmd.Parameters.AddWithValue("@LeaveEncashment", request.LeaveEncashment);
                cmd.Parameters.AddWithValue("@SpecialAllowance", request.SpecialAllowance);
                cmd.Parameters.AddWithValue("@PFEmployee", request.PFEmployee);
                cmd.Parameters.AddWithValue("@ESICEmployee", request.ESICEmployee);
                cmd.Parameters.AddWithValue("@ProfessionalTax", request.ProfessionalTax);
                cmd.Parameters.AddWithValue("@TDS", request.TDS);
                cmd.Parameters.AddWithValue("@LoanRepayment", request.LoanRepayment);
                cmd.Parameters.AddWithValue("@OtherDeductions", request.OtherDeductions);
                cmd.Parameters.AddWithValue("@AbsentDays", request.AbsentDays);
                cmd.Parameters.AddWithValue("@TotalWorkingDays", request.TotalWorkingDays);
                cmd.Parameters.AddWithValue("@Status", request.Status);
                cmd.Parameters.AddWithValue("@PaymentDate", request.PaymentDate ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@CompanyId", request.CompanyId);   

                await conn.OpenAsync();

                using var reader = await cmd.ExecuteReaderAsync();
                if (reader.Read())
                {
                    result.SalaryId = Convert.ToInt32(reader["SalaryId"]);
                    result.EmployeeId = Convert.ToInt32(reader["EmployeeId"]);
                    result.Month = Convert.ToInt32(reader["Month"]);
                    result.Year = Convert.ToInt32(reader["Year"]);
                    result.EmployeeCategory = Convert.ToInt32(reader["EmployeeCategory"]);

                    // Earnings
                    result.BasicSalary = Convert.ToDecimal(reader["BasicSalary"]);
                    result.HRA = Convert.ToDecimal(reader["HRA"]);
                    result.ConveyanceAllowance = Convert.ToDecimal(reader["ConveyanceAllowance"]);
                    result.FixedAllowance = Convert.ToDecimal(reader["FixedAllowance"]);
                    result.Bonus = Convert.ToDecimal(reader["Bonus"]);
                    result.Arrears = Convert.ToDecimal(reader["Arrears"]);
                    result.OvertimeHours = Convert.ToDecimal(reader["OvertimeHours"]);
                    result.OvertimeRate = Convert.ToDecimal(reader["OvertimeRate"]);
                    result.OvertimeAmount = Convert.ToDecimal(reader["OvertimeAmount"]);
                    result.LeaveEncashment = Convert.ToDecimal(reader["LeaveEncashment"]);
                    result.SpecialAllowance = Convert.ToDecimal(reader["SpecialAllowance"]);

                    // Deductions
                    result.PFEmployee = Convert.ToDecimal(reader["PFEmployee"]);
                    result.ESICEmployee = Convert.ToDecimal(reader["ESICEmployee"]);
                    result.ProfessionalTax = Convert.ToDecimal(reader["ProfessionalTax"]);
                    result.TDS = Convert.ToDecimal(reader["TDS"]);
                    result.LoanRepayment = Convert.ToDecimal(reader["LoanRepayment"]);
                    result.OtherDeductions = Convert.ToDecimal(reader["OtherDeductions"]);

                    // Meta
                    result.AbsentDays = Convert.ToInt32(reader["AbsentDays"]);
                    result.TotalWorkingDays = Convert.ToInt32(reader["TotalWorkingDays"]);
                    result.Status = Convert.ToInt32(reader["Status"]);
                    result.PaymentDate = reader["PaymentDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["PaymentDate"]);

                    // Calculated
                    result.GrossEarnings = Convert.ToDecimal(reader["GrossEarnings"]);
                    result.TotalDeductions = Convert.ToDecimal(reader["TotalDeductions"]);
                    result.NetSalary = Convert.ToDecimal(reader["NetSalary"]);
                    result.CTC = Convert.ToDecimal(reader["CTC"]);

                    // Audit
                    result.CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
                    result.UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedAt"]);

                    //company id
                    result.CompanyId = Convert.ToInt32(reader["CompanyId"]);

                }
            }
            catch (Exception ex)
            {
                throw new Exception("DAL Error: Failed to insert/update salary", ex);
            }

            return result;
        }
        public async Task<IEnumerable<SalaryEntity>> GetAllSalariesByCompanyAsync(int companyId)
        {
            var result = new List<SalaryEntity>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetAllSalariesByCompany", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@CompanyId", companyId);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    result.Add(MapToSalaryEntity(reader)); // Reuse existing mapper
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DAL Error: Failed to fetch all salary records", ex);
            }

            return result;
        }



        public async Task<SalaryEntity> GetSalaryByIdAsync(int salaryId, int companyId)
        {
            var result = new SalaryEntity();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetSalaryById", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@SalaryId", salaryId);
                cmd.Parameters.AddWithValue("@CompanyId", companyId); // New parameter

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                if (reader.Read())
                {
                    result.SalaryId = Convert.ToInt32(reader["SalaryId"]);
                    result.EmployeeId = Convert.ToInt32(reader["EmployeeId"]);
                    result.Month = Convert.ToInt32(reader["Month"]);
                    result.Year = Convert.ToInt32(reader["Year"]);
                    result.EmployeeCategory = Convert.ToInt32(reader["EmployeeCategory"]);
                    result.BasicSalary = Convert.ToDecimal(reader["BasicSalary"]);
                    result.HRA = Convert.ToDecimal(reader["HRA"]);
                    result.ConveyanceAllowance = Convert.ToDecimal(reader["ConveyanceAllowance"]);
                    result.FixedAllowance = Convert.ToDecimal(reader["FixedAllowance"]);
                    result.Bonus = Convert.ToDecimal(reader["Bonus"]);
                    result.Arrears = Convert.ToDecimal(reader["Arrears"]);
                    result.OvertimeHours = Convert.ToDecimal(reader["OvertimeHours"]);
                    result.OvertimeRate = Convert.ToDecimal(reader["OvertimeRate"]);
                    result.OvertimeAmount = Convert.ToDecimal(reader["OvertimeAmount"]);
                    result.LeaveEncashment = Convert.ToDecimal(reader["LeaveEncashment"]);
                    result.SpecialAllowance = Convert.ToDecimal(reader["SpecialAllowance"]);
                    result.PFEmployee = Convert.ToDecimal(reader["PFEmployee"]);
                    result.ESICEmployee = Convert.ToDecimal(reader["ESICEmployee"]);
                    result.ProfessionalTax = Convert.ToDecimal(reader["ProfessionalTax"]);
                    result.TDS = Convert.ToDecimal(reader["TDS"]);
                    result.LoanRepayment = Convert.ToDecimal(reader["LoanRepayment"]);
                    result.OtherDeductions = Convert.ToDecimal(reader["OtherDeductions"]);
                    result.AbsentDays = Convert.ToInt32(reader["AbsentDays"]);
                    result.TotalWorkingDays = Convert.ToInt32(reader["TotalWorkingDays"]);
                    result.Status = Convert.ToInt32(reader["Status"]);
                    result.PaymentDate = reader["PaymentDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["PaymentDate"]);
                    result.GrossEarnings = Convert.ToDecimal(reader["GrossEarnings"]);
                    result.TotalDeductions = Convert.ToDecimal(reader["TotalDeductions"]);
                    result.NetSalary = Convert.ToDecimal(reader["NetSalary"]);
                    result.CTC = Convert.ToDecimal(reader["CTC"]);
                    result.CreatedAt = Convert.ToDateTime(reader["CreatedAt"]);
                    result.UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedAt"]);
                    result.CompanyId = Convert.ToInt32(reader["CompanyId"]);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DAL Error: Failed to fetch salary by ID", ex);
            }

            return result;
        }

        public async Task<IEnumerable<SalaryEntity>> GetSalaryByEmployeeAsync(int employeeId, int year, int month)
        {
            var list = new List<SalaryEntity>();

            try
            {
                await using var conn = new SqlConnection(_connectionString);
                await using var cmd = new SqlCommand("usp_GetSalaryByEmployee", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                cmd.Parameters.AddWithValue("@Month", month);
                cmd.Parameters.AddWithValue("@Year", year);

                await conn.OpenAsync();
                await using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var salary = new SalaryEntity
                    {
                        SalaryId = reader["SalaryId"] as int? ?? 0,
                        EmployeeId = reader["EmployeeId"] as int? ?? 0,
                        Month = reader["Month"] as int? ?? 0,
                        Year = reader["Year"] as int? ?? 0,
                        EmployeeCategory = reader["EmployeeCategory"] as int? ?? 0,
                        BasicSalary = reader["BasicSalary"] as decimal? ?? 0,
                        HRA = reader["HRA"] as decimal? ?? 0,
                        ConveyanceAllowance = reader["ConveyanceAllowance"] as decimal? ?? 0,
                        FixedAllowance = reader["FixedAllowance"] as decimal? ?? 0,
                        Bonus = reader["Bonus"] as decimal? ?? 0,
                        Arrears = reader["Arrears"] as decimal? ?? 0,
                        OvertimeHours = reader["OvertimeHours"] as decimal? ?? 0,
                        OvertimeRate = reader["OvertimeRate"] as decimal? ?? 0,
                        OvertimeAmount = reader["OvertimeAmount"] as decimal? ?? 0,
                        LeaveEncashment = reader["LeaveEncashment"] as decimal? ?? 0,
                        SpecialAllowance = reader["SpecialAllowance"] as decimal? ?? 0,
                        PFEmployee = reader["PFEmployee"] as decimal? ?? 0,
                        ESICEmployee = reader["ESICEmployee"] as decimal? ?? 0,
                        ProfessionalTax = reader["ProfessionalTax"] as decimal? ?? 0,
                        TDS = reader["TDS"] as decimal? ?? 0,
                        LoanRepayment = reader["LoanRepayment"] as decimal? ?? 0,
                        OtherDeductions = reader["OtherDeductions"] as decimal? ?? 0,
                        AbsentDays = reader["AbsentDays"] as int? ?? 0,
                        TotalWorkingDays = reader["TotalWorkingDays"] as int? ?? 0,
                        Status = reader["Status"] as int? ?? 0,
                        PaymentDate = reader["PaymentDate"] as DateTime? ?? (DateTime?)null,
                        GrossEarnings = reader["GrossEarnings"] as decimal? ?? 0,
                        TotalDeductions = reader["TotalDeductions"] as decimal? ?? 0,
                        NetSalary = reader["NetSalary"] as decimal? ?? 0,
                        CTC = reader["CTC"] as decimal? ?? 0,
                        CreatedAt = reader["CreatedAt"] as DateTime? ?? DateTime.MinValue,
                        UpdatedAt = reader["UpdatedAt"] as DateTime? ?? DateTime.MinValue
                    };

                    list.Add(salary);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DAL Error: Failed to fetch salary records", ex);
            }

            return list;
        }

        public async Task<IEnumerable<(int Month, int Year)>> GetSalaryPeriodsByEmployeeAsync(int employeeId)
        {
            var results = new List<(int, int)>();
            try
            {
                using var conn = new SqlConnection(_connectionString);
                using var cmd = new SqlCommand("usp_GetSalaryPeriodsByEmployee", conn)
                {
                    CommandType = CommandType.StoredProcedure
                };

                cmd.Parameters.AddWithValue("@EmployeeId", employeeId);

                await conn.OpenAsync();
                using var reader = await cmd.ExecuteReaderAsync();
                while (reader.Read())
                {
                    int month = Convert.ToInt32(reader["Month"]);
                    int year = Convert.ToInt32(reader["Year"]);
                    results.Add((month, year));
                }
            }
            catch (Exception ex)
            {
                throw new Exception("DAL Error: Failed to fetch salary periods", ex);
            }

            return results;
        }
        private SalaryEntity MapToSalaryEntity(SqlDataReader reader)
        {
            return new SalaryEntity
            {
                SalaryId = Convert.ToInt32(reader["SalaryId"]),
                EmployeeId = Convert.ToInt32(reader["EmployeeId"]),
                Month = Convert.ToInt32(reader["Month"]),
                Year = Convert.ToInt32(reader["Year"]),
                EmployeeCategory = Convert.ToInt32(reader["EmployeeCategory"]),

                // Earnings
                BasicSalary = Convert.ToDecimal(reader["BasicSalary"]),
                HRA = Convert.ToDecimal(reader["HRA"]),
                ConveyanceAllowance = Convert.ToDecimal(reader["ConveyanceAllowance"]),
                FixedAllowance = Convert.ToDecimal(reader["FixedAllowance"]),
                Bonus = Convert.ToDecimal(reader["Bonus"]),
                Arrears = Convert.ToDecimal(reader["Arrears"]),
                OvertimeHours = Convert.ToDecimal(reader["OvertimeHours"]),
                OvertimeRate = Convert.ToDecimal(reader["OvertimeRate"]),
                OvertimeAmount = Convert.ToDecimal(reader["OvertimeAmount"]),
                LeaveEncashment = Convert.ToDecimal(reader["LeaveEncashment"]),
                SpecialAllowance = Convert.ToDecimal(reader["SpecialAllowance"]),

                // Deductions
                PFEmployee = Convert.ToDecimal(reader["PFEmployee"]),
                ESICEmployee = Convert.ToDecimal(reader["ESICEmployee"]),
                ProfessionalTax = Convert.ToDecimal(reader["ProfessionalTax"]),
                TDS = Convert.ToDecimal(reader["TDS"]),
                LoanRepayment = Convert.ToDecimal(reader["LoanRepayment"]),
                OtherDeductions = Convert.ToDecimal(reader["OtherDeductions"]),

                // Meta
                AbsentDays = Convert.ToInt32(reader["AbsentDays"]),
                TotalWorkingDays = Convert.ToInt32(reader["TotalWorkingDays"]),
                Status = Convert.ToInt32(reader["Status"]),
                PaymentDate = reader["PaymentDate"] == DBNull.Value ? null : Convert.ToDateTime(reader["PaymentDate"]),

                // Calculated
                GrossEarnings = Convert.ToDecimal(reader["GrossEarnings"]),
                TotalDeductions = Convert.ToDecimal(reader["TotalDeductions"]),
                NetSalary = Convert.ToDecimal(reader["NetSalary"]),
                CTC = Convert.ToDecimal(reader["CTC"]),

                // Audit
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                UpdatedAt = reader["UpdatedAt"] == DBNull.Value ? null : Convert.ToDateTime(reader["UpdatedAt"]),

                // Company
                CompanyId = Convert.ToInt32(reader["CompanyId"])
            };
        }

    }
}
