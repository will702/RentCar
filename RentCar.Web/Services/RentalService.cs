using Microsoft.EntityFrameworkCore;
using RentCar.Web.Data;
using RentCar.Web.ViewModels;

namespace RentCar.Web.Services;

public class RentalService : IRentalService
{
    private readonly RentCarDbContext _context;
    private readonly ICarService _carService;

    public RentalService(RentCarDbContext context, ICarService carService)
    {
        _context = context;
        _carService = carService;
    }

    public async Task<bool> CreateRentalAsync(string customerId, string carId, DateTime pickupDate, DateTime returnDate)
    {
        // Verify car is still available
        var availableCars = await _carService.GetAvailableCarsAsync(pickupDate, returnDate);
        if (!availableCars.Any(c => c.CarId == carId))
        {
            return false; // Car is not available
        }

        var car = await _context.MsCars.FindAsync(carId);
        if (car == null)
        {
            return false;
        }

        var days = (returnDate - pickupDate).Days + 1;
        var totalPrice = car.PricePerDay * days;

        var rental = new Models.TrRental
        {
            RentalId = Guid.NewGuid().ToString(),
            FkCustomerId = customerId,
            FkCarId = carId,
            RentalDate = pickupDate,
            ReturnDate = returnDate,
            TotalPrice = totalPrice,
            PaymentStatus = false // Initially unpaid
        };

        _context.TrRentals.Add(rental);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<List<RentalHistoryViewModel>> GetRentalHistoryAsync(string customerId)
    {
        var rentals = await _context.TrRentals
            .Where(r => r.FkCustomerId == customerId)
            .Include(r => r.Car)
            .OrderByDescending(r => r.RentalDate)
            .ToListAsync();

        return rentals.Select(r => new RentalHistoryViewModel
        {
            RentalId = r.RentalId,
            RentalDate = r.RentalDate,
            ReturnDate = r.ReturnDate,
            CarName = $"{r.Car.Name} {r.Car.Year}",
            PricePerDay = r.Car.PricePerDay,
            TotalDays = (r.ReturnDate - r.RentalDate).Days + 1,
            TotalPrice = r.TotalPrice,
            PaymentStatus = r.PaymentStatus
        }).ToList();
    }
}

