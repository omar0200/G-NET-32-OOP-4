using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_32_OOP_4.MovieBooking
{
    internal class StandardTicket : Ticket

    {
        public string _seatnumber { get; set; }
        public StandardTicket(string seatnumber, int ticketid,decimal pricetax,string movieName) : base( ticketid, pricetax,movieName)
        {
            _seatnumber = seatnumber;
        }
        public override void printticket(Ticket t)
        {
            Console.WriteLine($"Movie Name is {MovieName} , Ticket ID is #{_ticketid}, " +
                $" PriceAfterTax is {PriceAfterTax} , and Seat Number is {_seatnumber}");
        }
    }
}
