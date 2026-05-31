using SkyFlow.helpers;
using SkyFlow.interfaces;
using SkyFlow.models;
using System.Security.Cryptography;
using System.Text;

namespace SkyFlow.services
{

    // service class for admin functions
    public class AdminService
    {

        // inject user and flight accessors to allow admin functions to interact with the database
        private readonly IUserAccessor userA;
        private readonly IFlightAccessor flightA;

        // constructor to inject accessors
        public AdminService(IUserAccessor userAccessor, IFlightAccessor flightAccessor)
        {

            userA = userAccessor;
            flightA = flightAccessor;

        }

        // method to run the admin dashboard, takes an admin object as a parameter to display the dashboard and access admin functions
        public void Run(Admin admin)
        {

            // determines run state
            bool run = true;

            while (run)
            {

                // display admin dashboard
                admin.DisplayDashboard();

                // get user input, trim whitespace, and handle null input
                string input = Console.ReadLine()?.Trim() ?? "";

                // switch user input
                switch (input)
                {

                    // proceed to manage flights process
                    case "1":
                        ManageFlights();
                        break;

                    // proceed to system overview process
                    case "2":
                        SystemOverview();
                        break;

                    // proceed to manage staff process
                    case "3":
                        ManageStaff();
                        break;

                    // log out
                    case "4":
                        run = false;
                        Console.WriteLine("Logging out...");
                        break;

                    // handle invalid input
                    default:
                        Console.WriteLine("Invalid input. Please try again.");
                        break;

                }

            }

        }

        // method to get user input until successful
        private static string GetInput(string prompt)
        {

            // predefine string
            string value;

            // attempt input
            do
            {

                // prompt user for input, trim whitespace, and handle null input
                Console.Write(prompt);
                value = Console.ReadLine()?.Trim() ?? "";

                if (string.IsNullOrWhiteSpace(value))
                {
                    Console.WriteLine("Input cannot be empty. Please try again.");
                }

            }
            // continue to prompt user until input is not empty or whitespace
            while (string.IsNullOrWhiteSpace(value));

            // return successful input
            return value;

        }

        // method to get positive integer input until successful
        private static int GetIntInput(string prompt)
        {
            // predefine integer
            int value;

            // attempt input
            while (true)
            {
                // prompt user for input, trim whitespace, and handle null input
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";

                // attempt to parse input as an integer
                if (int.TryParse(input, out value))
                {

                    // validate that the input is a positive integer
                    if (Convert.ToInt32(input) >= 0)
                    {
                        return value;
                    }
                    else
                    {
                        Console.WriteLine("Input must be a positive integer.");
                    }

                }
                else
                {
                    Console.WriteLine("Invalid input. Please enter a valid integer.");
                }

            }

        }

        private static DateTime GetDateTimeInput(string prompt)
        {
            // predefine DateTime variable
            DateTime value;

            // attempt input
            while (true)
            {

                // prompt user for input, trim whitespace, and handle null input
                Console.Write(prompt);
                string input = Console.ReadLine()?.Trim() ?? "";

                // attempt to parse input as a DateTime
                if (DateTime.TryParseExact(input, "yyyy-MM-dd HH:mm", null, System.Globalization.DateTimeStyles.None, out value))
                {
                    return value;
                }
                else
                {

                    // if parsing fails, display an error message and prompt the user to try again
                    Console.WriteLine("Invalid input. Please enter a valid date and time in format yyyy-MM-dd HH:mm.");

                }

            }

        }

        // method to manage flights, allows admin to add new flights and update flight status
        private void ManageFlights()
        {

            // print header
            Console.WriteLine("\n" + PrintHelper.Header("Manage Flights"));

            // get all flights, convert to a list object
            List<Flight> flights = flightA.GetAll().ToList();

            PrintHelper.PrintFlightTable(flights);

            Console.WriteLine("\n  1. Add New Flight\n  2. Update Flight Status\n  3. Exit" + PrintHelper.Footer());
            Console.Write("Select an option: ");

            string input = Console.ReadLine()?.Trim() ?? "";

            switch (input)
            {

                case "1":
                    AddFlight();
                    break;

                case "2":
                    UpdateFlightStatus();
                    break;

                case "3":
                    break;

                default:
                    Console.WriteLine("Invalid input. Please try again.");
                    break;

            }

        }

        private void AddFlight()
        {

            // print header
            Console.WriteLine("\n" + PrintHelper.Header("Add New Flight"));

            // get user input for new flight details, trim whitespace, and handle null input
            string flightNumber = GetInput("Enter flight number: ");
            string origin = GetInput("Enter origin: ");
            string destination = GetInput("Enter destination: ");

            // get departure date and time input, validate format, and handle parsing errors
            DateTime departure = GetDateTimeInput("Enter departure date and time (yyyy-MM-dd HH:mm): ");

            // get arrival date and time input, validate format, and handle parsing errors
            int capacity = GetIntInput("Enter flight capacity: ");

            // create new flight object with user input
            Flight newFlight = new Flight
            {

                FlightNumber = flightNumber,
                Origin = origin,
                Destination = destination,
                DepartureTime = departure,
                Capacity = capacity,
                IsFull = false

            };

            // attempt to insert new flight into database, display success or failure message
            bool check = flightA.Insert(newFlight);
            Console.WriteLine(check ? "Flight added successfully." : "Failed to add flight.");

        }

        // method to update flight status, allows admin to select a flight and update its status to scheduled, boarding, or departed
        private void UpdateFlightStatus()
        {

            // print header
            Console.WriteLine("\n" + PrintHelper.Header("Update Flight Staus"));

            // get flight ID input, validate that it is a positive integer, and handle parsing errors
            int flightID = GetIntInput("Enter flight ID: ");

            // attempt to retrieve flight from database using flight ID, handle case where flight is not found
            Flight? flight = flightA.GetByID(flightID);

            // if flight is null, display error message and return to manage flights menu
            if (flight == null)
            {

                Console.WriteLine("Flight not found.");
                return;

            }

            // display current flight status and prompt user for new status, trim whitespace, and handle null input
            Console.WriteLine($"Flight: {flight.FlightNumber}, Current status: {flight.Status}");
            Console.WriteLine("  1. Scheduled\n  2. Boarding\n  3. Departed");
            Console.Write("Enter new status: ");

            // get user input for new flight status, trim whitespace, and handle null input
            string? input = Console.ReadLine()?.Trim();
            string newStatus = "";

            // switch user input to determine new flight status
            switch (input)
            {

                case "1":
                    newStatus = "Scheduled";
                    break;

                case "2":
                    newStatus = "Boarding";
                    break;

                case "3":
                    newStatus = "Departed";
                    break;

                default:
                    newStatus = "";
                    break;

            }

            // handle invalid input
            if (string.IsNullOrEmpty(newStatus))
            {

                Console.WriteLine("Invalid input. Please try again.");
                return;

            }

            try
            {

                // update flight status using flight object methods to ensure proper status transitions and business logic, then update database and display success or failure message
                if (newStatus == "Boarding") flight.StartBoarding();
                else if (newStatus == "Departed") flight.DepartFlight();

                // attempt to update flight status in database, display success or failure message
                bool check = flightA.UpdateStatus(flight.FlightID, newStatus);
                Console.WriteLine(check ? $"Flight status updated successfully to {newStatus}." : "Failed to update flight status.");

            }
            catch (InvalidOperationException e)
            {

                // handle invalid status transition or other business logic errors, display error message
                Console.WriteLine($"Error updating flight status: {e.Message}");

            }

        }

        // display system overview, allows admin to view a table of all flights and their details
        private void SystemOverview()
        {
            // print header
            Console.WriteLine("\n" + PrintHelper.Header("System Overview"));
         
            // get all flights, convert to a list object, and print flight table
            List<Flight> flights = flightA.GetAll().ToList();
            
            // displays flight table
            PrintHelper.PrintFlightTable(flights);
        
        }

        private void ManageStaff()
        {

            // print header
            Console.WriteLine("\n" + PrintHelper.Header("Manage Staff"));

            // get all staff members, convert to a list object
            var staff = userA.GetAll().ToList();

            // define table headers
            var headers = new[] { "ID", "Username", "Role", "Name", "Email" };

            // create table rows from staff member data
            var rows = staff.Select(s => new[] { s.UserID.ToString(), s.Username, s.Role, s.GetFullName(), s.Email }).ToList();

            // display staff member table with header respect
            PrintHelper.DisplayTable(headers, rows);

            // prompt user on option
            Console.WriteLine("  1. Add New Staff Member\n  2. Exit" + PrintHelper.Footer());
            Console.Write("Select an option: ");

            // get user input, trim whitespace, and handle null input
            string input = Console.ReadLine()?.Trim() ?? "";

            // determine process to perform
            switch (input)
            {
                case "1":
                    AddStaffMember();
                    break;
                case "2":
                    break;
                default:
                    Console.WriteLine("Invalid input. Please try again.");
                    break;
            }

        }

        // method to add a new staff member, allows admin to input new staff member details and add them to the database
        private void AddStaffMember()
        {

            // print header
            Console.WriteLine("\n" + PrintHelper.Header("Add New Staff Member"));

            // get user input for new staff member details, trim whitespace, and handle null input
            string username = GetInput("Enter username: ");

            if (userA.UsernameExists(username))
            {

                // log error to console
                Console.WriteLine("Username already exists.");
                return;

            }

            // get password input, trim whitespace, handle null input, and hash password using SHA256
            string password = GetInput("Enter password: ");
            string hash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

            // prompt user for role selection
            Console.WriteLine("Select Role: 1. Admin, 2. Gate Agent" + PrintHelper.Footer());
            Console.WriteLine("Select an option: ");

            // get user input, define role
            string input = Console.ReadLine()?.Trim() ?? "";
            string role = "";

            // determine process based on user input
            switch (input)
            {

                case "1":
                    role = "Admin";
                    break;
                case "2":
                    role = "GateAgent";
                    break;
                default:
                    break;

            }

            // handle invalid role selection
            if (string.IsNullOrWhiteSpace(role))
            {

                // log error to console
                Console.WriteLine("Invalid role selected.");
                return;

            }

            // get user input for new staff member details, trim whitespace, and handle null input
            string firstName = GetInput("Enter first name: ");
            string lastName = GetInput("Enter last name: ");
            string email = GetInput("Enter email: ");

            // attempt to add new staff member to database, display success or failure message
            bool check = userA.AddStaffMember(username, hash, role, firstName, lastName, email);
            Console.WriteLine(check ? $"Staff member added successfully with username {username}." : "Failed to add staff member.");

        }

    }

}
