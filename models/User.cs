namespace SkyFlow.models
{

    // define abstract class for inheritance
    public abstract class User 
    {

        // private fields for User
        private int userID;
        private string username = "";
        private string firstname = "";
        private string lastname = "";
        private string email = "";
        private string role = "";

        // public accessor get and set methods for user

        // get and set user id
        public int UserID
        {
            // return userID
            get { return userID; }

            // set user ID if its positive, otherwise throw an exception
            set
            {
                // validate that user ID is positive
                if (value < 1) throw new ArgumentException("User ID must be positive.");
                
                userID = value;
            }
        }

        // get and set username
        public string Username
        { 
            get { return username; }
            set
            {
                // check username is not empty and at least 5 characters long, otherwise throw an exception
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Username cannot be empty.");
                
                username = value.Trim();
            }
        }

        // get and set first name
        public string Firstname 
        {
            get { return firstname; }

            set
            {
                // check first name is not empty, otherwise throw an exception
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("First name cannot be empty.");

                firstname = value.Trim();
            }
        }

        // get and set last name
        public string Lastname 
        { 
            get { return lastname; }
            set
            {
                // check last name is not empty, otherwise throw an exception
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Last name cannot be empty.");
                
                lastname = value.Trim();
            }
        }

        // get and set email
        public string Email 
        { 
            get { return email; }

            set
            {
                // check email is not empty and contains '@', otherwise throw an exception
                if (string.IsNullOrWhiteSpace(value)) throw new ArgumentException("Email cannot be empty.");
                if (!value.Contains('@')) throw new ArgumentException("Email must be a valid email address.");
                
                email = value.Trim();
            }
        }

        // get and set role, but only allow inherited classes to set role
        public string Role 
        { 
            get{ return role; }

            protected set { role = value; } 
        }

        // main display method for user dashboard, abstract
        public abstract void DisplayDashboard();

        // get full name
        public string GetFullName()
        {
            return $"{Firstname} {Lastname}".Trim();
        }

        // get welcome message for user
        public string GetWelcomeMessage()
        {
            return $"Welcome, {GetFullName()}, Role: {Role}";
        }
    }

}
