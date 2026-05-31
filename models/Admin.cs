using SkyFlow.helpers;

namespace SkyFlow.models
{
    
    // admin class inherits from user
    public class Admin : User
    {
    
        // constructor
        public Admin()
        {
            Role = "Admin";
        }

        // method to display admin dashboard
        public override void DisplayDashboard()
        {
            Console.WriteLine
                (
                    "\n" + PrintHelper.Header("Admin Dashboard") +
                    $"Logged in as: {GetFullName()}" + "\n\n" +
                    $"  1. Manage Flights\n" +
                    $"  2. View System Overview\n" +
                    $"  3. Manage Staff\n" +
                    $"  4. Log Out" +
                    PrintHelper.Footer()
                );

            Console.Write("Select an option: ");
        }

    }

}
