using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Vipticket: Ticket
    {
        public bool Loong { get; set; }
        public double Fee { get; set; }
        public Vipticket(string name, decimal price, bool loong, double fee) : base(name, price)
        {
                Loong = loong;
            Fee = fee;
        }
        public override decimal calculatePrice()
        {
          
                return price * 1.14m;
        }
    }
}
