using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Policy.LatePolicy
{
    public class LatePolicyMasterResponse
    {
        public int LatePolicyId { get; set; }
        public string PolicyName { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }

        // Validity
        public DateTime EffectiveFrom { get; set; }
        public DateTime? EffectiveTo { get; set; }

        // Core Rules
        public int GraceMinutesPerDay { get; set; }
        public int MaxGraceOccurrences { get; set; }
        public int LateThresholdMinutes { get; set; }
        public int MaxLateAllowedPerMonth { get; set; }

        // Penalties
        public bool DeductHalfDay { get; set; }
        public bool DeductFullDay { get; set; }
        public decimal? DeductionAmount { get; set; }
        public string? DeductionType { get; set; }

        // Escalation & Flexibility
        public int? EscalationLevel { get; set; }
        public bool NotifyManager { get; set; }
        public bool NotifyHR { get; set; }
        public bool NotifyPayroll { get; set; }
        public bool AllowWorkFromHomeAdjustment { get; set; }
        public bool AllowShiftSwap { get; set; }

        // 🔗 Mapping Data
        public List<string> WorkTypes { get; set; } = new();
        public List<string> Shifts { get; set; } = new();
        public List<string> Departments { get; set; } = new();
        public List<string> Locations { get; set; } = new();
    }
}
