using RentCar.Web.ViewModels;

namespace RentCar.Web.Services;

public interface ICarService
{
    Task<List<CarViewModel>> GetAvailableCarsAsync(DateTime pickupDate, DateTime returnDate, int? year = null, string? sortBy = null);
    Task<CarViewModel?> GetCarByIdAsync(string carId);
    Task<List<int>> GetAvailableYearsAsync();
}

