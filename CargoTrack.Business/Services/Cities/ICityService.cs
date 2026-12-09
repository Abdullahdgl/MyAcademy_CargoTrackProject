using CargoTrack.DTO.DTOs.CityDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Cities
{
	public interface ICityService
	{
		Task<List<ResultCityDto>> GetAllAsync();
		Task<UpdateCityDto?> GetByIdAsync(Guid id);
		Task CreateAsync(CreateCityDto dto);
		Task UpdateAsync(UpdateCityDto dto);
		Task DeleteAsync(Guid id);

	}
}
