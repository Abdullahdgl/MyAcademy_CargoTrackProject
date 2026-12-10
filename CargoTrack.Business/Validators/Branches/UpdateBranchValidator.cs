using CargoTrack.DTO.DTOs.BranchDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.Branches
{
	public class UpdateBranchValidator : AbstractValidator<UpdateBranchDto>
	{
		public UpdateBranchValidator()
		{
			RuleFor(x => x.Id).NotEmpty();
			RuleFor(x => x.Name).NotEmpty().WithMessage("Şube adı boş olamaz.");
			RuleFor(x => x.CityId).NotEmpty().WithMessage("Şehir seç.");
		}
	}
}