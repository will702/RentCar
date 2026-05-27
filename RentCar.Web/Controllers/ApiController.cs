using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentCar.Web.Services;
using RentCar.Web.ViewModels;
using System.Security.Claims;

namespace RentCar.Web.Controllers;

[ApiController]
[Route("api")]
public class ApiController : ControllerBase
{
    private readonly ICarService _carService;
    private readonly IRentalService _rentalService;

    public ApiController(ICarService carService, IRentalService rentalService)
    {
        _carService = carService;
        _rentalService = rentalService;
    }

    [HttpGet("cars/available")]
    public async Task<IActionResult> GetAvailableCars(
        [FromQuery] DateTime pickupDate,
        [FromQuery] DateTime returnDate,
        [FromQuery] int? year = null,
        [FromQuery] string? sortBy = null)
    {
        try
        {
            if (pickupDate > returnDate)
            {
                return BadRequest(new { error = "Pickup date must be before return date" });
            }

            var cars = await _carService.GetAvailableCarsAsync(pickupDate, returnDate, year, sortBy);
            return Ok(cars);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }

    [HttpGet("rentals/history")]
    [Authorize]
    public async Task<IActionResult> GetRentalHistory()
    {
        try
        {
            var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(customerId))
            {
                return Unauthorized(new { error = "User not authenticated" });
            }

            var history = await _rentalService.GetRentalHistoryAsync(customerId);
            return Ok(history);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { error = "Internal server error", message = ex.Message });
        }
    }
}

