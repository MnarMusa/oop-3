using System;
using System.Collections.Generic;
using System.Text;

namespace oop_3
{
    public class DeliveryCenter
    {
        private Shipment?[] _shipments = new Shipment?[20];

        public string CenterName { get; set; }
        public Driver? CenterDriver { get; set; }

        public DeliveryCenter() : this("Delivery Center")
        {
        }

        public DeliveryCenter(string centerName, Driver? driver = null)
        {
            CenterName = string.IsNullOrWhiteSpace(centerName) ? "Delivery Center" : centerName;
            CenterDriver = driver;
        }

        public Shipment? this[int index]
        {
            get
            {
                if (index < 0 || index >= _shipments.Length)
                {
                    return null;
                }
                return _shipments[index];
            }
            set
            {
                if (index >= 0 && index < _shipments.Length)
                {
                    _shipments[index] = value;
                }
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                {
                    return null;
                }

                foreach (Shipment? shipment in _shipments)
                {
                    if (shipment == null)
                    {
                        continue;
                    }

                    if (shipment.TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                    {
                        return shipment;
                    }
                }

                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] == null)
                {
                    _shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }

        public bool RemoveShipment(string trackingCode)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
            {
                return false;
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null && _shipments[i]!.TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase))
                {
                    _shipments[i] = null;
                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine("==========================================");
            Console.WriteLine(CenterName);
            Console.WriteLine("==========================================\n");

            if (CenterDriver != null)
            {
                Console.WriteLine($"Driver : {CenterDriver.FullName}\n");
            }

            for (int i = 0; i < _shipments.Length; i++)
            {
                if (_shipments[i] != null)
                {
                    Console.WriteLine("------------------------------------------\n");
                    _shipments[i]!.PrintShipment();
                    Console.WriteLine();
                }
            }

            Console.WriteLine("==========================================");
        }
    }
}
