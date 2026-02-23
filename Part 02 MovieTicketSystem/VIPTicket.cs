using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieTicketSystem
{
    public class VIPTicket : Ticket
    {
        public decimal ServiceFee { get; set; }

        public VIPTicket(string movieName, decimal price, int ticketId, decimal serviceFee)
            : base(movieName, price, ticketId)
        {
            ServiceFee = serviceFee;
            Price += serviceFee;
        }

        public override string ToString()
        {
            return base.ToString() + $" | VIP Service Fee: {ServiceFee:C}";
        }
    }
}