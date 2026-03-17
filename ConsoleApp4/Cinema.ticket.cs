using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public partial class Cinema
    {
        private List<Ticket> tickets= new List<Ticket>();
            public void AddTicket  (Ticket t)
            {
               tickets.Add(t);
        }
        public void open()
        {
            Console.WriteLine("Cinema is open");
        }
            public void close()
            {
                Console.WriteLine("Cinema is closed");
        }
    }
}
