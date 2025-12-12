using WebAppEmpAddressApi.Domain.Models;

namespace WebAppEmpAddressApi.EntryModels
{
    public class EmployeeAddressEntryModel
    {
        public int Id { get; set; }

        public string HouseNo { get; set; }

        public string? HouseName { get; set; }

        public string Place { get; set; }

        public string City { get; set; }

        public string State { get; set; }

        public int EmployeeId { get; set; }
        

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
                EmployeeId = EmployeeId
            };
        }
    }
}
