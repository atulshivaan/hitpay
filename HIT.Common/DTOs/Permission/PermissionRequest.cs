using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Permission
{
    public class PermissionRequest
    {
        public int AdminUserId { get; set; }
        public string ModuleName { get; set; } // "Employee", "Salary", etc.
        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
