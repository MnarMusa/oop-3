using System;
using System.Collections.Generic;
using System.Text;

namespace oop_3
{
    public class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; } = "Unknown";
        public string PhoneNumber { get; set; } = "0000000000";

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;

            if (!string.IsNullOrWhiteSpace(fullName))
            {
                FullName = fullName;
            }

            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                PhoneNumber = phoneNumber;
            }
        }

        public void PrintDriverInfo()
        {
            Console.WriteLine($"Driver ID: {DriverId} | Name: {FullName} | Phone: {PhoneNumber}");
        }
    }
}
