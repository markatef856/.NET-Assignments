using OOP_Session02;
using OOP_Session03;
using System.Reflection;

#region Part 01 — Theoretical Questions

#region َQuestion1
//What is the difference between Method Overloading and Method Overriding?
//Method Overloading: When two or more methods in the same class have the same name but different parameters.
//Method Overriding: When a derived class provides a specific implementation of a method that is already defined in its base class.

//What is the difference between Static Binding and Dynamic Binding?
//Static Binding: The method to be called is determined at compile time based on the reference type.
//Dynamic Binding: The method to be called is determined at runtime based on the actual object type. 
#endregion

#region Question2

//What is the purpose of the sealed keyword when applied to a class?
// The sealed keyword is used to prevent a class from being inherited.
//What is the difference between a sealed class and a sealed method?
// A sealed class cannot be inherited, while a sealed method cannot be overridden in a derived class.
//Can a sealed method be overridden? Why?
// No, a sealed method cannot be overridden because it is marked as final and cannot be changed in derived classes. 
#endregion

#endregion


    Driver D1 = new Driver(2, "Ahmed Mohamed", "0152227855");
    DeliveryCenter Center1 = new DeliveryCenter();
    Center1.Driver = D1;
    StandardShipment Ship1 = new StandardShipment("SH001", "Laptop", 3, 80);
    ExpressShipment Ship2 = new ExpressShipment(30, "SH002", "Mobile Phone", 2, 60);
    InternationalShipment Ship3 = new InternationalShipment("Germany", 100, "SH003", "Television", 8, 120);
    Shipment[] shipmentsArray = { Ship1, Ship2, Ship3 };
    foreach (var Shipment in shipmentsArray)
    {
        Center1.AddShipment(Shipment);
    }
Console.WriteLine("\n=======================================================\n");
Console.WriteLine($"DELIVERY CENTER");
Console.WriteLine("\n=======================================================\n");
Console.WriteLine($"DRIVER: {D1.FullName}");
Console.WriteLine("\n\n-------------------------------------------------------\n");
Center1.PrintAllShipments();
    foreach (var Shipment in shipmentsArray)
    {
        DeliveryHelper.PrintShipmentDetails(Shipment);
    }

Console.WriteLine("==========================================\r\nPrinting Using DeliveryHelper...\r\nStandard Shipment Printed Successfully.\r\nExpress Shipment Printed Successfully.\r\nInternational Shipment Printed Successfully.\r\n==========================================\r\n");
Console.WriteLine("\n\n");
Console.WriteLine("Updating Weight...\n\n");
    Console.WriteLine($"original weight : {Ship1.Weight}\n\n");
    Ship1.UpdateWeight(5);
    Console.WriteLine($"Updated weight : {Ship1.Weight}\n\n");
    Ship1.UpdateWeight(5, 0.5);
    Console.WriteLine($"Updated weight with packing : {Ship1.Weight}\n\n");
Console.WriteLine("\n=======================================================\n");

Console.WriteLine("Printing Using Shipment[]...\r\n");

    foreach (var Shipment in shipmentsArray)
    {
        Shipment.PrintShipment();
    }
// Sealed Class: CompletedShipment can be instantiated, but inheriting from it causes Compile Error CS0509 ('cannot derive from sealed type CompletedShipment').
// Sealed Method: PriorityInternationalShipment overrides GenerateCustomsReport() as sealed, so any subclass trying to override it causes Compile Error CS0239.
