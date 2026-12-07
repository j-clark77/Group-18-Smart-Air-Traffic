using System;
using System.Collections.Generic;
using System.IO;

namespace SkyStream
{
    public class FlightLogger
    {
        // Private attributes
        private static List<string> airspaceHistory;
        private static int totalEntries;

        // Public properties
        public static List<string> AirspaceHistory
        {
            get { return airspaceHistory; }
        }

        public int TotalEntries
        {
            get { return totalEntries; }
        }

        // Constructor
        public FlightLogger()
        {
            if (airspaceHistory == null)
            {
                airspaceHistory = new List<string>();
                totalEntries = 0;
            }
        }

        // Adds a new flight record
        public void LogFlight(string flightNote)
        {
            airspaceHistory.Add(flightNote);
            totalEntries++;
        }

        // Displays all stored flight records
        public void PrintFlightRecord()
        {
            Console.WriteLine("\n--- Secure Airspace History ---");

            if (airspaceHistory.Count == 0)
            {
                Console.WriteLine("No flight records available.");
            }
            else
            {
                foreach (string note in airspaceHistory)
                {
                    Console.WriteLine(note);
                }
            }

            Console.WriteLine("Total entries: " + totalEntries);
        }

        // Removes all flight records
        public void ClearLogs()
        {
            airspaceHistory.Clear();
            totalEntries = 0;

            Console.WriteLine("All flight logs have been cleared.");
        }

        // Exports flight records to a text file
        public void ExportLogs()
        {
            try
            {
                File.WriteAllLines("FlightLogs.txt", airspaceHistory);

                Console.WriteLine("Flight logs exported successfully.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("Error exporting logs: " + ex.Message);
            }
        }

        // Searches for a flight record using a keyword
        public void SearchRecord(string keyword)
        {
            bool found = false;

            Console.WriteLine("\n--- Search Results ---");

            foreach (string note in airspaceHistory)
            {
                if (note.ToLower().Contains(keyword.ToLower()))
                {
                    Console.WriteLine(note);
                    found = true;
                }
            }

            if (found == false)
            {
                Console.WriteLine("No matching flight records found.");
            }
        }
    }
}