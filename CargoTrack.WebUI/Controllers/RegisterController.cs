using CargoTrack.Business.Services.Users;
using CargoTrack.DTO.DTOs.UserDtos;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers
{
	public class RegisterController : Controller
	{

		private readonly IUserService _userService;
		private readonly IValidator<RegisterUserDto> _validator;
		public RegisterController(IUserService userService, IValidator<RegisterUserDto> validator)
		{
			_userService = userService;
			_validator = validator;
		}

		[HttpGet]
		public IActionResult Index()
		{
			return View();
		}


		[HttpPost]
		public async Task<IActionResult> Index(RegisterUserDto dto)
		{
			var validation = await _validator.ValidateAsync(dto);
			if (!validation.IsValid)
			{
				foreach (var error in validation.Errors)
				{
					ModelState.AddModelError(error.PropertyName, error.ErrorMessage);

				}
				return View(dto);
			}

			var result = await _userService.RegisterAsync(dto);
			if (!result.Succeeded)
			{
				foreach(var error in result.Errors)
				{
					ModelState.AddModelError(string.Empty, error.Description);
				}
				return View(dto);
			}

			return RedirectToAction("Index", "Home");
		}
	}
}
