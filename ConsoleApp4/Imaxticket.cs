using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class Imaxticket: Ticket
    {
        public bool Is3D { get; set; }
        public Imaxticket(string name, decimal price, bool is3D) : base(name, price)
        {
            Is3D = is3D;
        }
        public override decimal calculatePrice()
        {
         
                return price * 1.14m;
            
        }
    }
}
