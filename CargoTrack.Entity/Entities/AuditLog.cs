using CargoTrack.Entity.Entities.Common;
using CargoTrack.Entity.Entities.Enums;

namespace CargoTrack.Entity.Entities
{
	public class AuditLog : BaseEntity
	{
		public AuditAction Action { get; set; }
		public string EntityName { get; set; } = string.Empty;
		public Guid EntityId { get; set; }
		public string OldValue { get; set; } = string.Empty;
		public string NewValue { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;

		public Guid AppUserId { get; set; }
		public virtual AppUser AppUser { get; set; } = null!;

	}
}
