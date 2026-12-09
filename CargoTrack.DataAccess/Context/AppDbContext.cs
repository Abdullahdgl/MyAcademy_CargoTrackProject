using CargoTrack.Entity.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CargoTrack.DataAccess.Context
{
	public class AppDbContext : IdentityDbContext<AppUser,AppRole,Guid>
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
		{

		}
			public DbSet<City> Cities { get; set; }
			public DbSet<Branch> Branches { get; set; }
			public DbSet<Address> Addresses { get; set; }
			public DbSet<TransferCenter> TransferCenters { get; set; }
			public DbSet<Employee> Employees { get; set; }
			public DbSet<Cargo> Cargos { get; set; }
			public DbSet<CargoMovement> CargoMovements { get; set; }
			public DbSet<Delivery> Deliveries { get; set; }
			public DbSet<DeliveryException> DeliveryExceptions { get; set; }
			public DbSet<CargoPrice> CargoPrices { get; set; }
			public DbSet<AuditLog> AuditLogs { get; set; }



		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			modelBuilder.Entity<Cargo>()
				.HasOne(c => c.Sender)
				.WithMany(u => u.SentCargos)
				.HasForeignKey(c => c.SenderId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Cargo>()
				.HasOne(c => c.Receiver)
				.WithMany(u => u.ReceivedCargos)
				.HasForeignKey(c => c.ReceiverId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Cargo>()
				.HasOne(c => c.SenderAddress)
				.WithMany()
				.HasForeignKey(c => c.SenderAddressId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Cargo>()
				.HasOne(c => c.ReceiverAddress)
				.WithMany()
				.HasForeignKey(c => c.ReceiverAddressId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Cargo>()
				.HasOne(c => c.OriginBranch)
				.WithMany(b => b.OriginCargos)
				.HasForeignKey(c => c.OriginBranchId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<Cargo>()
				.HasOne(c => c.DestinationBranch)
				.WithMany(b => b.DestinationCargos)
				.HasForeignKey(c => c.DestinationBranchId)
				.OnDelete(DeleteBehavior.Restrict);




			modelBuilder.Entity<CargoPrice>()
				.HasOne(p => p.Cargo)
				.WithOne(c => c.CargoPrice)
				.HasForeignKey<CargoPrice>(p => p.CargoId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<Employee>()
				.HasOne(e => e.AppUser)
				.WithOne(u => u.Employee)
				.HasForeignKey<Employee>(e => e.AppUserId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Employee>()
				.HasOne(e => e.Branch)
				.WithMany(u => u.Employees)
				.HasForeignKey(e => e.BranchId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<Address>()
				.HasOne(a => a.AppUser)
				.WithMany(u => u.Addresses)
				.HasForeignKey(a => a.AppUserId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Address>()
				.HasOne(a => a.City)
				.WithMany()
				.HasForeignKey(a => a.CityId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<Branch>()
				.HasOne(b => b.City)
				.WithMany()
				.HasForeignKey(b => b.CityId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<TransferCenter>()
				.HasOne(t => t.City)
				.WithMany()
				.HasForeignKey(t => t.CityId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<CargoMovement>()
				.HasOne(m => m.Cargo)
				.WithMany(c => c.Movements)
				.HasForeignKey(m => m.CargoId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<CargoMovement>()
				.HasOne(m => m.Branch)
				.WithMany()
				.HasForeignKey(m => m.BranchId)
				.OnDelete(DeleteBehavior.Restrict);
			modelBuilder.Entity<CargoMovement>()
				.HasOne(m => m.TransferCenter)
				.WithMany()
				.HasForeignKey(m => m.TransferCenterId)
				.OnDelete(DeleteBehavior.Restrict);
			modelBuilder.Entity<CargoMovement>()
				.HasOne(m => m.Employee)
				.WithMany()
				.HasForeignKey(m => m.EmployeeId)
				.OnDelete(DeleteBehavior.Restrict);


			modelBuilder.Entity<Delivery>()
			   .HasOne(d => d.Cargo)
			   .WithMany(c => c.Deliveries)
			   .HasForeignKey(d => d.CargoId)
			   .OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<Delivery>()
				.HasOne(d => d.Employee)
				.WithMany()
				.HasForeignKey(d => d.EmployeeId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<DeliveryException>()
				.HasOne(x => x.Cargo)
				.WithMany(c => c.DeliveryExceptions)
				.HasForeignKey(x => x.CargoId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<DeliveryException>()
				.HasOne(x => x.Delivery)
				.WithMany()
				.HasForeignKey(x => x.DeliveryId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<DeliveryException>()
				.HasOne(x => x.Employee)
				.WithMany()
				.HasForeignKey(x => x.EmployeeId)
				.OnDelete(DeleteBehavior.Restrict);

			modelBuilder.Entity<AuditLog>()
				.HasOne(a => a.AppUser)
				.WithMany(u => u.AuditLogs)
				.HasForeignKey(a => a.AppUserId)
				.OnDelete(DeleteBehavior.Restrict);







		}
	}
}
