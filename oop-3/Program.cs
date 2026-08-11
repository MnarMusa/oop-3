namespace oop_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Driver driver = new Driver(1, "Ahmed Mohamed", "01000000000");
            DeliveryCenter center = new DeliveryCenter("Delivery Center", driver);
            DeliveryAddress address = new DeliveryAddress("Cairo", "Street", 1);

            StandardShipment std = new StandardShipment("SH001", "Laptop", 3.0m, 80m, address);
            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2.0m, 60m, address, 30m);
            InternationalShipment intl = new InternationalShipment("SH003", "Television", 8.0m, 120m, address, "Germany", 100m);

            center.AddShipment(std);
            center.AddShipment(exp);
            center.AddShipment(intl);

          
            center.PrintAllShipments();

            Console.WriteLine("\nPrinting Using DeliveryHelper...\n");
            DeliveryHelper.PrintShipmentDetails(std);
            DeliveryHelper.PrintShipmentDetails(exp);
            DeliveryHelper.PrintShipmentDetails(intl);

            
            Console.WriteLine("==========================================\n");
            Console.WriteLine("Updating Weight...\n");
            Console.WriteLine($"Original Weight : {std.Weight} KG\n");

            std.UpdateWeight(5.0m);
            Console.WriteLine($"Updated Weight : {std.Weight} KG\n");

            std.UpdateWeight(5.0m, 0.5m);
            Console.WriteLine($"Updated Weight After Packing : {std.Weight} KG\n");

           
            Console.WriteLine("==========================================\n");
            Console.WriteLine("Printing Using Shipment[]...\n");

            Shipment[] shipments = new Shipment[] { std, exp, intl };

            foreach (var item in shipments)
            {
                if (item is StandardShipment)
                    Console.WriteLine("Standard Shipment...\n");
                else if (item is ExpressShipment)
                    Console.WriteLine("Express Shipment...\n");
                else if (item is InternationalShipment)
                    Console.WriteLine("International Shipment...\n");
            }

            Console.WriteLine("==========================================");
        }
    }
}
