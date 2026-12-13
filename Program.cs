using System;
namespace task1B
{
    public class Flight
    {
        private string flightCode;
        public string destination { get; set; }
        private int availableSeats;
        public int setcount { get; set; }
        public int AvailableSeats
        {
            get { return availableSeats; }
            set
            {
                if (value > 0)
                {
                    availableSeats = value;
                }
                else
                {
                    value = 0;
                }
            }
        }
        public string FlightCode { get; set; } 
      
        
        public bool bookSeat(int setcount)
        {
            if (availableSeats >= setcount)
            {
                availableSeats -= setcount;
                printsummary();
                Console.WriteLine("================================");
                return true;

            }
            else
            {
                Console.WriteLine("Not enough seats available.");
                Console.WriteLine("================================");
                return false;
            }
           
        }

        public void printsummary()
        {
            Console.WriteLine($"Flight Code: {flightCode}\nDestination: {destination}\nSeats Count: {setcount}");
        }
        public Flight(string flightCode, string destination, int availableSeats)
        {
            this.flightCode = flightCode;
            this.destination = destination;
            this.availableSeats = availableSeats;

        }    

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Flight flight1 = new Flight("FL123", "New York", 20);
            flight1.bookSeat(30);

            Flight flight2 = new Flight("FL223", "Germany", 50);
            flight2.bookSeat(30);
        }
    }
}
