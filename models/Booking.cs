namespace SkyFlow.models
{
    public class Booking
    {
        
        private string bookingStatus = "Booked";

        public int BookingID
        {
            get;
            set;
        }

        public int FlightID
        {
            get;
            set;
        }

        public int PassengerID
        {
            get;
            set;
        }

        public string SeatNumber
        {
            get;
            set;
        } = "";

        public DateTime BookingDate
        {
            get;
            set;
        }

        public DateTime CheckInTime
        {
            get;
            set;
        }

        public DateTime BoardingTime
        {
            get;
            set;
        }

        // Passenger Info added to object
        public string PassengerName
        {
            get;
            set;
        } = "";

        public string PassportNumber
        {
            get;
            set;
        } = "";

        public string FlightNumber
        {
            get;
            set;
        } = "";

        // method to check in the passenger
        public void CheckIn()
        {
            // check if the passenger has already checked in or boarded
            if (bookingStatus == "CheckedIn" || bookingStatus == "Boarded") throw new InvalidOperationException($"Passenger has already {bookingStatus}.");
            
            bookingStatus = "CheckedIn";
            CheckInTime = DateTime.Now;

        }

        // method to board the passenger
        public void Board()
        {
            // check if the passenger has checked in before boarding            
            if (bookingStatus != "CheckedIn") throw new InvalidOperationException("Passenger must be checked in before boarding.");

            bookingStatus = "Boarded";
            BoardingTime = DateTime.Now;

        }

        // method to set booking status
        public void SetBookingStatus(string status)
        { 
            bookingStatus = status;
        }

        // method to get booking status
        public string GetBookingStatus()
        {

            return bookingStatus;

        }

    }
}
