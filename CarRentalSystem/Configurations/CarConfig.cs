using CarRentalSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.Configurations
{
	internal class CarConfig : IEntityTypeConfiguration<Car>
	{
		public void Configure(EntityTypeBuilder<Car> builder)
		{
			#region Properties Configurations
			builder.Property(C => C.Brand)
					   .HasColumnType("varchar")
					   .HasMaxLength(30);

			builder.Property(C => C.DailyRate)
				.HasPrecision(6, 2);

			builder.ToTable(Tb =>
			{
				Tb.HasCheckConstraint("CK_Car_Year", $"Year Between 2000 And YEAR(GETDATE())");
				Tb.HasCheckConstraint("CK_Car_AvailableCars", "AvailableCars <= TotalCars");
			});
			#endregion
		}
	}
}
