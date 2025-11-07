using Travel_Booking_System.Models;
namespace Travel_Booking_System.Models.Interfaces
{
    public interface ITravelService
    {
        List<TravelPackage> GetAllPackages();
        TravelPackage GetPackageById(int id);
        bool CreateBooking(Booking booking);

    }
}
