using CargoTrack.Business.Services.Cities;
using CargoTrack.DTO.DTOs.CityDtos;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{

	[Area("Admin")]
	[Authorize(Roles = "Admin")]
	public class CityController : Controller
	{


		private readonly ICityService _cityService;
		private readonly IValidator<CreateCityDto> _createCityValidator;
		private readonly IValidator<UpdateCityDto> _updateCityValidator;

		public CityController(ICityService cityService, IValidator<CreateCityDto> createCityValidator, IValidator<UpdateCityDto> updateCityValidator)
		{
			_cityService = cityService;
			_createCityValidator = createCityValidator;
			_updateCityValidator = updateCityValidator;
		}

		public async Task<IActionResult> Index()
		{
			var cities = await _cityService.GetAllAsync();
			return View(cities);
		}
		public IActionResult Create()
		{
			return View();
		}

		[HttpPost]
		public async Task<IActionResult> Create(CreateCityDto dto)
		{

			var validation = await _createCityValidator.ValidateAsync(dto);
			if (!validation.IsValid)
			{
				foreach (var error in validation.Errors)
				{
					ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
				}
				return View(dto);
			}
			await _cityService.CreateAsync(dto);

			return RedirectToAction(nameof(Index));
		}

		[HttpGet]
		public async Task<IActionResult> Update(Guid id)
		{
			var city = await _cityService.GetByIdAsync(id);
			if (city is null)
			{
				return RedirectToAction(nameof(Index));
			}

			return View(city);
		}


		[HttpPost]
		public async Task<IActionResult> Update(UpdateCityDto dto)
		{
			var validation = await _updateCityValidator.ValidateAsync(dto);
			if (!validation.IsValid)
			{
				foreach(var error in validation.Errors)
				{
					ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
				}
				return View(dto);
			}
			await _cityService.UpdateAsync(dto);
			return RedirectToAction(nameof(Index));
		}


		[HttpPost]
		public async Task<IActionResult> Delete(Guid id)
		{
			await _cityService.DeleteAsync(id);
			return RedirectToAction(nameof(Index));
		}


	}
}
