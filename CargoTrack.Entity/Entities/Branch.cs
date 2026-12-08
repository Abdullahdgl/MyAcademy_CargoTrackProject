using CargoTrack.Entity.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities
{
	public class Branch : BaseEntity
	{
		public string Name { get; set; } =string.Empty;
		public Guid CityId { get; set; }
		

		//Navigation Prooerties
		public virtual City City { get; set; } = null!;
		public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();

		public virtual ICollection<Cargo> OriginCargos { get; set; } = new List<Cargo>();
		public virtual ICollection<Cargo> DestinationCargos { get; set; } = new List<Cargo>();


	}
}
