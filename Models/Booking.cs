namespace Travel_Booking_System.Models
{
    public class Booking
    {
        public int BookingId { get; set; }
        public int PackageId { get; set; }
        public string? CustomerName  { get; set; }
        public string? CustomerEmail { get; set; }
        public int NumberOfTravelers { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime BookingDate { get; set; }
        public TravelPackage TravelPackage { get; set; }

    }
}
