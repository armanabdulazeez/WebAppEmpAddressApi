using System;
using System.Collections.Generic;
using WebAppEmpAddressApi.Domain.Models;

namespace WebAppEmpAddressApi.Data.Entities;

public partial class EmployeesAddress
{
    public int Id { get; set; }

    public string HouseNo { get; set; } = null!;

    public string? HouseName { get; set; }

    public string Place { get; set; } = null!;

    public string City { get; set; } = null!;

    public string State { get; set; } = null!;

    public int EmployeeId { get; set; }

    public int CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }

    public virtual Employee Employee { get; set; } = null!;

    public EmployeesAddress FromModel(EmployeesAddressModel employeesAddressModel)
    {
        if (employeesAddressModel != null)
        {
            Id=employeesAddressModel.Id;
            HouseNo = employeesAddressModel.HouseNo;
            HouseName = employeesAddressModel.HouseName;
            Place = employeesAddressModel.Place;
            City = employeesAddressModel.City;
            State = employeesAddressModel.State;
            EmployeeId = employeesAddressModel.EmployeeId;
            CreatedBy = employeesAddressModel.CreatedBy;
            UpdatedBy= employeesAddressModel.UpdatedBy;
            CreatedDate= employeesAddressModel.CreatedDate;
            UpdatedDate = employeesAddressModel.UpdatedDate;
        }
        return this;
    }

    public EmployeesAddressModel ToModel()
    {
        return new EmployeesAddressModel
        {
            Id = Id,
            HouseNo = HouseNo,
            HouseName = HouseName,
            Place = Place,
            City = City,
            State = State,
            EmployeeId = EmployeeId,
            CreatedBy= CreatedBy,
            UpdatedBy= UpdatedBy,
            CreatedDate=CreatedDate,
            UpdatedDate= UpdatedDate
        };
    }
}
