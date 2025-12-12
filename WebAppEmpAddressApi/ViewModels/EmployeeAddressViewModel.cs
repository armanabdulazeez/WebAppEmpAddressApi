using WebAppEmpAddressApi.Domain.Models;

namespace WebAppEmpAddressApi.ViewModels
{
    public class EmployeeAddressViewModel
    {
        public int Id { get; set; }

        public string HouseNo { get; set; } 

        public string? HouseName { get; set; }

        public string Place { get; set; } 

        public string City { get; set; } 

        public string State { get; set; } 

        public int EmployeeId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? UpdatedDate { get; set; }

        public static EmployeeAddressViewModel FromModel(EmployeesAddressModel model)
        {
            if(model != null)
            {
                return new EmployeeAddressViewModel
                {
                    Id = model.Id,
                    HouseNo = model.HouseNo,
                    HouseName = model.HouseName,
                    Place = model.Place,
                    City = model.City,
                    State = model.State,
                    EmployeeId = model.EmployeeId,
                    CreatedDate = model.CreatedDate,
                    CreatedBy = model.CreatedBy,
                    UpdatedDate = model.UpdatedDate,
                    UpdatedBy = model.UpdatedBy,
                };
            }
            return null;
        }
    }
}
