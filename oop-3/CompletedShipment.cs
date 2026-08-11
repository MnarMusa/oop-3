using System;
using System.Collections.Generic;
using System.Text;

namespace oop_3
{
    public sealed class CompletedShipment : Shipment
    {
        public DateTime CompletionDate { get; private set; }

        public CompletedShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, DateTime completionDate)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CompletionDate = completionDate;
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Completed Shipment\n");
            base.PrintShipment();
            Console.WriteLine($"Completion Date : {CompletionDate:yyyy-MM-dd HH:mm:ss}");
        }
    }
}
