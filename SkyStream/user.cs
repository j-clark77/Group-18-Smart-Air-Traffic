
using System;

namespace SkyStream
{
    internal class User
    {
        // Private fields
        private int userID;
        private string userName;
        private string contactInfo;
        private int clearanceLevel;

        // Public properties

   
        public int UserID
        {
            get { return userID; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(value), "User ID must be positive.");

                userID = value;
            }
        }

      
        public string UserName
        {
            get { return userName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Username cannot be empty.");

                userName = value;
            }
        }

       
        public string ContactInfo
        {
            get { return contactInfo; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException(
                        "Contact information cannot be empty.");

                contactInfo = value;
            }
        }

      
        public int ClearanceLevel
        {
            get { return clearanceLevel; }
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(
                        nameof(value), "Clearance level must be positive.");

                clearanceLevel = value;
            }
        }

        // Constructor

        public User(int userID, string userName,
                    string contactInfo, int clearanceLevel)
        {
            UserID = userID;
            UserName = userName;
            ContactInfo = contactInfo;
            ClearanceLevel = clearanceLevel;
        }

        // Methods

      
        public void DisplayUserInfo()
        {
            Console.WriteLine($"User ID: {UserID}");
            Console.WriteLine($"User Name: {UserName}");
            Console.WriteLine($"Contact Info: {ContactInfo}");
            Console.WriteLine($"Clearance Level: {ClearanceLevel}");
        }

       
        public void UpdateContactInfo(string newContactInfo)
        {
            ContactInfo = newContactInfo;
        }

       
        public void UpdateClearanceLevel(int newClearanceLevel)
        {
            ClearanceLevel = newClearanceLevel;
        }
    }
}
