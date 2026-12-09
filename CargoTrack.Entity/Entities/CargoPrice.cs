using CargoTrack.Entity.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities
{
	public class CargoPrice : BaseEntity
	{
		public double Desi { get; set; }
		public double ChargeableWeight { get; set; }
		public decimal ExtraServicePrice { get; set; }
		public decimal TotalPrice { get; set; }

		public Guid CargoId { get; set; }
		public virtual Cargo Cargo { get; set; } = null!;
	}
}
