using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.Entity.Entities
{
	public class AppUser:IdentityUser<Guid>
	{
		public string FirstName { get; set; } = string.Empty;
		public string LastName { get; set; } = string.Empty ;
		public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();
		public virtual ICollection<Cargo> SentCargos { get; set; } = new List<Cargo>();
		public virtual ICollection<Cargo> ReceivedCargos { get; set; } = new List<Cargo>();
		public virtual Employee? Employee { get; set; }
		public virtual ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();

	}
}
