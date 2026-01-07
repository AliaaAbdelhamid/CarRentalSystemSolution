using CarRentalSystem.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CarRentalSystem.Models
{
	internal class Fine
	{
		public int FineId { get; set; } // Primary Key
		public decimal Amount { get; set; }
		public DateTime IssuedDate { get; set; }
		public DateTime? PaidDate { get; set; }
		public FineStatus Status { get; set; }

		public int RentalId { get; set; }
		public Rental Rental { get; set; } = default!;
	}
}
