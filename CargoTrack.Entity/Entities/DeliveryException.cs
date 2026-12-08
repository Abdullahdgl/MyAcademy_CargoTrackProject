using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities
{
	public class DeliveryException : BaseEntity
	{
		public DeliveryFailReason Reason { get; set; }
		public string Description { get; set; } = string.Empty;
		public DateTime ExceptionDate { get; set; }

		public Guid CargoId { get; set; }
		public virtual Cargo Cargo { get; set; } = null!;

		public Guid DeliveryId { get; set; }
		public virtual Delivery Delivery { get; set; } = null!;

		public Guid EmployeeId { get; set; }
		public virtual Employee Employee { get; set; } = null!;


	}
}
