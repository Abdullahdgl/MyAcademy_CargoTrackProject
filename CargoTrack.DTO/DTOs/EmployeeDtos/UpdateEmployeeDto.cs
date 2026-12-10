using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DTO.DTOs.EmployeeDtos
{
	public class UpdateEmployeeDto
	{
		public Guid Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public Guid AppUserId { get; set; }
		public Guid BranchId { get; set; }
	}
}
