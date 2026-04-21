using System;
using System.Collections.Generic;

#region Interfaces
//interface IPrintable
//{
//    void Print();
//}

//interface IBookable
//{
//    bool Book();
//    bool Cancel();
//    bool IsBooked { get; }
//}
#endregion

#region Base Ticket
//abstract class Ticket : IPrintable, IBookable, ICloneable
//{
//    private static int counter = 1;

//    public int Id { get; set; }
//    public string Movie { get; set; }
//    public double Price { get; set; }
//    public bool IsBooked { get; private set; }

//    public Ticket()
//    {
//        Id = counter++;
//    }

//    public virtual double GetPriceAfterTax()
//    {
//        return Price * 1.14;
//    }

//    public bool Book()
//    {
//        if (IsBooked) return false;
//        IsBooked = true;
//        return true;
//    }

//    public bool Cancel()
//    {
//        if (!IsBooked) return false;
//        IsBooked = false;
//        return true;
//    }

//    public abstract void Print();
//    public abstract object Clone();
//}
#endregion

#region Standard Ticket
//class StandardTicket : Ticket
//{
//    public string Seat { get; set; }

//    public override void Print()
//    {
//        Console.WriteLine($"[Ticket #{Id}] {Movie} | Standard | Seat: {Seat} | Price: {Price} | After Tax: {GetPriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
//    }

//    public override object Clone()
//    {
//        return new StandardTicket
//        {
//            Movie = this.Movie,
//            Price = this.Price,
//            Seat = this.Seat
//        };
//    }
//}
#endregion

#region VIP Ticket
//class VIPTicket : Ticket
//{
//    public bool Lounge { get; set; }
//    public double Fee { get; set; }

//    public override double GetPriceAfterTax()
//    {
//        return (Price + Fee) * 1.14;
//    }

//    public override void Print()
//    {
//        Console.WriteLine($"[Ticket #{Id}] {Movie} | VIP | Lounge: {Lounge} | Fee: {Fee} | Price: {Price} | After Tax: {GetPriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
//    }

//    public override object Clone()
//    {
//        return new VIPTicket
//        {
//            Movie = this.Movie,
//            Price = this.Price,
//            Lounge = this.Lounge,
//            Fee = this.Fee
//        };
//    }
//}
#endregion

#region IMAX Ticket
//class IMAXTicket : Ticket
//{
//    public bool Is3D { get; set; }

//    public override void Print()
//    {
//        Console.WriteLine($"[Ticket #{Id}] {Movie} | IMAX | 3D: {Is3D} | Price: {Price} | After Tax: {GetPriceAfterTax()} | Booked: {(IsBooked ? "Yes" : "No")}");
//    }

//    public override object Clone()
//    {
//        return new IMAXTicket
//        {
//            Movie = this.Movie,
//            Price = this.Price,
//            Is3D = this.Is3D
//        };
//    }
//}
#endregion

#region Cinema
//class Cinema
//{
//    private List<IPrintable> tickets = new List<IPrintable>();

//    public void Open() => Console.WriteLine("=== Cinema Opened ===");
//    public void Close() => Console.WriteLine("=== Cinema Closed ===");

//    public void AddTicket(IPrintable t)
//    {
//        tickets.Add(t);
//    }

//    public void PrintAll()
//    {
//        Console.WriteLine("--- All Tickets ---");
//        foreach (var t in tickets)
//            t.Print();
//    }
//}
#endregion

#region Helper
//static class BookingHelper
//{
//    public static void PrintAll(IPrintable[] items)
//    {
//        Console.WriteLine("--- BookingHelper.PrintAll ---");
//        foreach (var item in items)
//            item.Print();
//    }
//}
#endregion

class Program
{

    static void Main()
    {
        //Cinema c = new Cinema();

        #region Open Cinema
        //c.Open();
        #endregion

        #region Standard Ticket Input
        //Console.WriteLine("Enter Standard Ticket Data:");

        //Console.Write("Movie: ");
        //string m1 = Console.ReadLine();

        //Console.Write("Price: ");
        //double p1 = double.Parse(Console.ReadLine());

        //Console.Write("Seat: ");
        //string seat = Console.ReadLine();

        //var t1 = new StandardTicket
        //{
        //    Movie = m1,
        //    Price = p1,
        //    Seat = seat
        //};

        //Console.Write("Book ticket? (y/n): ");
        //if (Console.ReadLine().ToLower() == "y")
        //    t1.Book();
        #endregion

        #region VIP Ticket Input
        //Console.WriteLine("\nEnter VIP Ticket Data:");

        //Console.Write("Movie: ");
        //string m2 = Console.ReadLine();

        //Console.Write("Price: ");
        //double p2 = double.Parse(Console.ReadLine());

        //Console.Write("Lounge (true/false): ");
        //bool lounge = bool.Parse(Console.ReadLine());

        //Console.Write("Extra Fee: ");
        //double fee = double.Parse(Console.ReadLine());

        //var t2 = new VIPTicket
        //{
        //    Movie = m2,
        //    Price = p2,
        //    Lounge = lounge,
        //    Fee = fee
        //};

        //Console.Write("Book ticket? (y/n): ");
        //if (Console.ReadLine().ToLower() == "y")
        //    t2.Book();
        #endregion

        #region IMAX Ticket Input
        //Console.WriteLine("\nEnter IMAX Ticket Data:");

        //Console.Write("Movie: ");
        //string m3 = Console.ReadLine();

        //Console.Write("Price: ");
        //double p3 = double.Parse(Console.ReadLine());

        //Console.Write("3D (true/false): ");
        //bool is3D = bool.Parse(Console.ReadLine());

        //var t3 = new IMAXTicket
        //{
        //    Movie = m3,
        //    Price = p3,
        //    Is3D = is3D
        //};

        //Console.Write("Book ticket? (y/n): ");
        //if (Console.ReadLine().ToLower() == "y")
        //    t3.Book();
        #endregion

        #region Add & Print
        //c.AddTicket(t1);
        //c.AddTicket(t2);
        //c.AddTicket(t3);

        //c.PrintAll();
        #endregion

        #region Clone Test
        //Console.WriteLine("\n--- Clone Test ---");

        //var clone = (VIPTicket)t2.Clone();

        //Console.Write("Enter new movie for clone: ");
        //clone.Movie = Console.ReadLine();

        //Console.Write("Original : ");
        //t2.Print();

        //Console.Write("Clone    : ");
        //clone.Print();
        #endregion

        #region Cancel Ticket
        //Console.WriteLine("\n--- Cancel Ticket 1 ---");
        //t1.Cancel();
        //t1.Print();
        #endregion

        #region Helper Print
        //BookingHelper.PrintAll(new IPrintable[] { t1, t2, t3 });
        #endregion

        #region Close Cinema
        //c.Close();
        #endregion
    }
}