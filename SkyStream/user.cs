using System;
using System.Collections.Generic;
using System.Text;

namespace SkyStream 
{
    internal class user 
    {
        // private fields
        private int userID;
        private string userName;
        private int contactInfo;
        private int clearanceLevel;


        // public properties
        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }
        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }
        public int ContactInfo
        {
            get { return contactInfo; }
            set { contactInfo = value; }
        }
        public int ClearanceLevel
        {
            get { return clearanceLevel; }
            set { clearanceLevel = value; }
        }

        // constructor
        public user(int userID, string userName, int contactInfo, int clearanceLevel)
        {
            this.userID = userID;
            this.userName = userName;
            this.contactInfo = contactInfo;
            this.clearanceLevel = clearanceLevel;
        }

        // methods 
        
        public void DisplayUserInfo()
        {
            Console.WriteLine($"User ID: {userID}");
            Console.WriteLine($"User Name: {userName}");
            Console.WriteLine($"Contact Info: {contactInfo}");
            Console.WriteLine($"Clearance Level: {clearanceLevel}");
        }
        public void UpdateContactInfo(int newContactInfo) 
        {
            contactInfo = newContactInfo;
        }

        public void UpdateClearanceLevel(int newClearanceLevel)
        {
            clearanceLevel = newClearanceLevel;
        }
    }
}