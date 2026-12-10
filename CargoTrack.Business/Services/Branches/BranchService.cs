using CargoTrack.Business.Services.Cities;
using CargoTrack.DataAccess.Repositories.Branches;
using CargoTrack.DTO.DTOs.BranchDtos;
using CargoTrack.Entity.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Branches
{
	public class BranchService : IBranchService
	{
		private readonly IBranchRepository _branchRepository;
		private readonly ICityService _cityService;

		public BranchService(IBranchRepository branchRepository, ICityService cityService)
		{
			_branchRepository = branchRepository;
			_cityService = cityService;
		}


		public async Task<List<ResultBranchDto>> GetAllAsync()
		{
			var branches =await _branchRepository.GetAllAsync();
			var cities = await _cityService.GetAllAsync();

			return branches.Select(b => new ResultBranchDto
			{
				Id = b.Id,
				Name = b.Name,
				CityName = cities.FirstOrDefault(c => c.Id == b.CityId)?.Name ?? string.Empty
			}).ToList();
		}

		

		public async Task<UpdateBranchDto?> GetByIdAsync(Guid id)
		{
			var branch= await _branchRepository.GetByIdAsync(id);
			if(branch is null)
			{
				return null;
			}
			return new UpdateBranchDto
			{
				Id = branch.Id,
				Name = branch.Name,
				CityId = branch.CityId,
			};
		}


		public async Task CreateAsync(CreateBranchDto dto)
		{
			var branch = new Branch
			{
				Name = dto.Name,
				CityId = dto.CityId
			};

			await _branchRepository.CreateAsync(branch);
		}

		public async Task UpdateAsync(UpdateBranchDto dto)
		{
			var branch = await _branchRepository.GetByIdAsync(dto.Id);
			if(branch is null)
			{
				return;
			}

			branch.Name = dto.Name;
			branch.CityId = dto.CityId;
			await _branchRepository.UpdateAsync(branch);
		}


		public async Task DeleteAsync(Guid id)
		{
			var branch = await _branchRepository.GetByIdAsync(id);
			if(branch is null)
			{
				return;
			}
			await _branchRepository.SoftDeleteAsync(branch);
		}



	
	}
}
