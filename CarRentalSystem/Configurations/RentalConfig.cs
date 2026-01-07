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
	internal class RentalConfig : IEntityTypeConfiguration<Rental>
	{
		public void Configure(EntityTypeBuilder<Rental> builder)
		{
			#region Properties Configuration

			builder.Property(C => C.RentalDate)
				   .HasDefaultValueSql("GETDATE()");


			builder.Property(X => X.Status)
				  .HasConversion<string>()
				  .HasMaxLength(8);
			#endregion
		}
	}
}
