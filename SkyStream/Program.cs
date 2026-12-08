using System;

namespace SkyStream
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SkyStream Tower OS ===");

            try
            {
                TowerSecurity security = new TowerSecurity("Controller1", "Flight123");

                Console.Write("Enter Controller Profile: ");
                string profile = Console.ReadLine() ?? "";

                Console.Write("Enter Access Code: ");
                string code = Console.ReadLine() ?? "";

                if (!security.AuthoriseTerminal(profile, code))
                {
                    Console.WriteLine("Access Denied. Terminal Locked.");
                    return;
                }

                Console.WriteLine("Radar Terminal Unlocked.");
                LoadRadarDashboard();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Fatal error: {ex.Message}");
            }
        }

        static void LoadRadarDashboard()
        {
            AltitudeSensor sensor = new AltitudeSensor("Radar_North");
            FlightLogger logger = new FlightLogger();

            while (true)
            {
                Console.WriteLine("\n1. Record Flight Altitude");
                Console.WriteLine("2. View Average Altitude");
                Console.WriteLine("3. View Airspace Logs");
                Console.WriteLine("4. Exit");
                Console.Write("Select Option: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Please enter a number.");
                    continue;
                }

                try
                {
                    switch (choice)
                    {
                        case 1:
                            Console.Write("Enter Altitude (FT): ");

                            if (!int.TryParse(Console.ReadLine(), out int altitude))
                            {
                                Console.WriteLine("Invalid Altitude.");
                                break;
                            }

                            sensor.ReadTelemetry(altitude);
                            logger.LogFlight($"Altitude tracked: {altitude} FT");
                            break;

                        case 2:
                            Console.WriteLine(
                                $"Average Altitude tracked: {sensor.CalculateAverageAltitude()} FT");
                            break;

                        case 3:
                            logger.PrintFlightRecord();
                            break;

                        case 4:
                            return;

                        default:
                            Console.WriteLine("Invalid terminal choice.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Operation failed: {ex.Message}");
                }
            }
        }
    }
}
