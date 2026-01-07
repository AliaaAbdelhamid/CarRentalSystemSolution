using CarRentalSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.DbContexts
{
	internal class CarRentalDbContext : DbContext
	{
		protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
		{
			optionsBuilder.UseSqlServer("Server=.;Database=CarRentalDb;Trusted_Connection=True;TrustServerCertificate=true");
		}

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
		}
		public DbSet<Car> Cars { get; set; }
		public DbSet<Rental> Rentals { get; set; }
		public DbSet<Category> Categories { get; set; }
		public DbSet<Fine> Fines { get; set; }
		public DbSet<Customer> Customers { get; set; }
	}
}
