using SkyFlow.models;

namespace SkyFlow.helpers
{
    public static class PrintHelper
    {

        // for string building + tables
        private const char header = '=';
        private const char row = '-';
        private const char column = '|';
        private const char center = '+';

        // method to print a header with a title
        public static string Header(string title)
        {
            string build = new string(header, 91);
            return $"{build}\n  {title}\n{build}\n\n";
        }

        // method to print a footer
        public static string Footer()
        {
            string build = new string(header, 91);
            return $"\n{build}\n";
        }

        // calculates the width needed for each individual cell heading and row
        private static int[] CalculateWidth(string[] headers, List<string[]> rows)
        {

            // define column count and widths array
            int col = headers.Length;
            int[] widths = new int[col];

            // saet header length to widths
            for (int i = 0; i < col; i++) { widths[i] = headers[i].Length; }

            // check rows arent null
            if (rows != null)
            {

                foreach (var row in rows)
                {
            
                    // loop through reach row ad its length adjusting needed length
                    for (int i = 0; i < col && i < row.Length; i++)
                    {

                        int len = (row[i] ?? "").Length;
                        if (len > widths[i]) widths[i] = len;

                    }
                
                }
            
            }

            // return necessary widths
            return widths;

        }

        // prints the border around tables
        private static void PrintBorder(int[] widths)
        {

            // output center border, rows and a new line
            Console.Write(center);
            foreach (int width in widths) { Console.Write(new string(row, width + 2) + center); }
            Console.WriteLine();
        
        }

        // prints the rows for each cell based on widths
        private static void PrintRow(string[] cells, int[] widths)
        {

            // output column |
            Console.Write(column);

            // for each width
            for (int i = 0; i < widths.Length; i++)
            { 

                // create cell boundaries based on length and empty characters
                string cell = (i < cells.Length ? cells[i] : "") ?? "";

                // output cell padding
                Console.Write($" {cell.PadRight(widths[i])} " + column);
            
            }
            
            // new line
            Console.WriteLine();

        }

        // output an empty row with no contents
        public static void PrintEmptyRow(int[] widths)
        {

            // get the total width for the specific row and column specs
            int total = widths.Sum(width => width + 3) + 1;
            string msg = "No records found.";
            
            // output relevant padding and message
            Console.WriteLine($"{column}{msg.PadRight(total - 2)}{column}");

            // output border
            PrintBorder(widths);
        
        }

        // displays a table with necessary headers and its values
        public static void DisplayTable(string[] headers, List<string[]> rows)
        {

            // check headers or length not null or empty
            if (headers == null || headers.Length == 0) return;

            // calc width needed for each row or header
            int[] width = CalculateWidth(headers, rows);

            // output border, row and border after
            PrintBorder(width);
            PrintRow(headers, width);
            PrintBorder(width);


            // print no data otherwise print each row of data

            if (rows == null || rows.Count == 0) { PrintEmptyRow(width); } else { foreach (var row in rows) PrintRow(row, width); }

            // output last border
            PrintBorder(width);

        }

        // outputs flight table 
        public static void PrintFlightTable(IEnumerable<Flight> flights)
        {

            // create headers and rows
            var headers = new[] { "Flight ID", "Flight No", "Origin", "Destination", "Departure", "Status", "Occupancy" };
            var rows = new List<string[]>();

            // for each flight add it to its own row with the necessary data
            foreach (var flight in flights) { rows.Add(new[] { flight.FlightID.ToString(), flight.FlightNumber, flight.Origin, flight.Destination, flight.DepartureTime.ToString("yyyy-MM-dd HH:mm"), flight.Status, $"{flight.CurrentPassengerCount}/{flight.Capacity}" }); }

            // display the rows cumulated with respect to the headers
            DisplayTable(headers, rows);

        }

        // outputs the passenger table data
        public static void PrintPassengerTable(IEnumerable<Booking> bookings)
        {

            // create headers and init rows
            var headers = new[] { "Booking ID", "Passenger", "Passport", "Seat", "Status" };
            var rows = new List<string[]>();

            // for each booking, add it to the list with the necessary data
            foreach (var booking in bookings) { rows.Add(new[] { booking.BookingID.ToString(), booking.PassengerName, booking.PassportNumber, booking.SeatNumber, booking.GetBookingStatus() }); }

            // display the cumulated rows with respect to the headers
            DisplayTable(headers, rows);

        }

    }

}