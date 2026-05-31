namespace SkyFlow.models
{

    // define flight class
    public class Flight
    {

        // private fields for flight
        private string status = "Scheduled";
        private int CurrentOccupancy;

        // set methods for private 
        public void SetStatus(string newStatus)
        {
            status = newStatus;
        }

        public void SetCurrentOccupancy(int newOccupancy)
        {
            CurrentOccupancy = newOccupancy;
        }

        // get methods for private
        public string Status
        {
            get { return status; }
        }

        public int CurrentPassengerCount
        {
            get { return CurrentOccupancy; }
        }

        // get and set flight id
        public int FlightID
        {
            get;
            set;
        }

        // get and set flight number
        public string FlightNumber
        {
            get;
            set;
        } = "";

        // get and set origin
        public string Origin
        {
            get;
            set;
        } = "";
        
        // get and set destination
        public string Destination 
        {
            get;
            set;
        } = "";

        // get and set capacity
        public int Capacity
        {
            get;
            set;
        }

        // get and set is full
        public bool IsFull
        {
            get;
            set;
        } = false;

        // get and set departure time
        public DateTime DepartureTime
        {
            get;
            set;
        }

        // get and set arrival time
        public DateTime ArrivalTime
        {
            get;
            set;
        }

        // get and set gate agent id
        public int GateAgentID
        {
            get;
            set;
        }

        // method to start boarding process
        public void StartBoarding()
        {
            // only allow boarding if flight is scheduled and not already boarded or departed
            if (status != "Scheduled") throw new InvalidOperationException("Flight is not scheduled.");
            
            status = "Boarding";
        }

        // method to depart flight
        public void DepartFlight()
        {
            // only allow departing if flight is boarding and not already departed
            if (status == "Departed") throw new InvalidOperationException("Flight has already departed.");
            if (status != "Boarding") throw new InvalidOperationException("Flight has not boarded.");
            
            status = "Departed";
        }

        // method to increment passenger count
        public void IncrementPassengerCount()
        {
            // only allow incrementing passenger count if flight is boarding and not full
            if (IsFull) throw new InvalidOperationException("Flight is full with " + CurrentOccupancy + " passengers.");
            
            CurrentOccupancy++;

            // set flight to full if passenger count reaches capacity
            if (CurrentOccupancy >= Capacity) IsFull = true;
        }

    }

}
