using CargoTrack.DTO.DTOs.BranchDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Branches
{
	public class CreateBranchValidator : AbstractValidator<CreateBranchDto>
	{
		public CreateBranchValidator()
		{
			RuleFor(x => x.Name).NotEmpty().WithMessage("Şube adı boş olamaz.");
			RuleFor(x => x.CityId).NotEmpty().WithMessage("Şehir seç.");
		}
	}
}