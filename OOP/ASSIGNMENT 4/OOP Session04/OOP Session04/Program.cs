#region THEORETICAL
#region Question1
//a) What is Abstraction in Object-Oriented Programming?
// Abstraction is a fundamental concept in Object-Oriented Programming (OOP) that focuses on hiding the complex implementation details of a system and exposing only the essential features or functionalities to the user. It allows developers to create simplified models of real-world entities, making it easier to manage and understand complex systems.
//b) Why is abstraction considered one of the four pillars of OOP?
// Abstraction is considered one of the four pillars of OOP because it enables developers to focus on the high-level design of a system without getting bogged down by the intricate details of its implementation. By providing a clear interface and hiding unnecessary complexity, abstraction promotes code reusability, maintainability, and scalability. It allows developers to work with objects and their behaviors without needing to understand the underlying code, leading to more efficient and effective software development.

#endregion


#region Question 2
//a) What is the difference between an Abstract Class and an Interface?
// An abstract class is a class that cannot be instantiated on its own and may contain both abstract methods (without implementation) and concrete methods (with implementation). It serves as a blueprint for other classes to inherit from. An interface, on the other hand, is a contract that defines a set of methods and properties that implementing classes must provide. Interfaces cannot contain any implementation details, only method signatures. The key difference is that abstract classes can have state (fields) and behavior (methods), while interfaces only define behavior without any state.However,interfaces now can have default implementation for methods from c#8+.
//b) When would you choose an Interface instead of an Abstract Class?
// You would choose an interface instead of an abstract class when you want to define a contract that multiple classes can implement, regardless of their position in the class hierarchy. Interfaces are ideal for defining capabilities that can be shared across unrelated classes, allowing for greater flexibility and decoupling in your design. If you need to provide a common set of methods that different classes must implement, or if you want to achieve multiple inheritance (since C# allows a class to implement multiple interfaces), using an interface is the preferred choice.
//c) Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
// In C#, a class cannot inherit from multiple abstract classes due to the single inheritance model. However, a class can implement multiple interfaces, allowing it to inherit behavior from multiple sources. This provides a way to achieve polymorphism and code reuse without the limitations of single inheritance. 
#endregion 
#endregion

using System;
using OOP_Session04;
using System;

namespace OOP_Session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
           
            StandardShipment standard = new StandardShipment("SH001", "Laptop", 5, 70);
            ExpressShipment express = new ExpressShipment(30m, "SH002", "Documents", 4, 50);
            InternationalShipment international = new InternationalShipment("Germany", 100m, "SH003", "Electronics", 12, 100);

            
            DeliveryCenter center = new DeliveryCenter { CenterName = "Delivery Center" };
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            
            Console.WriteLine("==========================================");
            Console.WriteLine("Delivery Center");
            Console.WriteLine("==========================================\n");
            center.PrintAllShipments();

            
            Console.WriteLine("==========================================\n");
            Console.WriteLine("Tracking Status\n");

            //ITrackable[] trackables = { standard, express, international };
            //foreach (ITrackable item in trackables)
            //{
            //    Console.WriteLine(item.GetTrackingStatus() + "\n");
            //}
            center.PrintTrackingStatuses();

            Console.WriteLine("==========================================\n");
            Console.WriteLine("Insurance\n");

            IInsurable[] insurables = { standard, express, international };
            //Console.WriteLine($"Standard Shipment Insurance : {insurables[0].CalculateInsurance():F2} EGP\n");
            //Console.WriteLine($"Express Shipment Insurance : {insurables[1].CalculateInsurance():F2} EGP\n");
            //Console.WriteLine($"International Shipment Insurance : {insurables[2].CalculateInsurance():F2} EGP\n");
            center.CalculateInsurance();
            Console.WriteLine("==========================================\n");
            Console.WriteLine("Interface Polymorphism Demonstrated Successfully.");
        }
    }
}