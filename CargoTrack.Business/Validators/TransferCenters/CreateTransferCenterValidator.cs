using CargoTrack.DTO.DTOs.TransferCenterDtos;
using FluentValidation;

namespace CargoTrack.Business.Validators.TransferCenters
{
	public class CreateTransferCenterValidator : AbstractValidator<CreateTransferCenterDto>
	{
		public CreateTransferCenterValidator()
		{
			RuleFor(x => x.Name).NotEmpty().WithMessage("Transfer merkezi adı boş olamaz.");
			RuleFor(x => x.CityId).NotEmpty().WithMessage("Şehir seç.");
		}
	}
}