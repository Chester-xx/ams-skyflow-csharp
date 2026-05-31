using SkyFlow.models;

namespace SkyFlow.interfaces
{
    
    // data accessor interface
    public interface IDataAccessor<T>
    {

        // allows accessor method to get item by id
        T? GetByID(int ID);
        // allows accessor method to get all items
        IEnumerable<T> GetAll();
        // allows accessor method to insert, update, and delete items
        bool Insert(T item);
        bool Update(T item);
        bool Delete(T item);

    }

    // user accessor interface, inherits from data accessor
    public interface IUserAccessor : IDataAccessor<User>
    {

        // allows accessor method to auth user
        User? Authenticate(string username, string passwordHash);
        // allows accessor method to check if username exists
        bool UsernameExists(string username);
        // allows accessor method to add staff member
        bool AddStaffMember(string username, string passwordHash, string role, string firstname, string lastname, string email);

    }

    // flight accessor interface, inherits from data accessor
    public interface IFlightAccessor : IDataAccessor<Flight>
    {

        // allows accessor method to get flights by status
        IEnumerable<Flight> GetByStatus(string status);
        // allows accessor method to update flight status
        bool UpdateStatus(int flightID, string updatedStatus);
        // allows accessor method to update flight occupancy
        bool UpdateOccupancy(int flightID, int updatedOccupancy);

    }

    // booking accessor interface, inherits from data accessor
    public interface IBookingAccessor : IDataAccessor<Booking>
    {

        // allows accessor method to get bookings by flight id
        IEnumerable<Booking> GetByFlight(int flightID);
        // allows accessor method to get passenger by search term and flight id
        Booking? FindPassenger(string search, int flightID);
        // allows accessor method to update booking status, check-in time, and boarding time
        bool UpdateBookingStatus(int bookingID, string updatedStatus, DateTime checkInTime, DateTime boardingTime);

    }

}
