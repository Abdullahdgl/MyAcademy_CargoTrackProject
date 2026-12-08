using CargoTrack.DTO.DTOs.UserDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Validators.Users
{
	public class LoginUserValidator : AbstractValidator<LoginUserDto>
	{
		public LoginUserValidator()
		{
			RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Geçerli bir e-posta yaz.");
			RuleFor(x => x.Password).NotEmpty().WithMessage("Şifre boş olamaz.");
		}

	}
}
