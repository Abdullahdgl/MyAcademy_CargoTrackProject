using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DTO.DTOs.EmployeeDtos
{
	public class ResultEmployeeDto
	{
		public Guid Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string PersonName { get; set; } = string.Empty;
		public string BranchName { get; set; } = string.Empty;
	}
}
