using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace G_NET_32_OOP_4.MovieBooking
{
    internal class Ticket
    {
        private decimal _price;
        protected int _ticketid;
        private decimal _pricetax;

        public string MovieName { get; set; }
        public decimal PriceAfterTax
        {
            get { return _price + (_price * _pricetax); }

        }
        public decimal price
        {
            get;
            set { if (value > 0) price = value; }
        }

        public int TicketId
        {
            get { return _ticketid; }
        }
        public Ticket(int ticketid, decimal pricetax, string movieName)
        {
           
           _ticketid = ticketid;
            _pricetax = pricetax;
            MovieName = movieName;
        }
        public decimal setPrice(decimal price)
        {
            return _price = price;
        }
        public decimal setPrice(decimal price, decimal multiplier)
        {
            return _price = price * multiplier;

            
        }

        public virtual void printticket(Ticket t )
        {
            Console.WriteLine($"Movie Name is {MovieName} , Ticket ID is {_ticketid}, " +
                $"and PriceAfterTax is {PriceAfterTax} ");
        }
     
        //public override string ToString() => $"Moviename > {MovieName}, price > {PriceAfterTax}"; 
    }
}
