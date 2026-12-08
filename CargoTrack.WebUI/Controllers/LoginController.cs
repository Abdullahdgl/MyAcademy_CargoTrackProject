using CargoTrack.Business.Services.Users;
using CargoTrack.DTO.DTOs.UserDtos;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CargoTrack.WebUI.Controllers
{
	public class LoginController : Controller
	{
		private readonly IUserService _userService;
		private readonly IValidator<LoginUserDto> _validator;

		public LoginController(IUserService userService, IValidator<LoginUserDto> validator)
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
		public async Task<IActionResult> Index(LoginUserDto dto)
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
			var result = await _userService.LoginAsync(dto);
			if (!result.Succeeded)
			{
				ModelState.AddModelError(string.Empty, "EMail veya Şifre hatalıdır.");
				return View(dto);
			}
			return RedirectToAction("Index", "Home");
		}
		[HttpGet]
		public async Task<IActionResult> Logout()
		{
			await _userService.LogoutAsync();
			return RedirectToAction("Index", "Home");
		}
	}
}
