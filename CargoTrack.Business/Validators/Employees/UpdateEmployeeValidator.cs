using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CargoTrack.DTO.DTOs.EmployeeDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Employees
{
	public class UpdateEmployeeValidator : AbstractValidator<UpdateEmployeeDto>
	{
		public UpdateEmployeeValidator()
		{
			RuleFor(x => x.Id).NotEmpty();
			RuleFor(x => x.Title).NotEmpty().WithMessage("Görev boş olamaz.");
			RuleFor(x => x.AppUserId).NotEmpty().WithMessage("Kişi seç.");
			RuleFor(x => x.BranchId).NotEmpty().WithMessage("Şube seç.");
		}
	}
}