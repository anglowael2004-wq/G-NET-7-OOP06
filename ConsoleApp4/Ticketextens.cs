using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal static class Ticketextens
    {
        public static string GetTicketInfo(this Ticket ticket)
        {
            return $"Ticket Name: {ticket.name}, Price: {ticket.price:C}";
        }
        public static decimal GetFinalPrice(this Ticket[] tickets)
        {
            decimal total = 0;
            foreach(var t in tickets)
                {
                total += t.calculatePrice();
            }
            return total;
        }
    }
}
