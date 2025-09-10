using HIT.DAL.Models.Base;
using HIT.DAL.Models.ShiftRelations;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HIT.DAL.Models.ShiftModles
{
    public class Shift : AuditInfo
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Shift Name is required.")]
        [MaxLength(100)]
        public string ShiftName { get; set; }

        [Required(ErrorMessage = "Shift start time is required")]
        public TimeSpan ShiftStart { get; set; }

        [Required(ErrorMessage = "Shift end time is required")]
        public TimeSpan ShiftEnd { get; set; }

        // ✅ Payable hours boundary logic
        public bool IsShiftMarginEnabled { get; set; }
        public TimeSpan? MarginBeforeShift { get; set; }
        public TimeSpan? MarginAfterShift { get; set; }

        // ✅ Core working hours logic
        public bool IsCoreHoursEnabled { get; set; }
        public TimeSpan? CoreStart { get; set; }
        public TimeSpan? CoreEnd { get; set; }

        // ✅ Weekends logic
        public bool IsWeekendBasedOnLocation { get; set; }

        // ✅ Allowance
        public bool HasShiftAllowance { get; set; }
        [Column(TypeName = "decimal(18,2)")]

        public decimal? ShiftAllowanceAmount { get; set; }

        // ✅ Department mapping
        public List<DepartmentShift> DepartmentShifts { get; set; } = new();

      //  public int CompanyId { get; set; }
        }
}
