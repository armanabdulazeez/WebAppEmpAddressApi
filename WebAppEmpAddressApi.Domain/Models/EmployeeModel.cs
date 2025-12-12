using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WebAppEmpAddressApi.Domain.Models
{
    public class EmployeeModel
    {
        public int EmployeeId { get; set; }

        public string FullName { get; set; } = null!;

        public string? Department { get; set; }

        public string? Designation { get; set; }

        public decimal Salary { get; set; }

        public DateTime JoinDate { get; set; }

        public int UserId { get; set; }

        public virtual List<EmployeesAddressModel> EmployeesAddresses { get; set; } = new List<EmployeesAddressModel>();

        public virtual UserModel User { get; set; } = null!;
    }
}
