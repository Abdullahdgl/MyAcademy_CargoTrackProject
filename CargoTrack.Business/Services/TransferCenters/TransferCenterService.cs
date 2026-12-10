using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CargoTrack.Business.Services.Cities;
using CargoTrack.DataAccess.Repositories.TransferCenters;
using CargoTrack.DTO.DTOs.TransferCenterDtos;
using CargoTrack.Entity.Entities;

namespace CargoTrack.Business.Services.TransferCenters
{
	public class TransferCenterService : ITransferCenterService
	{
		private readonly ITransferCenterRepository _transferCenterRepository;
		private readonly ICityService _cityService;

		public TransferCenterService(ITransferCenterRepository transferCenterRepository, ICityService cityService)
		{
			_transferCenterRepository = transferCenterRepository;
			_cityService = cityService;
		}

		public async Task<List<ResultTransferCenterDto>> GetAllAsync()
		{
			var centers = await _transferCenterRepository.GetAllAsync();
			var cities = await _cityService.GetAllAsync();

			return centers.Select(t => new ResultTransferCenterDto
			{
				Id = t.Id,
				Name = t.Name,
				CityName = cities.FirstOrDefault(c => c.Id == t.CityId)?.Name ?? string.Empty
			}).ToList();
		}

		public async Task<UpdateTransferCenterDto?> GetByIdAsync(Guid id)
		{
			var center = await _transferCenterRepository.GetByIdAsync(id);
			if (center is null)
			{
				return null;
			}

			return new UpdateTransferCenterDto
			{
				Id = center.Id,
				Name = center.Name,
				CityId = center.CityId
			};
		}

		public async Task CreateAsync(CreateTransferCenterDto dto)
		{
			var center = new TransferCenter
			{
				Name = dto.Name,
				CityId = dto.CityId
			};

			await _transferCenterRepository.CreateAsync(center);
		}

		public async Task UpdateAsync(UpdateTransferCenterDto dto)
		{
			var center = await _transferCenterRepository.GetByIdAsync(dto.Id);
			if (center is null)
			{
				return;
			}

			center.Name = dto.Name;
			center.CityId = dto.CityId;
			await _transferCenterRepository.UpdateAsync(center);
		}

		public async Task DeleteAsync(Guid id)
		{
			var center = await _transferCenterRepository.GetByIdAsync(id);
			if (center is null)
			{
				return;
			}

			await _transferCenterRepository.SoftDeleteAsync(center);
		}
	}
}