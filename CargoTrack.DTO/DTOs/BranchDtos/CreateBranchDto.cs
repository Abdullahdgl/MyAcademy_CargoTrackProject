namespace CargoTrack.DTO.DTOs.BranchDtos
{
	public class CreateBranchDto
	{
		public string Name { get; set; } = string.Empty;
		public Guid CityId { get; set; }
	}
}