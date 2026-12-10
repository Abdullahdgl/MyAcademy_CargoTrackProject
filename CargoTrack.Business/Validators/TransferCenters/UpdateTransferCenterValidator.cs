using CargoTrack.DTO.DTOs.TransferCenterDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.TransferCenters
{
	public class UpdateTransferCenterValidator : AbstractValidator<UpdateTransferCenterDto>
	{
		public UpdateTransferCenterValidator()
		{
			RuleFor(x => x.Id).NotEmpty();
			RuleFor(x => x.Name).NotEmpty().WithMessage("Transfer merkezi adı boş olamaz.");
			RuleFor(x => x.CityId).NotEmpty().WithMessage("Şehir seç.");
		}
	}
}