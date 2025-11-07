using Microsoft.AspNetCore.Mvc;
using Travel_Booking_System.Models;
using Travel_Booking_System.Models.Interfaces;
using Travel_Booking_System.Models.Services;

namespace Travel_Booking_System.Controllers
{
    public class TravelController : Controller
    {

        private readonly ITravelService _travelService;

        public TravelController(ITravelService travelService)
        {
            _travelService = travelService;
        }

        public ITravelService Get_travelService()
        {
            return _travelService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            List<TravelPackage> packages = _travelService.GetAllPackages();
            return View(packages);
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            TravelPackage package = _travelService.GetPackageById(id);
            ViewBag.PackageId = package.PackageId;
            ViewBag.PackageName = package.PackageName;
            ViewBag.Destination = package.Destination;
            ViewBag.Duration = package.Duration;
            ViewBag.Price = package.Price;
            ViewBag.AvailableSeats = package.Available;
            ViewBag.DepartureDate = package.DepartureDate.ToShortDateString();
            return View();

        }
        [HttpGet]
        public IActionResult Book(int id)
        {
            var package = _travelService.GetPackageById(id); // Get one package
            if (package == null)
            {
                return NotFound();
            }

            return View(package); // ✅ Sends a single TravelPackage to Book.cshtml
        }

        [HttpPost]
        public IActionResult Book(Booking booking)
        {
            var package = _travelService.GetPackageById(booking.PackageId);
            if (package == null)
                return NotFound();

            booking.TotalAmount = package.Price * booking.NumberOfTravelers;
            booking.BookingDate = DateTime.Now;
            booking.TravelPackage = package;
            bool success = _travelService.CreateBooking(booking);

            if (success)
                return View("Success",booking);
            else
                return View("Error");
        }

    }

}
