using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models
{
   public class PaySchedule
{
    public int Id { get; set; }

    public string Name { get; set; } // Ex: Monthly Pay, Biweekly Pay etc.

    public List<string> WorkWeekDays { get; set; } // ["Mon", "Tue", "Wed", "Thu", "Fri"]

    public string SalaryBasedOn { get; set; } // "ActualDaysInMonth" or "OrganizationWorkingDays"

    public int? OrganizationWorkingDays { get; set; } // Only if SalaryBasedOn is OrgWorkingDays

    public string PayOnType { get; set; } // "LastWorkingDay" or "SpecificDay"

    public int? SpecificPayDay { get; set; } // If PayOnType is SpecificDay (1-31)

    public DateTime FirstPayrollStartFrom { get; set; } // Eg. 01-Jul-2025

    public string PayFrequency { get; set; } // Monthly / Weekly / Biweekly
}
}
