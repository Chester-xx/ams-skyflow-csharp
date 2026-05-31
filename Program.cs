using SkyFlow.accessors;
using SkyFlow.helpers;
using SkyFlow.models;
using SkyFlow.services;

namespace SkyFlow
{

    internal class Program
    {

        static void Main(string[] args)
        {

            // Set the console title
            Console.Title = "SkyFlow";

            // Test the database connection
            if (!DatabaseHelper.TestConnection())
            {

                // If the connection test fails, display an error message and exit the application
                Console.WriteLine("Failed to connect to the database. Please check your connection settings.");
                return;
            
            }

            bool run = true;

            // create accessor objects
            UserAccessor userA = new UserAccessor();
            FlightAccessor flightA = new FlightAccessor();
            BookingAccessor bookingA = new BookingAccessor();

            // create service objects
            SessionService sessionS = new SessionService(userA);
            AdminService adminS = new AdminService(userA, flightA);
            GateAgentService gateAgentS = new GateAgentService(flightA, bookingA);

            // while the application runs
            while (run)
            {

                // attempt login
                var user = sessionS.Login();

                // if failed login
                if (user == null)
                {

                    // prompt to try again, get input
                    Console.Write("\nTry again? Y/N: ");
                    string? input = Console.ReadLine()?.Trim().ToUpper();

                    // if user doesnt want to try again
                    if (input != "Y")
                    {

                        // stop program
                        run = false;
                    
                    }

                    // otherwise continue the login attempt
                    continue;
                
                }

                // determine which access to grant
                switch (user)
                {

                    case Admin admin:
                        adminS.Run(admin);
                        break;

                    case GateAgent gateAgent:
                        gateAgentS.Run(gateAgent);
                        break;

                    default:
                        Console.WriteLine("Something went wrong.");
                        break;
                
                }
            
            }

            Console.Clear();
            Console.WriteLine("Exiting application...");

        }

    }

}