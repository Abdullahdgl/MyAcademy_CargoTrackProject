using CargoTrack.DTO.DTOs.UserDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Validators.Users
{
	public class RegisterUserValidator : AbstractValidator<RegisterUserDto>
	{
		public RegisterUserValidator()
		{
			RuleFor(x => x.FirstName).NotEmpty().WithMessage("Ad boş olamaz.");
			RuleFor(x => x.LastName).NotEmpty().WithMessage("Soyad boş olamaz.");
			RuleFor(x => x.Email).NotEmpty().EmailAddress().WithMessage("Geçerli bir mail adresi yaz");
			RuleFor(x => x.Password).NotEmpty().MinimumLength(6).WithMessage("Şifre en az 6 karakter olsun.");
			RuleFor(x => x.ConfirmPassword).Equal(x => x.Password).WithMessage("Şifreler aynı olmalıdır.");

		}

	}
}
