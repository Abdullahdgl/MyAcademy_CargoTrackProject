using CargoTrack.Business.Services.Branches;
using CargoTrack.Business.Services.Cities;
using CargoTrack.DTO.DTOs.BranchDtos;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Authorize(Roles = "Admin")]
	public class BranchController : Controller
	{
		private readonly IBranchService _branchService;
		private readonly ICityService _cityService;
		private readonly IValidator<CreateBranchDto> _createValidator;
		private readonly IValidator<UpdateBranchDto> _updateValidator;

		public BranchController(
			IBranchService branchService,
			ICityService cityService,
			IValidator<CreateBranchDto> createValidator,
			IValidator<UpdateBranchDto> updateValidator)
		{
			_branchService = branchService;
			_cityService = cityService;
			_createValidator = createValidator;
			_updateValidator = updateValidator;
		}

		public async Task<IActionResult> Index()
		{
			return View(await _branchService.GetAllAsync());
		}

		[HttpGet]
		public async Task<IActionResult> Create()
		{
			await FillCitiesAsync();
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateBranchDto dto)
		{
			var validation = await _createValidator.ValidateAsync(dto);
			if (!validation.IsValid)
			{
				foreach (var error in validation.Errors)
				{
					ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
				}

				await FillCitiesAsync();
				return View(dto);
			}

			await _branchService.CreateAsync(dto);
			return RedirectToAction(nameof(Index));
		}

		[HttpGet]
		public async Task<IActionResult> Update(Guid id)
		{
			var branch = await _branchService.GetByIdAsync(id);
			if (branch is null)
			{
				return RedirectToAction(nameof(Index));
			}

			await FillCitiesAsync();
			return View(branch);
		}

		[HttpPost]
		public async Task<IActionResult> Update(UpdateBranchDto dto)
		{
			var validation = await _updateValidator.ValidateAsync(dto);
			if (!validation.IsValid)
			{
				foreach (var error in validation.Errors)
				{
					ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
				}

				await FillCitiesAsync();
				return View(dto);
			}

			await _branchService.UpdateAsync(dto);
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		public async Task<IActionResult> Delete(Guid id)
		{
			await _branchService.DeleteAsync(id);
			return RedirectToAction(nameof(Index));
		}

		private async Task FillCitiesAsync()
		{
			var cities = await _cityService.GetAllAsync();
			ViewBag.Cities = new SelectList(cities, "Id", "Name");
		}
	}
}