using HIT.Common.DTOs.Salary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace HIT.BLL.Interfaces.Salary
{
    public interface ISalaryService
    {
        Task<SalaryDetailsResponseDto> CreateOrUpdateSalaryAsync(SalaryDetailsRequestDto request);
      //  Task<SalaryDetailsResponseDto> GetSalaryByIdAsync(int salaryId);
        Task<IEnumerable<SalaryDetailsResponseDto>> GetSalaryByEmployeeAsync(int employeeId, int year, int month);
        Task<SalaryDetailsResponseDto> CreateSalaryAsync(SalaryDetailsRequestDto request);
        Task<SalaryDetailsResponseDto> UpdateSalaryAsync(SalaryDetailsRequestDto request);
        Task<IEnumerable<MonthYearDto>> GetSalaryPeriodsAsync(int employeeId);
        Task<byte[]> ExportSalaryAsync(int employeeId, int year, int month);
        Task ImportSalaryAsync(Stream excelStream);
        Task<SalaryDetailsResponseDto> GetSalaryByIdAsync(int salaryId);
        Task<byte[]> ExportAllSalariesAsync();


    }
}
