using System;

namespace SkyStream
{
    public class TowerSecurity
    {
        // Fields [><><}
        private string controllerProfile;
        private string accessCode;
        private int accessLevel;
        private bool terminalLocked;

        // Properties [><><}
        public string ControllerProfile
        {
            get { return controllerProfile; }
            set { controllerProfile = value; }
        }

        public string AccessCode
        {
            get { return accessCode; }
            set { accessCode = value; }
        }

        public int AccessLevel
        {
            get { return accessLevel; }
            set { accessLevel = value; }
        }

        public int FailedAttempts
        {
            get { return FailedAttempts; }
            set { FailedAttempts = value; }
        }

        // Constructor [><><}
        public TowerSecurity(string profile, string code)
        {
            controllerProfile = profile;
            accessCode = code;
            accessLevel = 1; 
            terminalLocked = false;
            FailedAttempts = 0;
        }

        // Methods [><><}

        // AuthoriseTerminal method checks if the provided profile and code match the stored credentials.
        // If they do, access is granted; otherwise, access is denied. After three failed attempts, the terminal locks automatically.
        public bool AuthoriseTerminal(string inputProfile, string inputCode)
        {

            inputCode = inputCode.Trim();
            inputProfile = inputProfile.Trim();

            if (terminalLocked)
            {
                Console.WriteLine("Terminal is locked.");
                return false;
            }

            if (inputProfile == controllerProfile && inputCode == accessCode)
            {
                FailedAttempts = 0;
                Console.WriteLine("Access Granted.");
                return true;
            }

            FailedAttempts++;
            Console.WriteLine("Access Denied.");

            if (failedAttempts >= 3)
            {
                LockTerminal();
            }

            return false;
        }

        // ResetAccessCode method allows the controller to update the access code for the terminal.
        public void ResetAccessCode(string newCode)
        {
            accessCode = newCode;
            Console.WriteLine("Access code updated.");
        }

        // LockTerminal method locks the terminal, preventing further access attempts until it is unlocked.
        public void LockTerminal()
        {
            terminalLocked = true;
            Console.WriteLine("Terminal locked.");
        }

        // UnlockTerminal method unlocks the terminal, allowing access attempts to resume and resetting the failed attempts counter.
        public void UnlockTerminal()
        {
            terminalLocked = false;
            FailedAttempts = 0;
            Console.WriteLine("Terminal unlocked.");
        }

        // ViewSecurityLog method displays the current security status of the terminal, including the controller profile,
        // access level, number of failed attempts, and whether the terminal is locked.
        public void ViewSecurityLog()
        {
            Console.WriteLine("=== Security Log ===");
            Console.WriteLine($"Controller Profile: {controllerProfile}");
            Console.WriteLine($"Access Level: {accessLevel}");
            Console.WriteLine($"Failed Attempts: {FailedAttempts}");
            Console.WriteLine($"Terminal Locked: {terminalLocked}");
        }
    }
}
