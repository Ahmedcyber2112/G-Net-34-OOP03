using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketSystem
{
    public class Ticket
    {
        public string MovieName { get; }
        public decimal Price { get; protected set; }
        public int TicketId { get; }

        private static int totalTickets = 0;

        public Ticket(string movieName, decimal price, int ticketId)
        {
            MovieName = movieName;
            Price = price;
            TicketId = ticketId;

            totalTickets++;
        }

        public virtual string GetTicketInfo()
        {
            return $"ID: {TicketId} | Movie: {MovieName} | Price: {Price:C}";
        }

        public static int GetTotalTickets()
        {
            return totalTickets;
        }

        public override string ToString()
        {
            return GetTicketInfo();
        }
    }
}