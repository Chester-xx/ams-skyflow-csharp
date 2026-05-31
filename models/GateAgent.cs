using SkyFlow.helpers;

namespace SkyFlow.models
{
    // gate agent class inherits from user
    public class GateAgent : User
    {

        // constructor
        public GateAgent()
        {
            Role = "GateAgent";
        }

        // method to display gate agent dashboard
        public override void DisplayDashboard()
        {
            Console.WriteLine
                (
                    "\n" + PrintHelper.Header("Gate Agent Dashboard") +
                    $"Logged in as: {GetFullName()}" + "\n\n" +
                    $"  1. View Flight Manifest\n" +
                    $"  2. Check In Passenger\n" +
                    $"  3. Update Boarding Status\n" +
                    $"  4. Log Out" +
                    PrintHelper.Footer()
                );

            Console.Write("Select an option: ");
        }

    }
}
