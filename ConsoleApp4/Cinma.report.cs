using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public partial class Cinema
        {
        public void printTickets()
        {
            foreach (var t in tickets)
            { Console.WriteLine($"Ticket Name: {t.name}, Price: {t.calculatePrice()}"); }





        }
    }
}
