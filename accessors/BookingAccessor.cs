using Microsoft.Data.SqlClient;

using SkyFlow.helpers;
using SkyFlow.interfaces;
using SkyFlow.models;

namespace SkyFlow.accessors
{

    // booking accessor class, implements IBookingAccessor interface
    public class BookingAccessor : IBookingAccessor
    {

        // convert sql buffer to booking object
        private static Booking ConvertBooking(SqlDataReader reader)
        {

            // create new booking object and populate it with data from the sql buffer
            Booking newBooking = new Booking
            {
                BookingID = (int) reader["BookingID"],
                FlightID = (int) reader["FlightID"],
                PassengerID = (int) reader["PassengerID"],
                SeatNumber = reader["SeatNumber"].ToString()!,
                BookingDate = reader["BookingDate"] as DateTime? ?? DateTime.MinValue,
                CheckInTime = reader["CheckInTime"] as DateTime? ?? DateTime.MinValue,
                BoardingTime = reader["BoardingTime"] as DateTime? ?? DateTime.MinValue,
                PassengerName = reader["PassengerName"].ToString()!,
                PassportNumber = reader["PassportNumber"].ToString()!,
                FlightNumber = reader["FlightNumber"].ToString()!
            };

            // call public setter methods
            newBooking.SetBookingStatus(reader["BookingStatus"].ToString()!);

            return newBooking;
        }

        // the following removes the issue of interface implementation, the assignment did not specify the need for these methods
        public Booking? GetByID(int bookingID) => throw new NotImplementedException();
        public IEnumerable<Booking> GetAll() => throw new NotImplementedException();
        public bool Insert(Booking item) => throw new NotImplementedException();
        public bool Update(Booking item) => throw new NotImplementedException();
        public bool Delete(Booking item) => throw new NotImplementedException();

        // get bookings by flight id, returns list of bookings for a given flight id
        public IEnumerable<Booking> GetByFlight(int flightID)
        {

            // sql query to get bookings by flight id, joins with passenger and flight tables to get passenger name and flight number
            const string query = "Select b.BookingID, b.FlightID, b.PassengerID, b.SeatNumber, b.BookingStatus, b.BookingDate, b.CheckInTime, b.BoardingTime, u.FirstName + ' ' + u.LastName As PassengerName, p.PassportNumber, f.FlightNumber From Booking b Join Passenger p on b.PassengerID = p.PassengerID Join Users u on p.UserID = u.UserID Join Flights f on b.FlightID = f.FlightID Where b.FlightID = @FlightID";

            // create list to hold bookings
            List<Booking> bookings = new List<Booking>();

            try
            {

                // create sql connection and command
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // create sql command, add parameter, run query
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@FlightID", flightID);
                using var reader = run.ExecuteReader();

                // read sql buffer and convert to booking objects, add to list
                while (reader.Read()) bookings.Add(ConvertBooking(reader));

            }
            catch (SqlException e)
            {
                // log error message to console
                Console.WriteLine($"Database could not fetch bookings: {e.Message}");
            }

            return bookings;

        }

        // find passenger by ID or passport number, returns booking object if found, null if not found
        public Booking? FindPassenger(string search, int flightID)
        {

            // sql query to find passenger by ID or passport number, joins with passenger and flight tables to get passenger name and flight number
            const string query = "Select b.BookingID, b.FlightID, b.PassengerID, b.SeatNumber, b.BookingStatus, b.BookingDate, b.CheckInTime, b.BoardingTime, u.FirstName + ' ' + u.LastName As PassengerName, p.PassportNumber, f.FlightNumber From Booking b Join Passenger p on b.PassengerID = p.PassengerID Join Users u on p.UserID = u.UserID Join Flights f on b.FlightID = f.FlightID Where (CAST(p.PassengerID AS NVARCHAR) = @Search OR p.PassportNumber = @Search) AND b.FlightID = @FlightID";

            try
            {

                // create sql connection and open connection
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // create sql command, add parameters, run query
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@Search", search.Trim());
                run.Parameters.AddWithValue("@FlightID", flightID);
                using var reader = run.ExecuteReader();

                // read sql buffer and convert to booking object, return booking object if found
                if (reader.Read()) return ConvertBooking(reader);

                // return null if not found
                return null;

            }
            catch (SqlException e)
            {

                // log error message to console
                Console.WriteLine($"Database could not fetch passenger: {e.Message}");
                return null;

            }

        }

        // update booking status, check-in time, and boarding time, returns true if update was successful, false if update failed
        public bool UpdateBookingStatus(int bookingID, string newStatus, DateTime checkInTime, DateTime boardingTime)
        {

            // sql query to update booking status, check-in time, and boarding time, uses booking ID to identify which booking to update
            const string query = "Update Booking Set BookingStatus = @BookingStatus, CheckInTime = @CheckInTime, BoardingTime = @BoardingTime Where BookingID = @BookingID";

            try
            {

                // get connection to database and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // create sql command, add parameters, run query
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@BookingStatus", newStatus);
                run.Parameters.AddWithValue("@CheckInTime", checkInTime == DateTime.MinValue ? DBNull.Value : (object) checkInTime);
                run.Parameters.AddWithValue("@BoardingTime", boardingTime == DateTime.MinValue ? DBNull.Value : (object) boardingTime);
                run.Parameters.AddWithValue("@BookingID", bookingID);
                run.ExecuteNonQuery();

                return true;

            }
            catch (SqlException e)
            {

                // log error message to console
                Console.WriteLine($"Database could not update booking status: {e.Message}");
                return false;

            }

        }

    }

}
