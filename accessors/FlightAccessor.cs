using Microsoft.Data.SqlClient;

using SkyFlow.helpers;
using SkyFlow.interfaces;
using SkyFlow.models;

namespace SkyFlow.accessors
{
    public class FlightAccessor : IFlightAccessor
    {

        // convert sql buffer to flight object
        private static Flight ConvertFlight(SqlDataReader reader)
        {

            // found that adding ! fixes possible null references
            // create new flight object with data from sql buffer
            Flight newFlight = new Flight
            {
                FlightID = (int)reader["FlightID"],
                FlightNumber = reader["FlightNumber"].ToString()!,
                Origin = reader["Origin"].ToString()!,
                Destination = reader["Destination"].ToString()!,
                DepartureTime = reader["DepartureTime"] as DateTime? ?? DateTime.MinValue,
                ArrivalTime = reader["ArrivalTime"] as DateTime? ?? DateTime.MinValue,
                Capacity = (int)reader["Capacity"],
                GateAgentID = reader["GateAgentID"] as int? ?? 0
            };

            // call public settor methods
            newFlight.SetStatus(reader["Status"].ToString()!);
            newFlight.SetCurrentOccupancy((int)reader["CurrentOccupancy"]);

            // return object
            return newFlight;
        }

        // the following removes the issue of interface implementation, the assignment did not specify the need for these methods
        public bool Update(Flight item) => throw new NotImplementedException();
        public bool Delete(Flight item) => throw new NotImplementedException();
        

        // get all flights from database and return as list of flight objects ordered by departure time
        public IEnumerable<Flight> GetAll()
        {

            // selects all flights from database and orders them by departure time
            const string query = "Select FlightID, FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, CurrentOccupancy, GateAgentID from Flights Order By DepartureTime";

            // create new list to hold flight objects
            List<Flight> flights = new List<Flight>();

            try
            {

                // get connection to database and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // execute query and get sql buffer
                using var run = new SqlCommand(query, connection);
                using var reader = run.ExecuteReader();

                // loop through sql buffer and convert each row to flight object and add to list
                while (reader.Read()) flights.Add(ConvertFlight(reader));

            }
            catch (SqlException e)
            {
                // log error message to console
                Console.WriteLine($"Database could not fetch all flights: {e.Message}");
            }

            return flights;

        }

        // get all flights with given status from database and return as list of flight objects ordered by departure time
        public IEnumerable<Flight> GetByStatus(string status)
        {

            // selects all flights with given status from database and orders them by departure time
            const string query = "Select FlightID, FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, CurrentOccupancy, GateAgentID from Flights Where Status = @Status Order By DepartureTime";

            // create new list to hold flight objects
            List<Flight> flights = new List<Flight>();

            try
            {

                // get connection to database and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // execute query with parameter and get sql buffer
                using var run = new SqlCommand(query, connection);
                // add parameter to query
                run.Parameters.AddWithValue("@Status", status);
                using var reader = run.ExecuteReader();

                // loop through sql buffer and convert each row to flight object and add to list
                while (reader.Read()) flights.Add(ConvertFlight(reader));

            }
            catch (SqlException e)
            {
                // log error message to console
                Console.WriteLine($"Database could not fetch flights by status: {e.Message}");
            }

            return flights;

        }

        public Flight? GetByID(int ID)
        {

            // selects flight with given ID from database
            const string query = "Select FlightID, FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, CurrentOccupancy, GateAgentID from Flights Where FlightID = @FlightID";

            try
            {

                // get connection to database and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // execute query with parameter and get sql buffer
                using var run = new SqlCommand(query, connection);
                // add parameter to query
                run.Parameters.AddWithValue("@FlightID", ID);
                using var reader = run.ExecuteReader();

                // check if flight exists and convert row to flight object
                if (reader.Read()) return ConvertFlight(reader);

                // return no found flight
                return null;

            }
            catch
            {
                // return no found flight
                return null;
            }

        }

        // inserts new flight into database
        public bool Insert(Flight flight)
        {
            // inserts new flight into database
            const string query = "Insert Into Flights (FlightNumber, Origin, Destination, DepartureTime, ArrivalTime, Capacity, Status, CurrentOccupancy, GateAgentID) Values (@FlightNumber, @Origin, @Destination, @DepartureTime, @ArrivalTime, @Capacity, @Status, @CurrentOccupancy, @GateAgentID)";

            try
            {

                // get connection to database and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // execute query with parameters
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@FlightNumber", flight.FlightNumber);
                run.Parameters.AddWithValue("@Origin", flight.Origin);
                run.Parameters.AddWithValue("@Destination", flight.Destination);
                run.Parameters.AddWithValue("@DepartureTime", flight.DepartureTime == DateTime.MinValue ? DBNull.Value : (object) flight.DepartureTime);
                run.Parameters.AddWithValue("@ArrivalTime", flight.ArrivalTime == DateTime.MinValue ? DBNull.Value : (object) flight.ArrivalTime);
                run.Parameters.AddWithValue("@Capacity", flight.Capacity);
                run.Parameters.AddWithValue("@Status", flight.Status);
                run.Parameters.AddWithValue("@CurrentOccupancy", flight.CurrentPassengerCount);
                run.Parameters.AddWithValue("@GateAgentID", flight.GateAgentID == 0 ? DBNull.Value : (object)flight.GateAgentID);
                run.ExecuteNonQuery();

                // return success
                return true;

            }
            catch (SqlException e)
            {

                // log error message to console - return failure
                Console.WriteLine($"Database could not insert flight: {e.Message}");
                return false;

            }

        }

        // updates status of flight with given ID in database
        public bool UpdateStatus(int flightID, string newStatus)
        {
            // updates status of flight with given ID in database
            const string query = "Update Flights Set Status = @Status Where FlightID = @FlightID";

            try
            {

                // get connection to database and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // execute query with parameters
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@Status", newStatus);
                run.Parameters.AddWithValue("@FlightID", flightID);
                run.ExecuteNonQuery();

                // return success
                return true;

            }
            catch (SqlException e)
            {

                // log error message to console - return failure
                Console.WriteLine($"Database could not update flight status: {e.Message}");
                return false;

            }

        }

        // updates occupancy of flight with given ID in database
        public bool UpdateOccupancy(int flightID, int newOccupancy)
        {

            // updates occupancy of flight with given ID in database
            const string query = "Update Flights Set CurrentOccupancy = @CurrentOccupancy Where FlightID = @FlightID";

            try
            {

                // get connection to database and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // execute query with parameters
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@CurrentOccupancy", newOccupancy);
                run.Parameters.AddWithValue("@FlightID", flightID);
                run.ExecuteNonQuery();

                // return success
                return true;

            }
            catch (SqlException e)
            {

                // log error message to console - return failure
                Console.WriteLine($"Database could not update flight occupancy: {e.Message}");
                return false;

            }

        }

    }

}
