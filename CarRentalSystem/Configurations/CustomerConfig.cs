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
	internal class CustomerConfig : IEntityTypeConfiguration<Customer>
	{
		public void Configure(EntityTypeBuilder<Customer> builder)
		{
			#region Properties Configuration

			builder.Property(C => C.Name)
					   .HasColumnType("varchar")
					   .HasMaxLength(50);

			builder.Property(C => C.RegistrationDate)
				   .HasDefaultValueSql("GETDATE()");


			builder.Property(X => X.Status)
				  .HasConversion<string>()
				  .HasMaxLength(9);

			builder.ToTable(TB =>
			{
				TB.HasCheckConstraint("ValidPhoneNumber", "PhoneNumber Like '01%' And PhoneNumber Not Like '%[^0-9]%' And LEN(PhoneNumber) = 11");
			});
			#endregion
		}
	}
}
