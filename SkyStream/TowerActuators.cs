
using System;

namespace SkyStream
{
    public class SensorNode
    {
        // Private attributes
        private string NodeID;
        private bool IsOnline;
        private int ErrorCount;

        // Public properties
        public string RadarID
        {
            get { return NodeID; }
            set { NodeID = value; }
        }

        public bool Online
        {
            get { return IsOnline; }
            set { IsOnline = value; }
        }

        public int Errors
        {
            get { return ErrorCount; }
            set { ErrorCount = value; }
        }

        // Constructor
        public SensorNode(string radarID)
        {
            NodeID = radarID;
            IsOnline = true;
            ErrorCount = 0;
        }

        // Read telemetry
        public virtual void ReadTelemetry()
        {
            Console.WriteLine("Reading sensor telemetry.");
        }

        // Check connection
        public void CheckConnection()
        {
            Console.WriteLine("Sensor online: " + IsOnline);
        }

        // Reconnect sensor
        public void Reconnect()
        {
            IsOnline = true;
            Console.WriteLine("Sensor reconnected.");
        }

        // Report fault
        public void ReportFault()
        {
            ErrorCount++;
            Console.WriteLine("Sensor fault reported.");
        }
    }
}
