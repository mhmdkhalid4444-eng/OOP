using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_4
{
    class Ticket
    {
        private static int counter = 0;

        public int TicketId { get; }
        public string MovieName { get; set; }

        protected decimal price;
        public decimal Price => price;

        public Ticket(string name, decimal price)
        {
            MovieName = name;
            SetPrice(price);
            TicketId = ++counter;
        }

        public decimal PriceAfterTax => price * 1.14m;

        public void SetPrice(decimal p)
        {
            Console.WriteLine($"Setting price directly: {p}");
            price = p;
        }

        public void SetPrice(decimal basePrice, decimal multiplier)
        {
            decimal result = basePrice * multiplier;
            Console.WriteLine($"Setting price with multiplier: {basePrice} x {multiplier} = {result}");
            price = result;
        }

        
        public virtual void PrintTicket()
        {
            Console.WriteLine($"Ticket #{TicketId} | {MovieName} | Price: {price} EGP | After Tax: {PriceAfterTax:F2} EGP");
        }
    }
}