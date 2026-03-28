
// Part 1


/* Q1:

a) Problems:
1. Fields (Owner, Balance) are public : no encapsulation.
2. No validation : Balance can become negative or invalid.

b) Fix:
 Make fields private.
 Use properties with validation.
 Control access to Balance (no direct modification).

c) Why public fields are bad:
 No control over data.
 No validation.
 Breaks encapsulation.
 Makes code harder to maintain.
*/


/* Q2:

Difference between field and property:

 Field:
   Simple variable.
   Usually private.
   No logic.

 Property:
   Has get/set.
   Can contain validation logic.
   Used for controlled access.

Yes, a property can contain logic.

Example of read-only property:
public double TotalPrice
{
    get { return price * quantity; }
}
*/


/* Q3:

a) this[int index] is called an Indexer.
 It allows the object to be accessed like an array.

b) If someone writes register[10] = "Ali";
 It will throw IndexOutOfRangeException.

Safer version:
get
{
    if (index >= 0 && index < names.Length)
        return names[index];
    return null;
}

c) Yes, a class can have multiple indexers.
Example:
 One indexer by int (index)
 Another by string (name)
*/


/* Q4:

a) static keyword:
 Belongs to the class, not the object.
 Shared among all instances.

Difference:
 static : one shared value.
non-static : each object has its own value.

b) Can static method access Item directly?
 No.
 Because Item is non-static and belongs to an instance.
*/

using System;

namespace oop_02
{
    class Program
    {
        static void Main()
        {
            Cinema cinema = new Cinema();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Enter data for Ticket {i + 1}:");

                Ticket t = new Ticket();

                Console.Write("Movie Name: ");
                t.MovieName = Console.ReadLine();

                Console.Write("Type (0=Standard,1=VIP,2=IMAX): ");
                t.Type = (TicketType)int.Parse(Console.ReadLine());

                Console.Write("Seat Row: ");
                char row = char.Parse(Console.ReadLine());

                Console.Write("Seat Number: ");
                int number = int.Parse(Console.ReadLine());

                t.Seat = new SeatLocation { Row = row, Number = number };

                Console.Write("Price: ");
                t.Price = double.Parse(Console.ReadLine());

                cinema.AddTicket(t);
                Console.WriteLine();
            }

            Console.WriteLine("\n========== All Tickets ==========");

            for (int i = 0; i < 3; i++)
            {
                var t = cinema[i];

                if (t != null)
                {
                    Console.WriteLine($"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | Seat: {t.Seat.Row}-{t.Seat.Number} | Price: {t.Price} | After Tax: {t.PriceAfterTax}");
                }
            }

            Console.WriteLine("\n========== Search ==========");
            Console.Write("Enter movie name: ");
            string search = Console.ReadLine();

            var result = cinema.GetByMovieName(search);

            if (result != null)
                Console.WriteLine($"Found: Ticket #{result.TicketId} | {result.MovieName}");
            else
                Console.WriteLine("Not Found");

            Console.WriteLine("\n========== Statistics ==========");
            Console.WriteLine("Total Tickets Sold: " + Ticket.GetTotalTicketsSold());

            Console.WriteLine("Booking Ref 1: " + BookingHelper.GenerateBookingReference());
            Console.WriteLine("Booking Ref 2: " + BookingHelper.GenerateBookingReference());

            double discount = BookingHelper.CalcGroupDiscount(5, 80);
            Console.WriteLine("Group Discount: " + discount);
        }
    }
}
