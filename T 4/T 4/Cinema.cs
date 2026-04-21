using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace T_4
{
    class Cinema
    {
        private Ticket[] tickets = new Ticket[20];
        private int count = 0;

        public void AddTicket(Ticket t)
        {
            if (count < 20)
                tickets[count++] = t;
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n========== All Tickets ==========\n");

            for (int i = 0; i < count; i++)
            {
                tickets[i].PrintTicket();
                Console.WriteLine();
            }
        }
    }
}
