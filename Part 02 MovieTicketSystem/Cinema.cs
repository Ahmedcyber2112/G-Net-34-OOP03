using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MovieTicketSystem
{
    public class Cinema
    {
        public string CinemaName { get; }
        private List<Ticket> tickets;

        public Cinema(string cinemaName)
        {
            CinemaName = cinemaName;
            tickets = new List<Ticket>();
        }

        public void AddTicket(Ticket ticket)
        {
            if (tickets.Count < 20)
            {
                tickets.Add(ticket);
            }
            else
            {
                Console.WriteLine("Cinema is full!");
            }
        }

        public void PrintAllTickets()
        {
            Console.WriteLine($"\nTickets in {CinemaName}:");
            foreach (var ticket in tickets)
            {
                Console.WriteLine(ticket);
            }
        }

        public void OpenCinema()
        {
            Console.WriteLine($"{CinemaName} is now OPEN 🎬");
        }

        public void CloseCinema()
        {
            Console.WriteLine($"{CinemaName} is now CLOSED 🔒");
        }
    }
}