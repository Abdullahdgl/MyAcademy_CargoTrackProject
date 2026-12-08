using CargoTrack.Entity.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities
{
	public class Employee : BaseEntity
	{
		public string Title { get; set; } = string.Empty;

		public Guid AppUserId { get; set; }
		public virtual AppUser AppUser { get; set; } = null!;

		public Guid BranchId { get; set; }
		public virtual Branch Branch { get; set; } = null!;
	}
}
