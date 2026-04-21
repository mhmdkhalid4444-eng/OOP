using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_4
{
    class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string name, decimal price, bool is3D)
            : base(name, price)
        {
            Is3D = is3D;
        }

        public override void PrintTicket()
        {
            base.PrintTicket();
            Console.WriteLine($"  IMAX 3D: {(Is3D ? "Yes" : "No")}");
        }
    }
}
