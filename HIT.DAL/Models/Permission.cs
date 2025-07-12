using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models
{
    public class Permission
    {
        public int Id { get; set; }
        public int AdminUserId { get; set; }  // This is a User with RoleEnum.Admin
        public string ModuleName { get; set; } // "Employee", "Salary", etc.

        public bool CanView { get; set; }
        public bool CanCreate { get; set; }
        public bool CanEdit { get; set; }
        public bool CanDelete { get; set; }
    }
}
