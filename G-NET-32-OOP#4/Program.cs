using G_NET_32_OOP_3;
using G_NET_32_OOP_4.MovieBooking;

namespace G_NET_32_OOP_4
{
    
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions
            #region Question 1 
            /*
             * static binding means that method call is done at compilation time meanwhile dynamic binding 
             * is done at runtime 
             */
            #endregion


            #region Question 2 
            /* 
             * method overloading is making same function name with different parameters number or  different typs
             * method overriding is different implementation for method is already inhierted 
             */
            #endregion

            #region Question 3
            /*
             *keywords are : virtual , override
             *virtual makes base function editable 
             *override is the fire trigger for edit on function
             */
            #endregion
            #endregion

            static void ProcessTicket(Ticket t)
            {
                t.printticket(t);
            }

            Cinema c = new Cinema();    
            c.OpenCinema();
            StandardTicket st = new StandardTicket("d04",1,0.5m,"BO7A");
            st.setPrice(200);
            VIPTicket vp = new VIPTicket(2,.1m,"3OKAL",30.00m , true);
            vp.setPrice(3,100);
            IMAXTicket IMT = new IMAXTicket(3, 0.9m, "TT7", false);
            IMT.setPrice(500);
            c.addticket(st);
            c.addticket(vp);
            c.addticket(IMT);
            c.printalltickets();
            ProcessTicket(vp);  
            c.CloseCinema();

        }
    }
}
