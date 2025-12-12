using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAppEmpAddressApi.Domain.Models;

namespace WebAppEmpAddressApi.Domain.Services
{
    public interface IEmployeeAddressService
    {
        Task<List<EmployeesAddressModel>> GetAllAsync();
        Task<EmployeesAddressModel> GetByIdAsync(int id);
        Task<EmployeesAddressModel> AddAsync(EmployeesAddressModel model,int userid);
        Task<bool> UpdateAsync(EmployeesAddressModel model,int userid);
        Task<bool> DeleteAsync(int id);
        Task<List<EmployeesAddressModel>> GetAddressByEmpId(int id);
    }
}
