using CargoTrack.DTO.DTOs.CityDtos;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Business.Validators.Cities
{
	public class UpdateCityValidator:AbstractValidator<UpdateCityDto>
	{
		public UpdateCityValidator()
		{
			RuleFor(x=>x.Id).NotEmpty();
			RuleFor(x => x.Name).NotEmpty().WithMessage("Şehir Adı Boş Olamaz.");
		}
	}
}
