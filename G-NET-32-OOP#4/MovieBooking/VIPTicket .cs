using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_32_OOP_4.MovieBooking
{
    internal class VIPTicket : Ticket 
    {
        public bool _LoungeAccess { get; set; }
        public decimal _Service { get; set; }
        public VIPTicket(int ticketid, decimal pricetax, string movieName ,decimal ServiceFee,bool loungeAccess) : base(ticketid, pricetax, movieName)
        {
            _Service = ServiceFee;
            _LoungeAccess = loungeAccess;
        }
        public override void printticket(Ticket t)
        {
            Console.WriteLine($"Movie Name is {MovieName} , Ticket ID is #{_ticketid}, " +
                $" PriceAfterTax is {PriceAfterTax} , Lounge Access is {_LoungeAccess} , Service Fee is {_Service}");
        }
    }
}
