using System;
using System.Collections.Generic;
using WebAppEmpAddressApi.Domain.Models;

namespace WebAppEmpAddressApi.Data.Entities;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string FullName { get; set; } = null!;

    public string? Department { get; set; }

    public string? Designation { get; set; }

    public decimal Salary { get; set; }

    public DateTime JoinDate { get; set; }

    public int UserId { get; set; }

    public virtual ICollection<EmployeesAddress> EmployeesAddresses { get; set; } = new List<EmployeesAddress>();

    public virtual User User { get; set; } = null!;

    public Employee FromModel(EmployeeModel employeeModel)
    {
        if (employeeModel != null)
        {
            EmployeeId=employeeModel.EmployeeId;
            FullName=employeeModel.FullName;
            Department=employeeModel.Department;
            Designation=employeeModel.Designation;
            Salary=employeeModel.Salary;
            JoinDate=employeeModel.JoinDate;
            UserId=employeeModel.UserId;
        }
        return this;
    }

    public EmployeeModel ToModel()
    {
        return new EmployeeModel
        {
            EmployeeId = EmployeeId,
            FullName = FullName,
            Department = Department,
            Designation = Designation,
            Salary = Salary,
            JoinDate = JoinDate,
            UserId = UserId,
            User = User != null? User.ToModel():null
        };
    }
}
