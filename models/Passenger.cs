namespace SkyFlow.models
{
    // define passenger class
    public class Passenger
    {
        
        public int PassengerID
        {
            get;
            set;
        }

        public int UserID
        {
            get;
            set;
        }

        public string PassportNumber
        {
            get;
            set;
        } = "";

        public DateOnly DateOfBirth
        {
            get;
            set;
        }

        public string Nationality
        {
            get;
            set;
        } = "";

        public string ContactNumber
        {
            get;
            set;
        } = "";

        public string FirstName
        {
            get;
            set;
        } = "";

        public string LastName
        {
            get;
            set;
        } = "";

        public string GetFullName()
        {
            return $"{FirstName} {LastName}".Trim();
        }

    }

}
