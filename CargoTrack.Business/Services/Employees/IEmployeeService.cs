using CargoTrack.DTO.DTOs.CityDtos;
using CargoTrack.DTO.DTOs.EmployeeDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Employees
{
	public interface IEmployeeService
	{
		Task<List<ResultCityDto>> GetAllAsync();
		Task<UpdateCityDto?> GetByIdAsync(Guid id);
		Task CreateAsync(CreateEmployeeDto dto);
		Task UpdateAsync(UpdateEmployeeDto dto);
		Task DeleteAsync(Guid id);
	}
}
