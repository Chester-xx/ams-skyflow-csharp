using Microsoft.Data.SqlClient;

using SkyFlow.helpers;
using SkyFlow.interfaces;
using SkyFlow.models;

namespace SkyFlow.accessors
{

    public class UserAccessor : IUserAccessor
    {

        private static User ConvertUser(SqlDataReader reader)
        {

            // determine the role of the user and create the appropriate object
            string role = reader["Role"].ToString()!;
            User user = role == "Admin" ? new Admin() : new GateAgent();

            // set attributes of user object
            user.UserID = (int) reader["UserID"];
            user.Username = reader["Username"].ToString()!;
            user.Firstname = reader["Firstname"].ToString()!;
            user.Lastname = reader["Lastname"].ToString()!;
            user.Email = reader["Email"].ToString()!;

            // return object
            return user;

        }

        // the following removes the issue of interface implementation, the assignment did not specify the need for these methods
        public bool Insert(User item) => throw new NotImplementedException();
        public bool Update(User item) => throw new NotImplementedException();
        public bool Delete(User item) => throw new NotImplementedException();

        // method to authenticate user, returns a user object if the username and password hash match a record in the database, otherwise returns null
        public User? Authenticate(string username, string passawordHash)
        {

            // query to select user with matching username and password hash, if no match is found, the query will return null
            const string query = "SELECT UserID, Username, Role, FirstName, LastName, Email FROM Users WHERE Username = @Username AND PasswordHash = @PasswordHash";

            try
            {

                // create connection and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // create command and add parameters, run query
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@Username", username);
                run.Parameters.AddWithValue("@PasswordHash", passawordHash);
                using var reader = run.ExecuteReader();

                // if no user is found, return null
                if (!reader.Read()) return null;

                // if a user is found, convert the sql buffer to a user object and return it
                return ConvertUser(reader);

            }
            catch (SqlException e)
            {

                // log error and return null
                Console.WriteLine($"Database could not fetch user: {e.Message}");
                return null;

            }

        }

        // method to check if a username already exists in the database, returns true if a user with the given username is found, otherwise returns false
        public bool UsernameExists(string username)
        {

            // query to select user with matching username, if no match is found, the query will return null
            const string query = "SELECT UserID FROM Users WHERE Username = @Username";

            try
            {

                // create connection and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // create command and add parameters, run query
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@Username", username);
                using var reader = run.ExecuteReader();

                // if a user is found, return true, otherwise return false
                return reader.Read();

            }
            catch (SqlException e)
            {

                // log error and return false
                Console.WriteLine($"Database could not check username: {e.Message}");
                return false;

            }

        }

        // method to add a staff member to the database, returns true if the insert was successful, otherwise returns false
        public bool AddStaffMember(string username, string passwordHash, string role, string firstname, string lastname, string email)
        {

            // query to insert new user into database, returns true if the insert was successful, otherwise returns false
            const string query = "INSERT INTO Users (Username, PasswordHash, Role, FirstName, LastName, Email) VALUES (@Username, @PasswordHash, @Role, @FirstName, @LastName, @Email)";

            try
            {

                // create connection and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // create command and add parameters, run query
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@Username", username);
                run.Parameters.AddWithValue("@PasswordHash", passwordHash);
                run.Parameters.AddWithValue("@Role", role);
                run.Parameters.AddWithValue("@FirstName", firstname);
                run.Parameters.AddWithValue("@LastName", lastname);
                run.Parameters.AddWithValue("@Email", email);
                run.ExecuteNonQuery();

                // return success
                return true;

            }
            catch (SqlException e)
            {

                // log error and return false
                Console.WriteLine($"Database could not add staff member: {e.Message}");
                return false;
            
            }

        }

        // method to get all users from the database, returns a list of user objects, if no users are found, the method will return an empty list
        public IEnumerable<User> GetAll()
        {

            // query to select all users, ordered by role, if no users are found, the query will return an empty list
            const string query = "SELECT UserID, Username, Role, FirstName, LastName, Email FROM Users Order By Role";

            // list to hold users
            List<User> users = new List<User>();

            try
            {

                // create connection and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // create command and run query
                using var run = new SqlCommand(query, connection);
                using var reader = run.ExecuteReader();

                // convert each record in the sql buffer to a user object and add it to the list
                while (reader.Read()) users.Add(ConvertUser(reader));

            }
            catch (SqlException e)
            {

                // log error and return empty list
                Console.WriteLine($"Database could not fetch all users: {e.Message}");

            }

            // return list
            return users;

        }

        // method to get a user by their ID, returns a user object if a user with the given ID is found, otherwise returns null
        public User? GetByID(int ID)
        {

            // query to select user with matching ID, if no match is found, the query will return null
            const string query = "SELECT UserID, Username, Role, FirstName, LastName, Email FROM Users WHERE UserID = @UserID";

            try
            {

                // create connection and open it
                using SqlConnection connection = DatabaseHelper.GetConnection();
                connection.Open();

                // create command and add parameters, run query
                using var run = new SqlCommand(query, connection);
                run.Parameters.AddWithValue("@UserID", ID);
                using var reader = run.ExecuteReader();

                // if a user is found, convert the sql buffer to a user object and return it, otherwise return null
                if (reader.Read()) return ConvertUser(reader);

                // return null if no user is found
                return null;

            }
            catch (SqlException e)
            {

                // log error and return null
                Console.WriteLine($"Database could not fetch user by ID: {e.Message}");
                return null;

            }

        }

    }

}
