# SkyFlow Terminal Manager
### C# Console Application
Basic C# airport management system, using sql server instance backed by SSMS and the nuget dependency. Allows basic functionality of creating outbound flights, managing those flights and the passengers related to them.

## Dependencies

- Visual Studio 2026
- .NET 10 SDK
- Microsoft SQL Server to run server instance
- SQL Server Management Studio (SSMS) to run SkyFlowDB.sql

## Setup

1. Start SSMS with respects to SQL server instance
2. Run `Data\SkyFlowDB.sql` from SSMS
3. Change NB:  `helpers\DataBaseHelper.cs` variable `private const string conStr` to needed database connection string

## Default Login Credentials

| Username | Password  | Role      |
|----------|-----------|-----------|
| admin    | Admin@123 | Admin     |
| agent01  | Agent@123 | GateAgent |
| agent02  | Agent@123 | GateAgent |

## Repository Structure

```
SkyFlow/
├── Program.cs                      # main entry point loop
│
├── models/
│   ├── User.cs                     # abstract base class user
│   ├── Admin.cs                    # admin model inherits user
│   ├── GateAgent.cs                # gate agent model inherits user
│   ├── Passenger.cs                # passenger model inherits user
│   ├── Booking.cs                  # booking model
│   └── Flight.cs                   # flight model
│
├── interfaces/
│   └── IDataAccessor.cs            # interface for all model methods
│
├── accessors/
│   ├── BookingAccessor.cs          # implements data access methods for bookings
│   ├── FlightAccessor.cs           # implements data access methods for flights
│   └── UserAccessor.cs             # implements data access methods for users
│
├── services/
│   ├── SessionService.cs           # session manager
│   ├── AdminService.cs             # admin manager service
│   └── GateAgentService.cs         # gate agent manager service
│
├── helpers/
│   ├── DatabaseHelper.cs           # connection tester on runtime init
│   └── PrintHelper.cs              # string format helper
│
└── data/
    └── SkyFlowDB.sql               # db schema for initialization
```

## Database Information
- All tables have been integrated, but not all used due to requirements
- Passwords are hashed against SHA256, stored in base64
- Relationships follow with modularization