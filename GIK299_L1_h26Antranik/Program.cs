using System.ComponentModel.Design;

namespace GIK299_L1_h26Antranik
{
    internal class Program
    {
        static void Main(string[] args)
        {

            bool keepGoing = true;

            while (keepGoing)
            {
                Console.WriteLine("Wind chill kalkylator!!");
                Console.WriteLine("gör en av 2 valen nedanför!");
                Console.Write("1. Beräkna wind chill-faktor\n2. Avsluta \nVälj: ");
                string choice = Console.ReadLine();

                // Hanterar menyvalet med en switch-sats
                switch (choice)
                {
                    case "1":
                        // Tar emot temperaturen från användaren.
                        double temperature;
                        Console.Write("Ange temperaturen i °C: ");
                        while (!double.TryParse(Console.ReadLine(), out temperature))
                        {
                            Console.Write("Ogiltigt värde. Ange temperaturen som ett tal: ");
                        }

                        // Frågar användaren vilken enhet den vill svara på km/h eller m/s.
                        Console.Write("Vilken enhet kommer du att besvara, (1) km/h eller (2) m/s? ");
                        string unit = Console.ReadLine();

                        // Ifall personen svarar något annat än 1 eller 2 får den en ny chans och skriva.
                        while (unit != "1" && unit != "2")
                        {
                            Console.Write("Ogiltigt val. Skriv 1 eller 2: ");
                            unit = Console.ReadLine();
                        }

                        // Det här gör så att rätt enhet visas i frågan beroende på användares svar.
                        if (unit == "1")
                        {
                            Console.Write("Ange vindhastighet i km/h: ");
                        }
                        else if (unit == "2")
                        {
                            Console.Write("Ange vindhastighet i m/s: ");
                        }

                        // Tar emot vindhastigheten från användaren.
                        double windSpeed;
                        while (!double.TryParse(Console.ReadLine(), out windSpeed))
                        {
                            Console.Write("Ogiltigt värde. Ange vindhastigheten som ett tal: ");
                        }

                        // Om användaren valde m/s räknas det om till km/h, eftersom formeln kräver km/h.
                        if (unit == "2")
                        {
                            windSpeed = windSpeed * 3.6;
                        }

                        // Vindhastigheten skrivs ut.
                        Console.WriteLine("Vindhastighet i km/h: " + windSpeed);

                        // Beräknar wind chill (WCT) med formeln. Math.Pow används för upphöjt till 0,16.

                        /* DEBUG : breakpoint på raden nedan.
                        Testvärden: T = -10 °C, V = 10 m/s
                        Autos/Locals före F10: windSpeed = 36, wct = 0
                        Autos/Locals efter F10: wct = -20,30
                        Reflektion: windSpeed var 36 eftersom programmet hade omvandlat
                        10 m/s till km/h innan formeln kördes. Om windSpeed hade visat 10
                        hade jag sett direkt att min if-sats för omvandlingen inte fungerade. */
                        double wct = 13.12 + 0.6215 * temperature - 11.37 * Math.Pow(windSpeed, 0.16) + 0.3965 * temperature * Math.Pow(windSpeed, 0.16);

                        // Skriver ut svaret från formeln.
                        Console.WriteLine($"Det känns som {wct.ToString("F1")} grader.");

                        // Klassificerar WCT-värdet med en if-else-kedja.
                        if (wct > -25)
                        {
                            Console.WriteLine("Det är kallt.");
                        }
                        else if (wct >= -35)
                        {
                            Console.WriteLine("Det är mycket kallt.");
                        }
                        else if (wct >= -60)
                        {
                            Console.WriteLine("Risk för frostskada.");
                        }
                        else
                        {
                            Console.WriteLine("Stor risk för frostskada.");
                        }
                        break;

                    case "2":
                        Console.WriteLine("Hejdå hoppas vi ser dig en annan gång!");
                        keepGoing = false;

                        break;

                    default:
                        Console.WriteLine("Valet är ogiltigt försök igen");

                        break;
                }
                Console.WriteLine();
            }
        }
    }
}