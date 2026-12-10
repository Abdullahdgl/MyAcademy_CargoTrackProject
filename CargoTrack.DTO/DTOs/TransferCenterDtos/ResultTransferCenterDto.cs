using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DTO.DTOs.TransferCenterDtos
{
	public class ResultTransferCenterDto
	{
		public Guid Id { get; set; }
		public string Name { get; set; } = string.Empty;
		public string CityName { get; set; } = string.Empty;
	}
}
