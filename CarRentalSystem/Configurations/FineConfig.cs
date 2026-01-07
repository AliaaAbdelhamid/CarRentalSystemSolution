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
	internal class FineConfig : IEntityTypeConfiguration<Fine>
	{
		public void Configure(EntityTypeBuilder<Fine> builder)
		{
			#region Properties Configuration
			builder.Property(f => f.Amount)
					  .HasPrecision(6, 2);

			builder.Property(f => f.IssuedDate)
				.HasDefaultValueSql("GETDATE()");

			builder.Property(f => f.Status)
				.HasConversion<string>(); // Store enum label 
			#endregion
		}
	}
}
