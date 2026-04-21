using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_4
{
    class StandardTicket : Ticket
    {
        public string SeatNumber { get; set; }

        public StandardTicket(string name, decimal price, string seat)
            : base(name, price)
        {
            SeatNumber = seat;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"  Seat: {SeatNumber}");
        }
    }
}
