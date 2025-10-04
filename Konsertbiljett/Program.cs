using System.Diagnostics.Metrics;

namespace Konsertbiljett
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Klass Ticket med EventName, Place, SeatNumber.
            //ReadInfo() frågar användaren efter värden.
            //PrintTicket() skriver ut en liten biljett i konsolen:

            // Nu vi skapar objet av klassen ticket och skriver ut svarta boxen 

            Ticket ticket1 = new Ticket();
            ticket1.Readinfo();
            ticket1.PrintTicket();
        }
    }
}
