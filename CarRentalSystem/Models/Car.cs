using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.Models
{
	internal class Car
	{
		public int CarId { get; set; } // Primary Key
		public string Brand { get; set; } = default!;
		public int Year { get; set; }
		public decimal DailyRate { get; set; }
		public int AvailableCars { get; set; }
		public int TotalCars { get; set; }

		public int CategoryId { get; set; }
		public Category Category { get; set; } = default!;


		public ICollection<Rental> Rentals { get; set; } = default!;
	}
}
