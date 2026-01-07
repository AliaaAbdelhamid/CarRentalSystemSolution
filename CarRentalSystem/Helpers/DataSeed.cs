using CarRentalSystem.DbContexts;
using CarRentalSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace CarRentalSystem.Helpers
{
	internal class DataSeed
	{
		public static bool SeedData(CarRentalDbContext dbContext)
		{
			try
			{
				dbContext.Database.Migrate();
				bool HasCategories = dbContext.Categories.Any();
				bool HasCars = dbContext.Cars.Any();
				bool HasCustomers = dbContext.Customers.Any();
				if (HasCustomers && HasCategories && HasCars) return false;

				if (!HasCategories)
				{
					string Data = File.ReadAllText("Files/Categories.json");
					var Categories = JsonSerializer.Deserialize<List<Category>>(Data);

					dbContext.Categories.AddRange(Categories);
				}
				dbContext.SaveChanges();

				if (!HasCars)
				{
					string Data = File.ReadAllText("Files/Cars.json");

					var Cars = JsonSerializer.Deserialize<List<Car>>(Data);

					dbContext.Cars.AddRange(Cars);
				}

				if (!HasCustomers)
				{
					string Data = File.ReadAllText("Files/Customers.json");
					var Options = new JsonSerializerOptions()
					{
						PropertyNameCaseInsensitive = true
					};
					Options.Converters.Add(new JsonStringEnumConverter());
					var Customers = JsonSerializer.Deserialize<List<Customer>>(Data, Options);

					dbContext.Customers.AddRange(Customers);
				}

				int RowsAffected = dbContext.SaveChanges();
				return RowsAffected > 0;

			}
			catch (Exception ex)
			{
				Console.WriteLine($"Seeding Failed : {ex}");
				return false;
			}
		}
	}
}
