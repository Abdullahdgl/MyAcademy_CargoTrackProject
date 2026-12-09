using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities
{
	public class Cargo : BaseEntity
	{
		public string TrackCode { get; set; }= string.Empty;
		public CargoType CargoType { get; set; }
		public CargoStatus CargoStatus { get; set; }
		public double Weight { get; set; }
		public double Width { get; set; }
		public double Length { get; set; }
		public double Height { get; set; }
		public DateTime ShipmentDate { get; set; }
		public DateTime EstimatedDeliveryDate { get; set; }

		public Guid SenderId { get; set; }
		public virtual AppUser Sender { get; set; } = null!;

		public Guid ReceiverId { get; set; }
		public virtual AppUser Receiver { get; set; } = null!;

		public Guid SenderAddressId { get; set; }
		public virtual Address	SenderAddress { get; set; }= null!;

		public Guid ReceiverAddressId { get; set; }
		public virtual Address ReceiverAddress { get; set; } = null!;

		public Guid OriginBranchId { get; set; }
		public virtual Branch OriginBranch { get; set; } = null!;


		public Guid DestinationBranchId { get; set; }
		public virtual Branch DestinationBranch { get; set; } = null!;
		public virtual ICollection<CargoMovement> Movements { get; set; } = new List<CargoMovement>();
		public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

		public virtual ICollection<DeliveryException> DeliveryExceptions { get; set; } = new List<DeliveryException>();
		public virtual CargoPrice? CargoPrice { get; set; }


	}
}
