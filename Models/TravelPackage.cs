namespace Travel_Booking_System.Models
{
    public class TravelPackage
    {
        public int PackageId { get; set; }
        public string? PackageName { get; set; }
        public string? Destination { get; set; }
        public int Duration { get; set; }
        public decimal Price { get; set; }
        public int Available { get; set; }
        public DateTime DepartureDate { get; set; }
    }
}
