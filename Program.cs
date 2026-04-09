using System;

namespace Task__02_OOP
{
    #region Q1
    //(a)
    //Owner and Balance are public fields, so anyone can modify them directly.
    //Withdraw() has no validation

    //(b)
    //Make fields private
    //Add validation inside Withdraw()
    //Initialize values using a constructor.

    //(c)
    //Allow invalid object state
    //No control or validation over data
    //Makes maintenance harder

    #endregion


    #region Q2
    ////-a-
    ////Field:
    ////A variable declared inside a class to store data directly
    ////It usually has no built -in validation or control

    ////Property:
    ////A special member that provides controlled access to a field using get and set
    ////It supports validation and logic

    ////-b-
    ////Yes inside get & set

    ////-c-
    //public class Rectangle
    //{
    //    private double width;
    //    private double height;

    //    public Rectangle(double w, double h)
    //    {
    //        width = w;
    //        height = h;
    //    }

    //    public double Area
    //    {
    //        get { return width * height; }
    //    }
    //}
    #endregion


    #region Q3
    ////-a-
    ////indexer
    ////allow an object to be accessed like an array using []

    ////-b-
    ////It will throw an IndexOutOfRangeException at runtime
    ////add boundaries checking

    ////-c-
    ////Yes, by using different parameter types.

    //public string this[string name]
    //{
    //    get { /*search and return by name*/ }
    //}

    #endregion


    #region Q4

    //-a-
    //TotalOrders is shared by all objects of the class
    //There is only one copy of it in memory
    //Item is diffrent bec each object has its own copy

    //-b-
    //No
    //Bec static method belongs to the class, not to a specific object.
    //
    #endregion

    #region Part02


    public enum TicketType
    {
        Standard = 0,
        VIP = 1,
        IMAX = 2
    }


    public struct SeatLocation
    {
        public char Row { get; set; }
        public int Number { get; set; }

        public SeatLocation(char row, int number)
        {
            Row = row;
            Number = number;
        }

        public override string ToString()
        {
            return $"{Row}-{Number}";
        }
    }

    public class Ticket
    {
        private string movieName;
        private double price;

        private static int ticketCounter = 0;

        public int TicketId { get; }

        public string MovieName
        {
            get => movieName;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    movieName = value;
            }
        }

        public TicketType Type { get; set; }

        public SeatLocation Seat { get; set; }

        public double Price
        {
            get => price;
            set
            {
                if (value > 0)
                    price = value;
            }
        }

        public double PriceAfterTax => Price * 1.14;

        public Ticket(string movieName, TicketType type, SeatLocation seat, double price)
        {
            ticketCounter++;
            TicketId = ticketCounter;

            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public static int GetTotalTicketsSold()
        {
            return ticketCounter;
        }
    }

    public class Cinema
    {
        private Ticket[] tickets = new Ticket[20];

        public Ticket this[int index]
        {
            get
            {
                if (index >= 0 && index < tickets.Length)
                    return tickets[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < tickets.Length)
                    tickets[index] = value;
            }
        }

        public Ticket this[string movieName]
        {
            get
            {
                foreach (var ticket in tickets)
                {
                    if (ticket != null &&
                        ticket.MovieName.Equals(movieName, StringComparison.OrdinalIgnoreCase))
                        return ticket;
                }
                return null;
            }
        }

        public bool AddTicket(Ticket t)
        {
            for (int i = 0; i < tickets.Length; i++)
            {
                if (tickets[i] == null)
                {
                    tickets[i] = t;
                    return true;
                }
            }
            return false;
        }
    }

    public static class BookingHelper
    {
        private static int bookingCounter = 0;

        public static double CalcGroupDiscount(int numberOfTickets, double pricePerTicket)
        {
            double total = numberOfTickets * pricePerTicket;

            if (numberOfTickets >= 5)
                return total * 0.9;

            return total;
        }

        public static string GenerateBookingReference()
        {
            bookingCounter++;
            return $"BK-{bookingCounter}";
        }
    }


    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema();

            Console.WriteLine("========== Ticket Booking ==========\n");

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter data for Ticket {i + 1}:");

                Console.Write("Movie Name: ");
                string movie = Console.ReadLine();

                Console.Write("Ticket Type (0=Standard, 1=VIP, 2=IMAX): ");
                TicketType type = (TicketType)int.Parse(Console.ReadLine());

                Console.Write("Seat Row (A-Z): ");
                char row = char.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                Console.Write("Price: ");
                double price = double.Parse(Console.ReadLine());

                Ticket ticket = new Ticket(movie, type,
                    new SeatLocation(row, number), price);

                cinema.AddTicket(ticket);

                Console.WriteLine();
            }

            Console.WriteLine("========== All Tickets ==========\n");

            for (int i = 0; i < 3; i++)
            {
                var t = cinema[i];
                Console.WriteLine(
                    $"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | " +
                    $"Seat: {t.Seat} | Price: {t.Price} EGP | " +
                    $"After Tax: {t.PriceAfterTax} EGP");
            }

            Console.WriteLine("\n========== Search by Movie ==========");

            Console.Write("Enter movie name to search: ");
            string search = Console.ReadLine();

            var found = cinema[search];

            if (found != null)
            {
                Console.WriteLine(
                    $"Found: Ticket #{found.TicketId} | {found.MovieName} | " +
                    $"{found.Type} | Seat: {found.Seat} | Price: {found.Price} EGP");
            }
            else
            {
                Console.WriteLine("Movie not found.");
            }

            Console.WriteLine("\n========== Statistics ==========");

            Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            Console.WriteLine($"\nBooking Reference 1: {BookingHelper.GenerateBookingReference()}");
            Console.WriteLine($"Booking Reference 2: {BookingHelper.GenerateBookingReference()}");

            double groupTotal = BookingHelper.CalcGroupDiscount(5, 80);

            Console.WriteLine(
                $"\nGroup Discount (5 tickets x 80 EGP): {groupTotal} EGP (10% off applied)");
        }
    }
    #endregion

}
