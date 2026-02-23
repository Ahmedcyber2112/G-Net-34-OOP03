using System;

namespace MovieTicketSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Cinema cinema = new Cinema("IMAX Cinema");

            cinema.OpenCinema();

            Ticket standard = new StandardTicket("Avengers", 100, 1, "A5");
            Ticket vip = new VIPTicket("Batman", 150, 2, 50);
            Ticket imax = new IMAXTicket("Interstellar", 200, 3, true);

            cinema.AddTicket(standard);
            cinema.AddTicket(vip);
            cinema.AddTicket(imax);

            cinema.PrintAllTickets();

            Console.WriteLine($"\nTotal Tickets Created: {Ticket.GetTotalTickets()}");

            cinema.CloseCinema();

            Console.ReadLine();
        }
    }
}