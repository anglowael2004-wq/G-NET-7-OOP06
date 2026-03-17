using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    public abstract class Ticket
    {
        public string name { get; set; }
        public decimal price { get; set; }
        public bool isbooked { get;  private set; }
        public Ticket(string name, decimal price)
        {
            this.name = name;
            this.price = price;
           
        }
        public abstract decimal calculatePrice();
        public virtual void book()
        {
            
            
                isbooked = true;
               
        }
        public void cancel()
        {
           
            
                isbooked = false;
            
        }
    }
}
