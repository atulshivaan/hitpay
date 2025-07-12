using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Employee
{
    public class EmployeePersonal
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }

        public DateTime DateOfBirth { get; set; }
        public int Age => DateTime.Now.Year - DateOfBirth.Year;
        public string FatherName { get; set; }
        public string PAN { get; set; }
        public string DifferentlyAbledType { get; set; }
        public string PersonalEmail { get; set; }

        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string City { get; set; }
        public string State { get; set; }
        public string PinCode { get; set; }
    }
}
