using System.Security.Cryptography;
using System.Text;

using SkyFlow.models;
using SkyFlow.interfaces;
using SkyFlow.helpers;

namespace SkyFlow.services
{

    public class SessionService
    {

        private readonly IUserAccessor userA;

        public SessionService(IUserAccessor userAccessor)
        { 

            userA = userAccessor;
        
        }

        // referenced function to obscure password input
        // builds a string of asterisks as the user types their password, while storing the actual password in a StringBuilder
        private static string GetObscuredPassword()
        {

            // create a StringBuilder to store the actual password
            StringBuilder passwordBuilder = new StringBuilder();
            ConsoleKeyInfo keyInfo;

            // loop to read user input until they press Enter
            while (true)
            {

                // read a key from the console without displaying it
                keyInfo = Console.ReadKey(true);

                // if the user presses Enter, break the loop
                if (keyInfo.Key == ConsoleKey.Enter)
                {

                    Console.WriteLine();
                    break;

                }

                // if the user presses Backspace, remove the last character from the password and erase the last asterisk
                else if (keyInfo.Key == ConsoleKey.Backspace)
                {

                    // only remove a character if there is one to remove
                    if (passwordBuilder.Length > 0)
                    {

                        // remove the last character from the password
                        passwordBuilder.Length--;
                        Console.Write("\b \b");

                    }

                }
                else
                {

                    // append the character to the password and display an asterisk
                    passwordBuilder.Append(keyInfo.KeyChar);
                    Console.Write("*");

                }

            }

            // return the actual password as a string
            return passwordBuilder.ToString();

        }

        // method to handle user login, returns a User object if successful, or null if unsuccessful
        public User? Login()
        {

            // display a welcome message and prompt the user to log in
            Console.WriteLine("\n" + PrintHelper.Header("Welcome to SkyFlow Terminal Manager"));
            Console.WriteLine("Please Log In");

            // prompt the user for their username
            Console.Write("Username: ");
            string username = Console.ReadLine()?.Trim() ?? "";

            // validate that the username is not empty or whitespace
            if (string.IsNullOrWhiteSpace(username))
            {

                // if the username is empty, display an error message and return null
                Console.WriteLine("Username cannot be empty.");
                return null;

            }

            // prompt the user for their password, using the GetObscuredPassword method to hide their input
            Console.Write("Password: ");
            string password = GetObscuredPassword();

            // validate that the password is not empty or whitespace
            if (string.IsNullOrWhiteSpace(password))
            {

                // if the password is empty, display an error message and return null
                Console.WriteLine("Password cannot be empty.");
                return null;

            }

            // hash the password using SHA256 and convert it to a Base64 string for storage
            string hash = Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

            // attempt to authenticate the user using the IUserAccessor, which checks the username and hashed password against the database
            User? user = userA.Authenticate(username, hash);

            // if the authentication fails
            if (user == null)
            {

                // display an error message and return null
                Console.WriteLine("Invalid username or password.");
                return null;

            }

            // if the authentication is successful, display a welcome message using the user's GetWelcomeMessage method
            Console.WriteLine("\n" + user.GetWelcomeMessage());

            // return the User object
            return user;

        }

    }

}
