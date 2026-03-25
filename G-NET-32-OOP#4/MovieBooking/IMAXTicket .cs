using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_32_OOP_4.MovieBooking
{
    internal class IMAXTicket : Ticket
    {
        public bool _is3d { get; set; }
        public IMAXTicket( int ticketid, decimal pricetax, string movieName,bool is3d) : base(ticketid, pricetax, movieName)
        {
            _is3d = is3d;
        }
        public override void printticket(Ticket t)
        {
            Console.WriteLine($"Movie Name is {MovieName} , Ticket ID is #{_ticketid}, " +
                $"and PriceAfterTax is {PriceAfterTax}  IS3D {_is3d}");
        }
    }
}
