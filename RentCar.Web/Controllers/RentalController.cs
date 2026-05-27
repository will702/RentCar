using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RentCar.Web.Services;
using RentCar.Web.ViewModels;
using System.Security.Claims;

namespace RentCar.Web.Controllers;

[Authorize]
public class RentalController : Controller
{
    private readonly ICarService _carService;
    private readonly IRentalService _rentalService;

    public RentalController(ICarService carService, IRentalService rentalService)
    {
        _carService = carService;
        _rentalService = rentalService;
    }

    [HttpGet]
    public async Task<IActionResult> SewaMobil(string carId, DateTime? pickupDate, DateTime? returnDate)
    {
        if (string.IsNullOrEmpty(carId))
        {
            return RedirectToAction("Index", "Home");
        }

        var car = await _carService.GetCarByIdAsync(carId);
        if (car == null)
        {
            return NotFound();
        }

        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var customerName = User.FindFirstValue(ClaimTypes.Name);
        var customerEmail = User.FindFirstValue(ClaimTypes.Email);

        ViewBag.Car = car;
        ViewBag.CustomerName = customerName;
        ViewBag.CustomerEmail = customerEmail;
        ViewBag.PickupDate = pickupDate ?? DateTime.Today;
        ViewBag.ReturnDate = returnDate ?? DateTime.Today.AddDays(3);

        var days = (ViewBag.ReturnDate - ViewBag.PickupDate).Days + 1;
        ViewBag.TotalPrice = car.PricePerDay * days;

        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SewaMobil(string carId, DateTime pickupDate, DateTime returnDate)
    {
        if (pickupDate > returnDate)
        {
            TempData["ErrorMessage"] = "Tanggal pickup harus sebelum tanggal return";
            return RedirectToAction("SewaMobil", new { carId, pickupDate, returnDate });
        }

        if (pickupDate < DateTime.Today)
        {
            TempData["ErrorMessage"] = "Tanggal pickup tidak boleh di masa lalu";
            return RedirectToAction("SewaMobil", new { carId, pickupDate, returnDate });
        }

        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(customerId))
        {
            return RedirectToAction("Login", "Auth", new { returnUrl = Url.Action("SewaMobil", new { carId, pickupDate, returnDate }) });
        }

        var success = await _rentalService.CreateRentalAsync(customerId, carId, pickupDate, returnDate);
        if (!success)
        {
            TempData["ErrorMessage"] = "Mobil tidak tersedia untuk periode yang dipilih";
            return RedirectToAction("SewaMobil", new { carId, pickupDate, returnDate });
        }

        TempData["SuccessMessage"] = "Penyewaan berhasil!";
        return RedirectToAction("History");
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        var customerId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(customerId))
        {
            return RedirectToAction("Login", "Auth");
        }

        var history = await _rentalService.GetRentalHistoryAsync(customerId);
        return View(history);
    }
}

