using CargoTrack.DTO.DTOs.UserDtos;
using CargoTrack.Entity.Entities;
using Mapster;
using Microsoft.AspNetCore.Identity;

namespace CargoTrack.Business.Services.Users
{
	public class UserService : IUserService
	{

		private readonly UserManager<AppUser> _userManager;
		private readonly SignInManager<AppUser> _signInManager;


		public UserService(UserManager<AppUser> userManager, SignInManager<AppUser> signInManager)
		{
			_userManager = userManager;
			_signInManager = signInManager;
		}

		public async Task<IdentityResult> RegisterAsync(RegisterUserDto dto)
		{
			var user = dto.Adapt<AppUser>();
			user.UserName = dto.Email; 

			var result = await _userManager.CreateAsync(user, dto.Password);
			if (result.Succeeded)
			{
				await _userManager.AddToRoleAsync(user, "User");
				await _signInManager.SignInAsync(user, isPersistent: false);
			}

			return result;
		}



		public async Task<SignInResult> LoginAsync(LoginUserDto dto)
		{
			return await _signInManager.PasswordSignInAsync(dto.Email, dto.Password, false, false);
		}

		public async Task LogoutAsync()
		{
			await _signInManager.SignOutAsync();
		}

		
	}
}
