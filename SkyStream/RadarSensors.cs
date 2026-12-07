
using System;

namespace SkyStream
{
    public class AltitudeSensor : SensorNode
    {
        public int CurrentAltitude;
        public int ReadingCount;
        public int TotalAltitude;
        public int HighestAltitude;
        public int LowestAltitude;

        public AltitudeSensor(string radarID) : base(radarID)
        {
            CurrentAltitude = 0;
            ReadingCount = 0;
            TotalAltitude = 0;
            HighestAltitude = 0;
            LowestAltitude = 0;
        }

        // Read altitude telemetry
        public void ReadTelemetry(int altitudeFt)
        {
            CurrentAltitude = altitudeFt;
            ReadingCount++;
            TotalAltitude += altitudeFt;

            if (ReadingCount == 1)
            {
                HighestAltitude = altitudeFt;
                LowestAltitude = altitudeFt;
            }
            else
            {
                if (altitudeFt > HighestAltitude)
                {
                    HighestAltitude = altitudeFt;
                }

                if (altitudeFt < LowestAltitude)
                {
                    LowestAltitude = altitudeFt;
                }
            }

            Console.WriteLine("Altitude reading: " + CurrentAltitude);
        }

        // Calculate average altitude
        public double CalculateAverageAltitude()
        {
            if (ReadingCount == 0)
                return 0;

            return (double)TotalAltitude / ReadingCount;
        }

        // Reset readings
        public void ResetReadings()
        {
            CurrentAltitude = 0;
            ReadingCount = 0;
            TotalAltitude = 0;
            HighestAltitude = 0;
            LowestAltitude = 0;
        }

        // Calibrate sensor
        public void CalibrateSensor()
        {
            CurrentAltitude = 0;
            Console.WriteLine("Altitude sensor calibrated.");
        }

        // Detect altitude warning
        public void DetectAltitudeWarning()
        {
            if (CurrentAltitude > 10000)
            {
                Console.WriteLine("Altitude warning detected!");
            }
            else
            {
                Console.WriteLine("Altitude is within normal limits.");
            }
        }
    }
}
