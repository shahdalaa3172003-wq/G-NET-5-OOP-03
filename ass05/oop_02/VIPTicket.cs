using oop_03;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_03
{
    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; } = 50;

        public VIPTicket(string movie, decimal price, bool lounge)
            : base(movie, price)
        {
            LoungeAccess = lounge;
        }

        public override string ToString()
        {
            return base.ToString() +
                $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee}";
        }
    }
}
