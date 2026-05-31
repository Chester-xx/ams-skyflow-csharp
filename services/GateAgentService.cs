using SkyFlow.models;
using SkyFlow.interfaces;
using SkyFlow.helpers;

namespace SkyFlow.services
{

    // service class for gate agent operations
    public class GateAgentService
    {

        // defining accessor objects for use in service methods
        private readonly IFlightAccessor flightA;
        private readonly IBookingAccessor bookingA;

        // constructor to initialize accessor objects
        public GateAgentService(IFlightAccessor flightAccessor, IBookingAccessor bookingAccessor)
        {

            flightA = flightAccessor;
            bookingA = bookingAccessor;
        
        }

        // main run loop for gate agent operations
        public void Run(GateAgent gateAgent)
        {

            // define run state
            bool run = true;

            while (run)
            { 

                // display dashboard            
                gateAgent.DisplayDashboard();

                // get user input
                string input = Console.ReadLine()?.Trim() ?? "";

                // determine process based on user input
                switch (input)
                {

                    case "1":
                        ViewFlightManifest();
                        break;

                    case "2":
                        CheckInPassenger();
                        break;

                    case "3":
                        UpdateBoarding();
                        break;

                    case "4":
                        run = false;
                        Console.WriteLine("Logging out...");
                        break;

                    default:
                        Console.WriteLine("Invalid input. Please try again.");
                        break;

                }

            }

        }

        // method to select a flight for gate agent operations
        private int SelectFlight()
        {

            // retrieve all flights
            var flights = flightA.GetAll().ToList();

            // check if any flights are available
            if (!flights.Any())
            {

                // if no flights, inform user and return 0
                Console.WriteLine("No flights available.");
                return 0;

            }

            // display flights in a table format
            PrintHelper.PrintFlightTable(flights);
            Console.Write("Enter Flight ID: ");

            // get user input for flight ID
            string input  = Console.ReadLine()?.Trim() ?? "";

            // validate flight ID input
            if (!int.TryParse(input, out int flightID) || flightID <= 0)
            {

                // if invalid input, inform user and return 0
                Console.WriteLine("Invalid flight ID.");
                return 0;
            
            }

            // check if flight ID exists in the list of flights
            if (!flights.Any(flight => flight.FlightID == flightID))
            {

                // if flight ID not found, inform user and return 0
                Console.WriteLine("Flight not found.");
                return 0;

            }

            return flightID;

        }

        private void ViewFlightManifest()
        {

            // print header
            Console.WriteLine("\n" + PrintHelper.Header("Flight Manifest"));

            // select flight for manifest viewing
            int flightID = SelectFlight();

            // if flight ID is 0, return to dashboard | failure message accounted for in SelectFlight method
            if (flightID == 0) return;

            // get list of bookings for the selected flight
            List<Booking> bookings = bookingA.GetByFlight(flightID).ToList();

            // print header and table
            Console.WriteLine("\n" + PrintHelper.Header("Passenger Manifest"));
            PrintHelper.PrintPassengerTable(bookings);

            // print total passengers
            Console.WriteLine($"Total passengers: {bookings.Count}");

        }

        private void CheckInPassenger()
        {

            Console.WriteLine("\n" + PrintHelper.Header("Passenger Check In"));

            int flightID = SelectFlight();

            if (flightID == 0) return;

            Flight? flight = flightA.GetByID(flightID);

            if (flight == null)
            {

                Console.WriteLine("Flight not found.");
                return;

            }

            if (flight.Status == "Departed")
            {

                Console.WriteLine("Flight has already departed.");
                return;

            }

            if (flight.IsFull)
            {

                Console.WriteLine("Flight is full, cannot check in more passengers.");
                return;
            
            }

            Console.Write("Enter Passenger ID or Passport Number: ");
            string search = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(search))
            {

                Console.WriteLine("Search term cannot be empty.");
                return;
            
            }

            Booking? booking = bookingA.FindPassenger(search, flightID);

            if (booking == null)
            {

                Console.WriteLine("Passenger is not listed for this flight.");
                return;
            
            }

            Console.WriteLine($"Passenger found: {booking.PassengerName}, Seat: {booking.SeatNumber}\nCurrent Booking Status: {booking.GetBookingStatus()}");

            if (booking.GetBookingStatus() == "CheckedIn" || booking.GetBookingStatus() == "Boarded")
            {

                Console.WriteLine($"Passenger is already {booking.GetBookingStatus()}");
                return;

            }

            Console.Write("Check In Passenger? Y/N: ");
            string input = Console.ReadLine()?.Trim() ?? "";

            if (input != "Y")
            {

                Console.WriteLine("Ckeck in cancelled.");
                return;
            
            }

            try
            {

                booking.CheckIn();
                bool check = bookingA.UpdateBookingStatus(booking.BookingID, booking.GetBookingStatus(), booking.CheckInTime, booking.BoardingTime);

                if (!check)
                {
                    Console.WriteLine("Failed to check in passenger.");
                    return;
                }

                flight.IncrementPassengerCount();

                bool status = flightA.UpdateOccupancy(flightID, flight.CurrentPassengerCount);
                Console.WriteLine(status ? "Status updated successfully." : "Status update failed.");

            }
            catch (InvalidOperationException e)
            {

                Console.WriteLine($"Check in failed: {e.Message}");

            }

        }

        // method to update boarding status of a passenger
        private void UpdateBoarding()
        {

            // print header
            Console.WriteLine("\n" + PrintHelper.Header("Update Boarding Status"));

            // select flight for boarding update
            int flightID = SelectFlight();

            // if flight ID is 0, return to dashboard | failure message accounted for in SelectFlight method
            if (flightID == 0) return;

            // retrieve flight details for the selected flight
            Flight? flight = flightA.GetByID(flightID);

            // check if flight exists
            if (flight == null)
            {

                // if flight not found, inform user and return
                Console.WriteLine("Flight not found.");
                return;

            }

            // check if flight has already departed
            if (flight.Status == "Departed")
            {

                // if flight has departed, inform user and return
                Console.WriteLine("Flight has already departed.");
                return;

            }

            // get user input for passenger search
            Console.Write("Enter Passenger ID or Passport Number: ");
            string search = Console.ReadLine()?.Trim() ?? "";

            // validate search input
            if (string.IsNullOrWhiteSpace(search))
            {

                // if search term is empty, inform user and return
                Console.WriteLine("Search term cannot be empty.");
                return;

            }

            // find booking for the passenger based on search term and flight ID
            Booking? booking = bookingA.FindPassenger(search, flightID);

            // check if booking was found
            if (booking == null)
            {

                // if booking not found, inform user and return
                Console.WriteLine("Passenger not found on this flight.");
                return;

            }

            // display passenger details and current boarding status
            Console.WriteLine($"Passenger found: {booking.PassengerName}, Seat: {booking.SeatNumber}\nCurrent Boarding Status: {booking.GetBookingStatus()}");
            Console.Write("Update Status to Boarded Y/N: ");

            // get user input for boarding status update confirmation
            string input = Console.ReadLine()?.Trim().ToUpper() ?? "";

            // if user does not confirm boarding status update, inform user and return
            if (input != "Y")
            {

                // if user cancels update, inform user and return
                Console.WriteLine("Update cancelled.");
                return;

            }

            // attempt to update boarding status and handle any exceptions that may occur
            try
            {

                // update boarding status to "Boarded" and set check-in and boarding times
                booking.Board();
                bool check = bookingA.UpdateBookingStatus(booking.BookingID, "Boarded", booking.CheckInTime, booking.BoardingTime);

                // inform user of success or failure of boarding status update
                Console.WriteLine(check ? "Passenger boarding status updated to Boarded successfully." : "Failed to update passenger boarding status.");

            }
            catch (InvalidOperationException e)
            {

                // if an error occurs during the boarding status update process, inform user of the error message
                Console.WriteLine($"Error updating boarding status: {e.Message}");

            }

        }

    }

}