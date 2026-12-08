using CargoTrack.Entity.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities
{
	public class Address : BaseEntity
	{
		public string Title { get; set; } = string.Empty;
		public string AddressLine { get; set; } = string.Empty;
		public string District { get; set; } = string.Empty;

		public Guid CityId { get; set; }
		public virtual City City { get; set; } = null!;

		public Guid AppUserId { get; set; }
		public virtual AppUser AppUser { get; set; } = null!;
	}
}
