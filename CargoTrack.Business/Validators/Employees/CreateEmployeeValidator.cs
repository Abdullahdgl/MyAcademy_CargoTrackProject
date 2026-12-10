using CargoTrack.DTO.DTOs.EmployeeDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Employees
{
	public class CreateEmployeeValidator : AbstractValidator<CreateEmployeeDto>
	{
		public CreateEmployeeValidator()
		{
			RuleFor(x => x.Title).NotEmpty().WithMessage("Görev boş olamaz.");
			RuleFor(x => x.AppUserId).NotEmpty().WithMessage("Kişi seç.");
			RuleFor(x => x.BranchId).NotEmpty().WithMessage("Şube seç.");
		}
	}
}