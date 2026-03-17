using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Standerticke :Ticket
    {
        public string SEat { get; set; }
      public Standerticke(string name, decimal price, string seat) : base(name, price)
        {
           SEat = seat;
        }
        public override decimal calculatePrice()
        {
            return price*1.14m;
        }
    }
}
