using CargoTrack.DataAccess.Repositories.Cities;
using CargoTrack.DTO.DTOs.CityDtos;
using CargoTrack.Entity.Entities;
using Mapster;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Cities
{
	public class CityService : ICityService
	{

		private readonly ICityRepository _cityRepository;

		public CityService(ICityRepository cityRepository)
		{
			_cityRepository = cityRepository;
		}

	

		public async Task<List<ResultCityDto>> GetAllAsync()
		{
			var cities = await  _cityRepository.GetAllAsync();
			return cities.Adapt<List<ResultCityDto>>();

		}

		public async Task<UpdateCityDto?> GetByIdAsync(Guid id)
		{
			var city = await _cityRepository.GetByIdAsync(id);
			return city?.Adapt<UpdateCityDto>();
		}

		public async Task CreateAsync(CreateCityDto dto)
		{
			var city = dto.Adapt<City>();
			await _cityRepository.CreateAsync(city);
		}

		public async Task DeleteAsync(Guid id)
		{
			var city = await _cityRepository.GetByIdAsync(id);
			if(city is null)
			{
				return;
			}
			await _cityRepository.SoftDeleteAsync(city);
		}

		public async Task UpdateAsync(UpdateCityDto dto)
		{
			var city = await _cityRepository.GetByIdAsync(dto.Id);
			if(city is null)
			{
				return;
			}
			city.Name = dto.Name;
			await _cityRepository.UpdateAsync(city);

		}
	}
}
