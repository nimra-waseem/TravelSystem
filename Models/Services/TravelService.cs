using Microsoft.Data.SqlClient;
using Travel_Booking_System.Models.Interfaces;
namespace Travel_Booking_System.Models.Services
{
    public class TravelService : ITravelService
    {
        public bool CreateBooking(Booking booking)
        {
            string str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=\"TravelBookingDB \";Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
            SqlConnection connection = new SqlConnection(str);
            connection.Open();
            string query = "Insert into Bookings(PackageId,CustomerName,CustomerEmail,NumberOfTravelers,TotalAmount,BookingDate) VALUES (@PI,@CN,@CE,@NT,@TA,@BD)";
            SqlCommand cmd = new SqlCommand(query, connection);
            // cmd.Parameters.AddWithValue("@BI", booking.BookingId);
            cmd.Parameters.AddWithValue("@PI", booking.PackageId);
            cmd.Parameters.AddWithValue("@CN", booking.CustomerName);
            cmd.Parameters.AddWithValue("@CE", booking.CustomerEmail);
            cmd.Parameters.AddWithValue("@NT", booking.NumberOfTravelers);
            cmd.Parameters.AddWithValue("@TA", booking.TotalAmount);
            cmd.Parameters.AddWithValue("@BD", booking.BookingDate);
            int rowsAffected = cmd.ExecuteNonQuery();
            return rowsAffected > 0;
        }

        public List<TravelPackage> GetAllPackages()
        {
            List<TravelPackage> packages = new List<TravelPackage>();
            string str = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=\"TravelBookingDB \";Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";
            SqlConnection connection = new SqlConnection(str);
            connection.Open();
            string query = "SELECT * FROM TravelPackages ";
            SqlCommand cmd = new SqlCommand(query, connection);
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                TravelPackage pkg = new TravelPackage
                {
                    PackageId = Convert.ToInt32(reader["PackageId"]),
                    PackageName = reader["PackageName"].ToString(),
                    Destination = reader["Destination"].ToString(),
                    Duration = Convert.ToInt32(reader["Duration"]),
                    Price = Convert.ToDecimal(reader["Price"]),
                    Available = Convert.ToInt32(reader["AvailableSeats"]),
                    DepartureDate = Convert.ToDateTime(reader["DepartureDate"])
                };

                packages.Add(pkg);
            }
            connection.Close();
            return packages;
        }

        public TravelPackage GetPackageById(int id)
        {
            TravelPackage package = null;
            string connStr = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=\"TravelBookingDB \";Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False";

            using (SqlConnection sqlConnection = new SqlConnection(connStr))
            {
                sqlConnection.Open();
                string query = "SELECT * FROM TravelPackages WHERE PackageId = @PI";
                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    sqlCommand.Parameters.AddWithValue("@PI", id);
                    using (SqlDataReader sqlDataReader = sqlCommand.ExecuteReader())
                    {
                        if (sqlDataReader.Read())
                        {
                            package = new TravelPackage();

                            package.PackageId = Convert.ToInt32(sqlDataReader["PackageId"]);
                            package.PackageName = sqlDataReader["PackageName"].ToString();
                            package.Destination = sqlDataReader["Destination"].ToString();
                            package.Duration = Convert.ToInt32(sqlDataReader["Duration"]);
                            package.Price = Convert.ToDecimal(sqlDataReader["Price"]);
                            package.DepartureDate = Convert.ToDateTime(sqlDataReader["DepartureDate"]);
                        }
                    }
                }
                return package;
            }
        }
    }
}
