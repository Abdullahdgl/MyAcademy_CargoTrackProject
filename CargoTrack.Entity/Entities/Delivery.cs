using CargoTrack.Entity.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities
{
	public class Delivery : BaseEntity
	{
		public string DeliveryCode { get; set; } = string.Empty;
		public string ReceiverName { get; set; }= string.Empty;
		public DateTime? DeliveredAt { get; set; }

		public Guid CargoId { get; set; }
		public virtual Cargo Cargo { get; set; } = null!;

		public Guid EmployeeId { get; set; }
		public virtual Employee Employee { get; set; } = null!;

	}
}
