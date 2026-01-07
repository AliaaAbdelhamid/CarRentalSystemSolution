using CarRentalSystem.DbContexts;
using CarRentalSystem.Models;
using CarRentalSystem.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem.Helpers
{
	internal static class RentalSystemManagement
	{
		public static bool RentCar(int CustomerId, int CarId, int RentDays, CarRentalDbContext dbContext)
		{
			try
			{
				// Customer Exist , Customer Status = Active 
				var customer = dbContext.Customers.Find(CustomerId);
				if (customer is null || customer.Status == CustomerStatus.Suspended) return false;

				// Car Exists , Available Cars 
				var car = dbContext.Cars.Find(CarId);
				if (car is null || car.AvailableCars == 0) return false;

				// Create Rental 
				var Rental = new Rental()
				{
					Customer = customer,
					Car = car,
					RentalDate = DateTime.Now,
					DueDate = DateTime.Now.AddDays(RentDays)
				};

				dbContext.Rentals.Add(Rental);

				// Car Available  -1
				car.AvailableCars -= 1;
				dbContext.SaveChanges();
				return true;

			}
			catch
			{
				return false;
			}
		}

		public static bool ReturnCar(int customerId, int carId, CarRentalDbContext dbContext)
		{
			var customerRental = dbContext.Rentals.Include(X => X.Customer)
											  .Include(X => X.Car)
											  .FirstOrDefault(X => X.CustomerId == customerId && X.CarId == carId && X.ReturnDate == null);

			// Check customerRental
			if (customerRental is null) return false;

			// Set Return Date Of Rental 
			customerRental.ReturnDate = DateTime.Now;

			// Return Car [Available +1]
			customerRental.Car.AvailableCars += 1;

			// Calculate Fines If Needed 
			if (customerRental.ReturnDate.Value.Date > customerRental.DueDate.Date)
			{
				var OverDueDays = (customerRental.ReturnDate.Value - customerRental.DueDate.Date).Days;
				decimal dailyFine = 0.1M * customerRental.Car.DailyRate;
				var Fine = new Fine()
				{
					Amount = dailyFine * OverDueDays,
					Rental = customerRental
				};

				dbContext.Fines.Add(Fine);
				customerRental.Status = RentalStatus.Overdue;
				customerRental.Customer.Status = CustomerStatus.Suspended;
			}
			else
			{
				customerRental.Status = RentalStatus.Returned;
			}

			dbContext.SaveChanges();
			return true;
		}

	}
}
