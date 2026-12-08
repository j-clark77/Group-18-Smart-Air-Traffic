using System;

namespace SkyStream
{
    public class RunwayLights
    {
        public class RunwayLights
        {
            // Private fields [><><}
            private bool lightsActive;
            private int illuminationLevel;

            // Public properties [><><}
            public bool LightsActive
            {
                get { return lightsActive; }
                set { lightsActive = value; }
            }

            public int IlluminationLevel
            {
                get { return illuminationLevel; }
                set { illuminationLevel = value; }
            }

            // Constructor [><><}
            public RunwayLights()
            {
                lightsActive = false;
                illuminationLevel = 0;
            }

            // Methods [><><}

            // ToggleLights method switches the state of the runway lights between active and inactive.
            public void ToggleLights()
            {
                LightsActive = !LightsActive;
            }

            // ActivateEmergencyLighting method sets the runway lights to active and sets the illumination level to maximum (100).
            public void ActivateEmergencyLighting()
            {
                LightsActive = true;
                IlluminationLevel = 100;
            }

            // AdjustBrightness method allows the user to set the illumination level of the runway lights.
            // The level is constrained between 0 and 100.
            public void AdjustBrightness(int level)
            {
                if (level < 0) level = 0;
                if (level > 100) level = 100;
                IlluminationLevel = level;
            }

            // RunDiagnostics method outputs the current state of the runway lights,
            // including whether they are active and their illumination level.
            public void RunDiagnostics()
            {
                Console.WriteLine($"Lights Active: {LightsActive}");
                Console.WriteLine($"Illumination Level: {IlluminationLevel}");
            }
        }
    }
}