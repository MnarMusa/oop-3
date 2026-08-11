using System;
using System.Collections.Generic;
using System.Text;

namespace oop_3
{
    public class PriorityInternationalShipment : InternationalShipment
    {
        public int FastTrackPriorityCode { get; set; }

        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee, int priorityCode)
            : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
        {
            FastTrackPriorityCode = priorityCode;
        }

        public sealed override void GenerateCustomsReport()
        {
            Console.WriteLine($"[PRIORITY Customs Report] Priority Code: {FastTrackPriorityCode} | Country: {DestinationCountry} | Fee: {CustomsFee} EGP");
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Priority Code         : {FastTrackPriorityCode}");
        }
    }
}
