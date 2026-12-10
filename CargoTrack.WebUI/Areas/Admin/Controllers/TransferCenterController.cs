using CargoTrack.Business.Services.Cities;
using CargoTrack.Business.Services.TransferCenters;
using CargoTrack.DTO.DTOs.TransferCenterDtos;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace CargoTrack.WebUI.Areas.Admin.Controllers
{
	[Area("Admin")]
	[Authorize(Roles = "Admin")]
	public class TransferCenterController : Controller
	{
		private readonly ITransferCenterService _transferCenterService;
		private readonly ICityService _cityService;
		private readonly IValidator<CreateTransferCenterDto> _createValidator;
		private readonly IValidator<UpdateTransferCenterDto> _updateValidator;

		public TransferCenterController(
			ITransferCenterService transferCenterService,
			ICityService cityService,
			IValidator<CreateTransferCenterDto> createValidator,
			IValidator<UpdateTransferCenterDto> updateValidator)
		{
			_transferCenterService = transferCenterService;
			_cityService = cityService;
			_createValidator = createValidator;
			_updateValidator = updateValidator;
		}


		public async Task<IActionResult> Index()
		{
			return View(await _transferCenterService.GetAllAsync());
		}

		[HttpGet]
		public async Task<IActionResult> Create()
		{
			await FillCitiesAsync();
			return View();
		}


		[HttpPost]
		public async Task<IActionResult> Create(CreateTransferCenterDto dto)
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

			await _transferCenterService.CreateAsync(dto);
			return RedirectToAction(nameof(Index));
		}


		[HttpGet]
		public async Task<IActionResult> Update(Guid id)
		{
			var center = await _transferCenterService.GetByIdAsync(id);
			if (center is null)
			{
				return RedirectToAction(nameof(Index));
			}

			await FillCitiesAsync();
			return View(center);
		}

		[HttpPost]
		public async Task<IActionResult> Update(UpdateTransferCenterDto dto)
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

			await _transferCenterService.UpdateAsync(dto);
			return RedirectToAction(nameof(Index));
		}

		[HttpPost]
		public async Task<IActionResult> Delete(Guid id)
		{
			await _transferCenterService.DeleteAsync(id);
			return RedirectToAction(nameof(Index));
		}

		private async Task FillCitiesAsync()
		{
			var cities = await _cityService.GetAllAsync();
			ViewBag.Cities = new SelectList(cities, "Id", "Name");
		}

	}
}
