
//  Part 1 

// Q1: Relationships

// a) Composition
// Departments depend on University (lifecycle bound).

// b) Association
// Driver uses Car without ownership.

// c) Inheritance
// Dog is a type of Animal.

// d) Aggregation
// Players exist independently of Team.

// e) Dependency
// Method temporarily uses Logger.


// Q2: Access Modifiers & Sealed

// a) Protected member:
// Accessible in derived class (even in different assembly).
// Not accessible via object instance outside.

// b) Difference:
// protected internal : same assembly OR derived class
// private protected : same assembly AND derived class only

// c) sealed:
// sealed class : cannot be inherited
// sealed method : cannot be overridden

// d) Object creation:
// Yes, sealed class can be instantiated (only prevents inheritance)

using oop_03;
using System;

namespace oop_03
{
    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema("VOX");

            cinema.OpenCinema();

            Ticket t1 = new StandardTicket("Inception", 120, "A-5");
            Ticket t2 = new VIPTicket("Avengers", 200, true);
            Ticket t3 = new IMAXTicket("Dune", 180, false);

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\nTotal Tickets Created: " + Ticket.GetTotalTickets());

            cinema.CloseCinema();
        }

    }
}

