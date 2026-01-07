using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.Models
{
	internal class Category
	{
		public int CategoryId { get; set; } // Primary Key
		public string Title { get; set; } = default!;
		public string Description { get; set; } = default!;
		public ICollection<Car> Cars { get; set; } = default!;
	}
}
