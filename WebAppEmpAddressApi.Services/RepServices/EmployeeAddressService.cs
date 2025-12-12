using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAppEmpAddressApi.Domain.Models;
using WebAppEmpAddressApi.Domain.Repositories;
using WebAppEmpAddressApi.Domain.Services;


namespace WebAppEmpAddressApi.Services.RepServices
{
    public class EmployeeAddressService : IEmployeeAddressService
    {
        private readonly IEmployeeAddressRepository _employeeAddressRepository;

        public EmployeeAddressService(IEmployeeAddressRepository employeeAddressRepository)
        {
            _employeeAddressRepository = employeeAddressRepository;
        }

        public async Task<EmployeesAddressModel> AddAsync(EmployeesAddressModel model,int userId)
        {
            model.CreatedBy = userId;
            model.CreatedDate = DateTime.Now;

            return await _employeeAddressRepository.AddAsync(model);
        }

        public async Task<bool> DeleteAsync(int id)
           =>await _employeeAddressRepository.DeleteAsync(id);

        public async Task<List<EmployeesAddressModel>> GetAddressByEmpId(int id)
            =>await _employeeAddressRepository.GetAddressByEmpId(id);

        public async Task<List<EmployeesAddressModel>> GetAllAsync()
            => await _employeeAddressRepository.GetAllAsync();

        public async Task<EmployeesAddressModel> GetByIdAsync(int id)
            =>await _employeeAddressRepository.GetByIdAsync(id);

        public async Task<bool> UpdateAsync(EmployeesAddressModel model,int userId)
        {
            model.UpdatedBy = userId;
            model.UpdatedDate = DateTime.Now;

            return await _employeeAddressRepository.UpdateAsync(model);
        }
    }
}
