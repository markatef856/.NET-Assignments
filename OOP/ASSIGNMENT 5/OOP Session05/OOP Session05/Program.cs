#region Part 01 — Theoretical Questions
#region Q1
//a) What happens when you assign one object variable to another object variable?
// Assigning one object variable to another copies the reference (memory address) rather than the object itself, so both variables point to and modify the exact same instance on the heap.
//b) Does assigning one object to another create a new object? Explain.
// No, assigning one object to another does not create a new object. It only copies the reference, so both variables refer to the same object in memory.
//c) What is the difference between copying an object and copying its reference?
// Copying an object creates a new instance of the object with the same values, while copying its reference only copies the memory address, meaning both variables point to the same object in memory.

#endregion
#region Q2
//a) What is a Shallow Copy?
// A shallow copy creates a new object, but instead of copying the objects that the original object references, it copies the references to those objects. This means that the new object and the original object share references to the same nested objects, so changes made to those nested objects will be reflected in both the original and the copied object.
//b) What is a Deep Copy?
// A deep copy creates a new object and recursively copies all objects that the original object references. This means that the new object and the original object do not share any references to nested objects, so changes made to those nested objects in one object will not affect the other.
//c) What happens to reference-type members when a Shallow Copy is created?
// When a shallow copy is created, the reference-type members of the original object are not duplicated; instead, the new object contains references to the same instances of those reference-type members. As a result, if you modify a reference-type member in either the original or the copied object, the change will be reflected in both objects since they share the same reference.
//d) What happens to reference-type members when a Deep Copy is created?
// When a deep copy is created, the reference-type members of the original object are also duplicated. This means that the new object has its own separate instances of those reference-type members. As a result, if you modify a reference-type member in either the original or the copied object, the change will not affect the other object since they do not share references to those members.
//e) Give one situation where Deep Copy would be safer than Shallow Copy.
// Deep Copy would be safer than Shallow Copy in situations where you want to ensure that changes made to the copied object do not affect the original object. For example, if you are working with a complex data structure that contains nested objects (like a tree or graph), and you want to create a copy of that structure to modify it without altering the original, using a deep copy would prevent unintended side effects on the original data.

#endregion
#region Q3
//a) What is a static field, and how is it different from an instance field?
// A static field belongs to the class itself rather than to any specific instance of the class. It is shared among all instances of the class. An instance field belongs to a specific instance of the class and has a separate value for each instance.
//b) What is a static method? Can a static method directly access instance members?
// A static method belongs to the class itself rather than to any specific instance of the class. It cannot directly access instance members because it does not have access to the `this` reference.
//c) What is a static constructor, and when is it executed?
// A static constructor is a special method that initializes static fields of a class before any instances of the class are created or any static members are accessed. It is executed automatically by the runtime before the first instance of the class is created or any static members are referenced.
//d) What is a static class? Can you create an object from a static class?
// A static class is a class that cannot be instantiated and can only contain static members. You cannot create an object from a static class because it is sealed and abstract.

#endregion

#endregion

using System;

namespace OOP_Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Smart Delivery Management System");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            // Static constructor triggers before first Shipment instantiation
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Creating Shipments...");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment s1 = new StandardShipment("SH001", "Books", 3, 50);
            s1.Destination = new DeliveryAddress(10, "Tahrir Street", "Cairo");
            Console.WriteLine("Standard Shipment Created");

            Shipment s2 = new ExpressShipment(25, "SH002", "Laptop", 2, 60);
            Console.WriteLine("Express Shipment Created");

            Shipment s3 = new InternationalShipment("Germany", 120, "SH003", "Camera", 8, 150);
            Console.WriteLine("International Shipment Created");

            Console.WriteLine();
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // Object Copying (Reference Assignment)
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Shipment assignedShipment = s1;
            Console.WriteLine($"Original Shipment : {s1.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedShipment.TrackingCode}");
            Console.WriteLine();
            Console.WriteLine($"Same Object : {ReferenceEquals(s1, assignedShipment)}");
            Console.WriteLine();

            // Shallow Copy
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Shallow Copy");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();

            Shipment shallowCopy = s1.ShallowCopy();
            Console.WriteLine($"Original Shipment Address : {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();

            Console.WriteLine("Changing copied shipment address...");
            shallowCopy.Destination.City = "Giza";
            Console.WriteLine();

            Console.WriteLine($"Original Shipment Address : {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(s1.Destination, shallowCopy.Destination)}");
            Console.WriteLine();

            // Reset s1 address back to Cairo before Deep Copy
            s1.Destination.City = "Cairo";

            // Deep Copy
            Console.WriteLine("----------------------------------------");
            Console.WriteLine("Deep Copy");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();

            Shipment deepCopy = s1.DeepCopy();
            Console.WriteLine($"Original Shipment Address : {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();

            Console.WriteLine("Changing copied shipment address...");
            deepCopy.Destination.City = "Giza";
            Console.WriteLine();

            Console.WriteLine($"Original Shipment Address : {s1.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopy.Destination.City}");
            Console.WriteLine();
            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(s1.Destination, deepCopy.Destination)}");
            Console.WriteLine();

            // Extension Methods
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Console.WriteLine(s1.GetSummary());
            Console.WriteLine(s2.GetSummary());
            Console.WriteLine(s3.GetSummary());
            Console.WriteLine();

            Console.WriteLine($"{s1.TrackingCode} Is Delivered : {s1.IsDelivered()}");
            Console.WriteLine($"{s3.TrackingCode} Is Delivered : {s3.IsDelivered()}");
            Console.WriteLine();

            // Tracking Status
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            s1.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            // Static Utilities
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            Console.WriteLine("----------------------------------------");
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}");
            Console.WriteLine();

            // Partial Method
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();
            Console.WriteLine();

            s1.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            // Assignment 04 DeliveryCenter check (optional per note at bottom of screenshot)
            DeliveryCenter center = new DeliveryCenter { CenterName = "Main Center" };
            center.AddShipment(s1);
            center.AddShipment(s2);
            center.AddShipment(s3);
            center.PrintAllShipments();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();
        }
    }
}