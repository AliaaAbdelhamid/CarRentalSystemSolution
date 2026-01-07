using CarRentalSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CarRentalSystem.Models
{
	internal class Rental
	{
		public int RentalId { get; set; } // Primary Key
		public DateTime RentalDate { get; set; }
		public DateTime DueDate { get; set; }
		public DateTime? ReturnDate { get; set; }
		public RentalStatus Status { get; set; }

		public int CarId { get; set; }
		public Car Car { get; set; } = default!;

		public int CustomerId { get; set; }
		public Customer Customer { get; set; } = default!;

		public Fine? Fine { get; set; }
	}
}
