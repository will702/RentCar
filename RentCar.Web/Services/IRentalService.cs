using RentCar.Web.ViewModels;

namespace RentCar.Web.Services;

public interface IRentalService
{
    Task<bool> CreateRentalAsync(string customerId, string carId, DateTime pickupDate, DateTime returnDate);
    Task<List<RentalHistoryViewModel>> GetRentalHistoryAsync(string customerId);
}

