using Microsoft.AspNetCore.Mvc;
using RentCar.Web.Services;
using RentCar.Web.ViewModels;
using System.Security.Claims;

namespace RentCar.Web.Controllers;

public class HomeController : Controller
{
    private readonly ICarService _carService;
    private readonly ILogger<HomeController> _logger;

    public HomeController(ICarService carService, ILogger<HomeController> logger)
    {
        _carService = carService;
        _logger = logger;
    }

    public async Task<IActionResult> Index(CarSearchViewModel? model)
    {
        var viewModel = model ?? new CarSearchViewModel();
        var years = await _carService.GetAvailableYearsAsync();
        ViewBag.Years = years;

        // If dates are provided, search for cars
        if (viewModel.PickupDate.HasValue && viewModel.ReturnDate.HasValue)
        {
            if (viewModel.PickupDate.Value > viewModel.ReturnDate.Value)
            {
                ModelState.AddModelError("", "Tanggal pickup harus sebelum tanggal return");
            }
            else if (viewModel.PickupDate.Value < DateTime.Today)
            {
                ModelState.AddModelError("", "Tanggal pickup tidak boleh di masa lalu");
            }
            else
            {
                var cars = await _carService.GetAvailableCarsAsync(
                    viewModel.PickupDate.Value,
                    viewModel.ReturnDate.Value,
                    viewModel.Year,
                    viewModel.SortBy);

                ViewBag.Cars = cars;
                ViewBag.PickupDate = viewModel.PickupDate.Value;
                ViewBag.ReturnDate = viewModel.ReturnDate.Value;
            }
        }

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> Search(CarSearchViewModel model)
    {
        var years = await _carService.GetAvailableYearsAsync();
        ViewBag.Years = years;

        if (!ModelState.IsValid)
        {
            return View("Index", model);
        }

        if (!model.PickupDate.HasValue || !model.ReturnDate.HasValue)
        {
            ModelState.AddModelError("", "Tanggal pickup dan return harus diisi");
            return View("Index", model);
        }

        if (model.PickupDate.Value > model.ReturnDate.Value)
        {
            ModelState.AddModelError("", "Tanggal pickup harus sebelum tanggal return");
            return View("Index", model);
        }

        if (model.PickupDate.Value < DateTime.Today)
        {
            ModelState.AddModelError("", "Tanggal pickup tidak boleh di masa lalu");
            return View("Index", model);
        }

        var cars = await _carService.GetAvailableCarsAsync(
            model.PickupDate.Value,
            model.ReturnDate.Value,
            model.Year,
            model.SortBy);

        ViewBag.Cars = cars;
        ViewBag.PickupDate = model.PickupDate.Value;
        ViewBag.ReturnDate = model.ReturnDate.Value;

        return View("Index", model);
    }

    public IActionResult Contact()
    {
        return View();
    }
}
