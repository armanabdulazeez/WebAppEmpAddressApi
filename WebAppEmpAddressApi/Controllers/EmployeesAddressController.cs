using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WebAppEmpAddressApi.Domain.Models;
using WebAppEmpAddressApi.Domain.Services;
using WebAppEmpAddressApi.EntryModels;
using WebAppEmpAddressApi.ViewModels;

namespace WebAppEmpAddressApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Produces("application/json")]
    //[Authorize]
    public class EmployeesAddressController : ControllerBase
    {
        private readonly IEmployeeAddressService _addressService;

        public EmployeesAddressController(IEmployeeAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpGet("GetAllAddresses")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetAllAddresses()
        {
            try
            {
                var addresses = await _addressService.GetAllAsync();
                if (addresses == null || !addresses.Any())
                    return NoContent();

                var result = addresses
                    .Select(a => EmployeeAddressViewModel.FromModel(a))
                    .ToList();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("GetAddressesByEmpId/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetAddressesByEmpId(int id)
        {
            try
            {
                var addresses = await _addressService.GetAddressByEmpId(id);

                var result = addresses?
                    .Select(a => EmployeeAddressViewModel.FromModel(a))
                    .ToList() ?? new List<EmployeeAddressViewModel>();

                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }
        }

        [HttpGet("GetAddressById/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> GetAddressById(int id)
        {
            try
            {
                var address = await _addressService.GetByIdAsync(id);
                if (address == null)
                    return NoContent();

                var result = EmployeeAddressViewModel.FromModel(address);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
            }   
        }

        [HttpPost("AddAddress")]
        [ProducesResponseType(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult> Add([FromBody]EmployeeAddressEntryModel entry)
        {
            if (entry == null)
                return BadRequest(new { message = "Invalid address data" });
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var model = entry.ToModel();

            var newaddress = await _addressService.AddAsync(model, userId);

            return Ok(new { CreatedAddress = newaddress, Message = "Created successfully" });
        }

        [HttpPut("UpdateAddress/{id}")]
        public async Task<ActionResult> Update([FromBody] EmployeeAddressEntryModel entry)
        {
            if (entry == null)
                return BadRequest(new { message = "Invalid address data" });
            var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var model = entry.ToModel();
            var updatedaddress = await _addressService.UpdateAsync(model, userId);
            return Ok(updatedaddress);
        }

        [HttpDelete("DeleteAddress/{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<bool>> DeleteAddress(int id)
        {
            if (id > 0)
            {
                bool res = await _addressService.DeleteAsync(id);
                if (res)
                    return Ok(res);
                else
                    return NotFound(new { message = "Address not found or could not be deleted." });
            }
            return BadRequest("Invalid address Id");
        }
    }

}
