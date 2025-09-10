using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Salary
{
    public class SalaryDetailsResponseDto : SalaryDetailsRequestDto
    {
        public int SalaryId { get; set; }

        // Calculated
        public decimal OvertimeAmount { get; set; }
        public decimal GrossEarnings { get; set; }
        public decimal TotalDeductions { get; set; }
        public decimal NetSalary { get; set; }
        public decimal CTC { get; set; }

        // Audit
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public List<string>? IgnoredComponents { get; set; }
    }
}
