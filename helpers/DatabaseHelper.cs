// uses SqlClient for database connection management
using Microsoft.Data.SqlClient;

namespace SkyFlow.helpers
{
    // static class definition for database helper
    public static class DatabaseHelper
    {

        // conn str from ssms
        // this WILL need to be changed to get it running on a different system
        private const string conStr = "Data Source=NXM;Initial Catalog=SkyFlowDB;Integrated Security=True;TrustServerCertificate=True;Encrypt=True;";

        // method to get a new sql connection instance
        public static SqlConnection GetConnection()
        {
            return new SqlConnection(conStr);
        }

        // method to test the database connection
        public static bool TestConnection()
        {

            try
            {
                // attempt to open a connection to the database
                using var conn = GetConnection();
                // if the connection opens successfully, return true
                conn.Open();
                return true;
            }
            catch
            {
                // otherwise return false
                return false;
            }
        
        }

    }

}
