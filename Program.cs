using System;

namespace C50_GSat_OOP02
{
    public struct DeliveryAddress
    {
        public string city;
        public string street;
        public int BuildingNumber;

        public DeliveryAddress(string City, string Street, int buildingNumber)
        {
            city = City;
            street = Street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"{street} {BuildingNumber}, {city}";
        }
    }

    public class Shipment
    {
        private string trackingCode;
        private string description;
        private int weight;
        private decimal deliveryFee;

        public DeliveryAddress Destination { get; set; }

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Tracking code cannot be null or empty");
                else
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Description cannot be null or empty");
                else
                    description = value;
            }
        }

        public int Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
                else
                    Console.WriteLine("Weight must be greater than zero");
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value >= 0)
                    deliveryFee = value;
                else
                    Console.WriteLine("Delivery fee cannot be negative");
            }
        }

        public decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5); }
        }

        public Shipment()
        {
            trackingCode = string.Empty;
            description = string.Empty;
            weight = 1;
            deliveryFee = 0;
            Destination = new DeliveryAddress();
        }

        public Shipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            DeliveryFee = newFee;
        }

        public void PrintShipment()
        {
            Console.WriteLine($"Type: {GetType().Name} | Code: {TrackingCode} | Description: {Description} | " +
                              $"Weight: {Weight} | DeliveryFee: {DeliveryFee} | Destination: {Destination.GetFullAddress()} | " +
                              $"EstimatedCost: {EstimatedCost}");
        }
    }

    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }

    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
                else
                    Console.WriteLine("Extra fee must be greater than or equal to 0");
            }
        }

        public new decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, int weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public new void PrintShipment()
        {
            Console.WriteLine($"Type: {GetType().Name} | Code: {TrackingCode} | Description: {Description} | " +
                              $"Weight: {Weight} | DeliveryFee: {DeliveryFee} | ExtraFee: {ExtraFee} | " +
                              $"Destination: {Destination.GetFullAddress()} | EstimatedCost: {EstimatedCost}");
        }
    }

    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Destination country cannot be null, empty, or whitespace");
                else
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    Console.WriteLine("Customs fee must be greater than or equal to 0");
            }
        }

        public new decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + CustomsFee; }
        }

        public InternationalShipment(
            string trackingCode,
            string description,
            int weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public new void PrintShipment()
        {
            Console.WriteLine($"Type: {GetType().Name} | Code: {TrackingCode} | Description: {Description} | " +
                              $"Weight: {Weight} | DeliveryFee: {DeliveryFee} | Country: {DestinationCountry} | " +
                              $"CustomsFee: {CustomsFee} | Destination: {Destination.GetFullAddress()} | " +
                              $"EstimatedCost: {EstimatedCost}");
        }
    }

    public class DeliveryCenter
    {
        private Shipment[] shipments;
        private int count;

        public string CenterName { get; set; }

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment[20];
            count = 0;
        }

        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];
                return null;
            }
            set
            {
                if (index >= 0 && index < count)
                    shipments[index] = value;
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < count; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }
                return null;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || count >= 20)
                return false;

            shipments[count] = shipment;
            count++;
            return true;
        }

        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[count - 1] = null;
                    count--;
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        {
            Console.WriteLine($"\n--- All Shipments in {CenterName} ---");
            if (count == 0)
            {
                Console.WriteLine("No shipments found.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Program.PrintShipmentByType(shipments[i]);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            #region question1

            //a) What is the difference between a class and a struct?
            // A class is a reference type, while a struct is a value type. This means that when you create an instance of a class, it is stored on the heap and accessed through a reference, while an instance of a struct is stored on the stack and accessed directly, classes support inheritance and polymorphism, while structs do not.
            //b) Why are classes more suitable than structs for large applications?
            //because they support inheritance and polymorphism, which allows for code reuse and flexibility, classes can have constructors which can help manage resources and memory more effectively. Structs are better suited for small, lightweight data structures that do not require the overhead of a class.

            #endregion

            #region question2

            //a) Which class is the parent class?
            //shipment

            //b) Which class is the child class?
            //ExpressShipment

            //c) What members are inherited by ExpressShipment?
            //ExpressShipment inherits the TrackingCode property

            //d) Why is inheritance better than duplicating the same code in multiple classes?
            //Inheritance allows for code reuse and reduces duplication, making the code easier to maintain and modify

            #endregion

            #region part 2

            #region 1. Create DeliveryCenter
            Console.Write("Enter Delivery Center Name: ");
            string centerName = Console.ReadLine();
            DeliveryCenter center = new DeliveryCenter(centerName);
            #endregion

            #region 2. Create and Read Shipments
            Console.WriteLine("\nEnter Standard Shipment data:");
            StandardShipment standard = ReadStandardShipment();

            Console.WriteLine("\nEnter Express Shipment data:");
            ExpressShipment express = ReadExpressShipment();

            Console.WriteLine("\nEnter International Shipment data:");
            InternationalShipment international = ReadInternationalShipment();
            #endregion

            #region 3. Add Shipments to DeliveryCenter
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);
            #endregion

            #region 4. Print All Shipments
            center.PrintAllShipments();
            #endregion

            #region 5. Search Shipment by Tracking Code Indexer
            Console.Write("\nEnter tracking code to search: ");
            string searchCode = Console.ReadLine();
            Shipment found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine("\nShipment Found:");
                PrintShipmentByType(found);
            }
            else
            {
                Console.WriteLine("\nShipment not found.");
            }
            #endregion

            #region 6. Remove Shipment and Print Remaining
            Console.Write("\nEnter tracking code to remove: ");
            string removeCode = Console.ReadLine();
            bool isRemoved = center.RemoveShipment(removeCode);
            Console.WriteLine(isRemoved ? "Shipment removed successfully." : "Shipment not found.");

            center.PrintAllShipments();
            #endregion

            #endregion
        }

        #region Helper Methods
        public static void PrintShipmentByType(Shipment shipment)
        {
            if (shipment is ExpressShipment express)
            {
                express.PrintShipment();
            }
            else if (shipment is InternationalShipment international)
            {
                international.PrintShipment();
            }
            else if (shipment != null)
            {
                shipment.PrintShipment();
            }
        }

        static (string code, string desc, int weight, decimal fee, DeliveryAddress address) ReadBaseData()
        {
            Console.Write("Tracking Code: ");
            string code = Console.ReadLine();

            Console.Write("Description: ");
            string desc = Console.ReadLine();

            Console.Write("Weight: ");
            int weight = int.Parse(Console.ReadLine());

            Console.Write("Delivery Fee: ");
            decimal fee = decimal.Parse(Console.ReadLine());

            Console.Write("City: ");
            string city = Console.ReadLine();

            Console.Write("Street: ");
            string street = Console.ReadLine();

            Console.Write("Building Number: ");
            int buildingNumber = int.Parse(Console.ReadLine());

            DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
            return (code, desc, weight, fee, address);
        }

        static StandardShipment ReadStandardShipment()
        {
            var data = ReadBaseData();
            return new StandardShipment(data.code, data.desc, data.weight, data.fee, data.address);
        }

        static ExpressShipment ReadExpressShipment()
        {
            var data = ReadBaseData();
            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.Parse(Console.ReadLine());

            return new ExpressShipment(data.code, data.desc, data.weight, data.fee, data.address, extraFee);
        }

        static InternationalShipment ReadInternationalShipment()
        {
            var data = ReadBaseData();
            Console.Write("Destination Country: ");
            string country = Console.ReadLine();

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.Parse(Console.ReadLine());

            return new InternationalShipment(data.code, data.desc, data.weight, data.fee, data.address, country, customsFee);
        }
        #endregion
    }
}