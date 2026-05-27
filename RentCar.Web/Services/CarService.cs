using Microsoft.EntityFrameworkCore;
using RentCar.Web.Data;
using RentCar.Web.ViewModels;

namespace RentCar.Web.Services;

public class CarService : ICarService
{
    private readonly RentCarDbContext _context;

    public CarService(RentCarDbContext context)
    {
        _context = context;
    }

    public async Task<List<CarViewModel>> GetAvailableCarsAsync(DateTime pickupDate, DateTime returnDate, int? year = null, string? sortBy = null)
    {
        // LINQ query to find available cars
        // A car is available if:
        // 1. Status is true (available)
        // 2. No overlapping rentals exist for the selected date range

        var query = _context.MsCars
            .Where(c => c.Status == true) // Only available cars
            .Where(c => !_context.TrRentals.Any(r =>
                r.FkCarId == c.CarId &&
                r.RentalDate <= returnDate &&
                r.ReturnDate >= pickupDate)) // No overlapping rentals
            .AsQueryable();

        // Filter by year if specified
        if (year.HasValue)
        {
            query = query.Where(c => c.Year == year.Value);
        }

        // Apply sorting
        query = sortBy switch
        {
            "price_asc" => query.OrderBy(c => c.PricePerDay),
            "price_desc" => query.OrderByDescending(c => c.PricePerDay),
            "year_desc" => query.OrderByDescending(c => c.Year),
            "year_asc" => query.OrderBy(c => c.Year),
            _ => query.OrderBy(c => c.PricePerDay) // Default: price ascending
        };

        var cars = await query
            .Include(c => c.CarImages)
            .ToListAsync();

        return cars.Select(c => new CarViewModel
        {
            CarId = c.CarId,
            Name = c.Name,
            Model = c.Model,
            Year = c.Year,
            Transmission = c.Transmission,
            NumberOfSeats = c.NumberOfCarSeats,
            PricePerDay = c.PricePerDay,
            ImageUrl = c.CarImages.FirstOrDefault()?.ImageLink,
            ImageUrls = c.CarImages.Select(img => img.ImageLink).ToList()
        }).ToList();
    }

    public async Task<CarViewModel?> GetCarByIdAsync(string carId)
    {
        var car = await _context.MsCars
            .Include(c => c.CarImages)
            .FirstOrDefaultAsync(c => c.CarId == carId);

        if (car == null)
        {
            return null;
        }

        return new CarViewModel
        {
            CarId = car.CarId,
            Name = car.Name,
            Model = car.Model,
            Year = car.Year,
            Transmission = car.Transmission,
            NumberOfSeats = car.NumberOfCarSeats,
            PricePerDay = car.PricePerDay,
            ImageUrl = car.CarImages.FirstOrDefault()?.ImageLink,
            ImageUrls = car.CarImages.Select(img => img.ImageLink).ToList()
        };
    }

    public async Task<List<int>> GetAvailableYearsAsync()
    {
        return await _context.MsCars
            .Where(c => c.Status == true)
            .Select(c => c.Year)
            .Distinct()
            .OrderByDescending(y => y)
            .ToListAsync();
    }
}

