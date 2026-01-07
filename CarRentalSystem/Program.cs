using CarRentalSystem.DbContexts;
using CarRentalSystem.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem
{
	internal class Program
	{
		static void Main(string[] args)
		{
			using CarRentalDbContext dbContext = new CarRentalDbContext();

			#region Data Seeding 

			//DataSeed.SeedData(dbContext);

			#endregion


			#region Data Manipulation

			#region Q01 Retrieve car brand, model, and category title for cars with a daily rate greater than 500.

			//var expensiveCars = dbContext.Cars
			//	.Where(c => c.DailyRate > 500)
			//	.Select(c => new
			//	{
			//		CarBrand = c.Brand,
			//		CategoryTitle = c.Category.Title
			//	}).ToList();

			//foreach (var item in expensiveCars)
			//	Console.WriteLine(item.CarBrand);
			#endregion


			#region Q02 Retrieve all customers and their rentals if they exist.

			//var Customers = dbContext.Customers.Include(X => X.CarRentals);

			//foreach (var customer in Customers)
			//{
			//	Console.WriteLine(customer.Name);
			//	foreach (var carRental in customer.CarRentals)
			//	{
			//		Console.WriteLine(carRental.CarId);
			//		Console.WriteLine(carRental.DueDate);
			//		Console.WriteLine(carRental.ReturnDate);
			//	}
			//}

			#endregion


			#region Q03 A customer with Id = 1 rents the car with Id = 2 for 7 days.

			//int customerId = 1;
			//int carId = 2;
			//int RentDays = 7;
			//var Result = RentalSystemManagement.RentCar(1, 2, 7, dbContext);
			//if (Result)
			//	Console.WriteLine($"Customer With Id {customerId} Successfully Rent Car With Id {carId} For {RentDays} Days");
			//else
			//	Console.WriteLine("Rent Failed , Check Customer State , Car Availability");

			#endregion


			#region Q04 After 10 days, the customer returns the car (fine applied).

			//int customerId = 1;
			//int carId = 2;
			//var Result = RentalSystemManagement.ReturnCar(customerId, carId, dbContext);
			//if (Result)
			//	Console.WriteLine("Car Returned Successfully");
			//else
			//	Console.WriteLine(" Return Failed");

			#endregion

			#endregion
		}
	}
}
