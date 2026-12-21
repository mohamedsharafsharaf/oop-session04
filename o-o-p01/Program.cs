
using System;
using System.Diagnostics.Contracts;
using System.Runtime.Intrinsics.X86;

namespace o_o_p01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Q1

            //A:
            //Abstraction is an OOP concept that hides unnecessary implementation details and shows only the essential features of an object.

            //B:
            //Because it reduces complexity, hides implementation details, and makes code easier to maintain and modify.

            //////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
            //Q2

            //A:
            //An abstract class provides a shared base with state, constructors, and optional default implementations for closely related types under single inheritance.
            // An interface defines a capability contract that unrelated classes or structs can implement in multiple combinations at once.
            // Abstract classes model "is-a" hierarchies and internal mechanics, while interfaces model "can-do" boundaries for decoupling and DI.
            // In short, use an abstract class to share code and state, and an interface to enforce behavior.

            //B:
            //We choose an Interface when different classes need to share the same behavior or contract without sharing a common base class.

            //C:
            //No, C# does not support multiple class inheritance.
            //Yes, a class can implement multiple interfaces.







            DeliveryAddress standardAddress =
                new DeliveryAddress("Cairo", "Nasr City", 10);

            DeliveryAddress expressAddress =
                new DeliveryAddress("Giza", "Haram", 20);

            DeliveryAddress internationalAddress =
                new DeliveryAddress("Berlin", "Main Street", 30);


            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                9m,
                50m,
                standardAddress
            );

            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Mobile",
                4m,
                50m,
                expressAddress,
                30m
            );

            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Electronics",
                8m,
                100m,
                internationalAddress,
                "Germany",
                120m
            );


       

            DeliveryCenter center = new DeliveryCenter("Main Center");

            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);


          

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            center.PrintAllShipments();


       

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            center.PrintTrackingStatuses();



            DeliveryReport report = new DeliveryReport();

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");

            Console.Write("Standard Shipment Insurance : ");
            report.PrintInsurance(standard);

            Console.Write("Express Shipment Insurance : ");
            report.PrintInsurance(express);

            Console.Write("International Shipment Insurance : ");
            report.PrintInsurance(international);



            ITrackable[] trackableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\n==========================================");
            Console.WriteLine("ITrackable Array");
            Console.WriteLine("==========================================");

            foreach (ITrackable shipment in trackableShipments)
            {
                Console.WriteLine(shipment.GetTrackingStatus());
            }



            IInsurable[] insurableShipments =
            {
                standard,
                express,
                international
            };

            Console.WriteLine("\n==========================================");
            Console.WriteLine("IInsurable Array");
            Console.WriteLine("==========================================");

            foreach (IInsurable shipment in insurableShipments)
            {
                Console.WriteLine(
                    $"Insurance Cost: {shipment.CalculateInsurance()} EGP"
                );
            }


            Console.WriteLine("\n==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine("==========================================");

            Console.ReadKey();
        }
    }
}
