
// skapat ticketklass som ska ha 3 attributer eventname,place,seatnummer

namespace Konsertbiljett
{
    internal class Ticket
    {
        public string EventName;
        public string place;
        public int Seatnummer;

        // Metod som frågar anvandaren informationen 
        public void Readinfo()
        {
            Console.WriteLine("VAD HETER EVENTNAMNET ");
            EventName = Console.ReadLine();
            Console.WriteLine("VAD ligger platsen ");
            place = Console.ReadLine();
            Console.WriteLine(" vilken seatnumer ska du sitta  ");
           Seatnummer =Convert.ToInt32( Console.ReadLine());

        }

        // metod som skiver ut information om biljeten
        public void PrintTicket()
        {
            Console.WriteLine($" Event heter {EventName} den ligger {place} och seat nummer är {Seatnummer} ");
        }

    }
}
