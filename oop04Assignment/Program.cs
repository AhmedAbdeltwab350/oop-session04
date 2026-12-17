namespace oop04Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part 01 

            /*
            Q1 - Abstraction

            a) What is Abstraction in Object-Oriented Programming?

            Abstraction means hiding unnecessary implementation details
            and showing only the important features of an object.

            For example, when we use a car, we use the steering wheel
            and pedals without needing to know exactly how the engine works.


            b) Why is abstraction considered one of the four pillars of OOP?

            Abstraction is one of the four pillars because it helps us
            reduce complexity and focus on what an object does instead
            of how it does it.

            It also makes code easier to understand, maintain, and reuse.


            Q2 - Abstract Classes vs. Interfaces

            a) What is the difference between an Abstract Class and an Interface?

            An abstract class is a class that cannot be used to create
            objects directly. It can contain normal methods, properties,
            fields, constructors, and abstract methods.

            An interface is a contract that tells a class which methods
            or properties it must implement.

            An abstract class can contain both implemented and abstract
            members, while an interface mainly defines a set of required
            members.


            b) When would you choose an Interface instead of an Abstract Class?

            We choose an interface when different classes need to share
            the same behavior or contract, even if they are not related
            through inheritance.

            For example, different shipment types can all implement
            ITrackable because they must provide tracking information.


            c) Can a class inherit from multiple abstract classes?
               Can it implement multiple interfaces?

            No. In C#, a class can inherit from only one class,
            including an abstract class.

            Yes. A class can implement multiple interfaces.

            For example:
            class StandardShipment : Shipment, ITrackable, IInsurable

            */



            #endregion

            #region Part 02

            // Create delivery addresses.

            DeliveryAddress egyptAddress1 = new DeliveryAddress(
                "Tahrir Street",
                "Cairo",
                "Egypt"
            );

            DeliveryAddress egyptAddress2 = new DeliveryAddress(
                "Nasr City",
                "Cairo",
                "Egypt"
            );

            DeliveryAddress germanyAddress = new DeliveryAddress(
                "Berlin Street",
                "Berlin",
                "Germany"
            );


            // a. Create one StandardShipment.

            StandardShipment standard = new StandardShipment(
                "SH001",
                "Laptop",
                10m,
                45m,
                egyptAddress1
            );


            // b. Create one ExpressShipment.

            ExpressShipment express = new ExpressShipment(
                "SH002",
                "Documents",
                10m,
                20m,
                egyptAddress2,
                30m
            );


            // c. Create one InternationalShipment.

            InternationalShipment international = new InternationalShipment(
                "SH003",
                "Package",
                10m,
                160m,
                germanyAddress
            );


            // Create DeliveryCenter.

            DeliveryCenter deliveryCenter = new DeliveryCenter();


            // d. Add all shipments to the DeliveryCenter.

            deliveryCenter.AddShipment(standard);
            deliveryCenter.AddShipment(express);
            deliveryCenter.AddShipment(international);


            // e. Print all shipment details.

            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================");

            deliveryCenter.PrintAllShipments();


            // f. Print tracking status of every shipment.

            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Tracking Status");
            Console.WriteLine("==========================================");

            deliveryCenter.PrintTrackingStatuses();


            // Create DeliveryReport object.

            DeliveryReport report = new DeliveryReport();


            // g and i. Store shipment objects in an IInsurable[]
            // array and print their insurance costs.

            IInsurable[] insurableShipments =
            {
            standard,
            express,
            international
        };


            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Insurance");
            Console.WriteLine("==========================================");


            foreach (IInsurable shipment in insurableShipments)
            {
                report.PrintInsurance(shipment);
            }


            // h. Store shipment objects in an ITrackable[]
            // array and print their tracking statuses.

            ITrackable[] trackableShipments =
            {
            standard,
            express,
            international
        };


            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("ITrackable Interface Array");
            Console.WriteLine("==========================================");


            foreach (ITrackable shipment in trackableShipments)
            {
                report.PrintShipment(shipment);
            }


            Console.WriteLine();
            Console.WriteLine("==========================================");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
            Console.WriteLine("==========================================");


            Console.ReadKey();
        }
            #endregion

    }
    
}
