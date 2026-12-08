using CargoTrack.DTO.DTOs.UserDtos;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Services.Users
{
	public interface IUserService
	{
		Task<IdentityResult> RegisterAsync(RegisterUserDto dto);
		Task<SignInResult> LoginAsync(LoginUserDto dto);
		Task LogoutAsync();
	}
}
