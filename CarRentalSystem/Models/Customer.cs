using CarRentalSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CarRentalSystem.Models
{
	internal class Customer
	{
		public int CustomerId { get; set; } // Primary Key
		public string Name { get; set; } = default!;
		public string PhoneNumber { get; set; } = default!;
		public DateTime RegistrationDate { get; set; }
		public CustomerStatus Status { get; set; }

		public ICollection<Rental> CarRentals { get; set; } = default!;
	}
}
