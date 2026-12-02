using OOP_Session02;
#region Question 1

//a) What is the difference between a class and a struct?
// A class is a reference type, while a struct is a value type. This means that when you create an instance of a class, it is stored on the heap and accessed through a reference, whereas an instance of a struct is stored on the stack and contains the actual data. Additionally, classes support inheritance and polymorphism, while structs do not.
//b) Why are classes more suitable than structs for large applications?
// Classes are more suitable for large applications because they provide better support for object-oriented programming principles such as inheritance, polymorphism, and encapsulation. This allows for more flexible and reusable code. Structs, being value types, are limited in their capabilities and are generally used for small data structures that do not require the overhead of a class. 
#endregion

#region Question 2
//a) Which class is the parent class?
//b) Which class is the child class?
// In this case , Shipment is the parent class and ExpressShipment is the child class.
//c) What members are inherited by ExpressShipment?
//TrackingCode member is inherited by ExpressShipment from Shipment class.
//d) Why is inheritance better than duplicating the same code in multiple classes?
// Inheritance is better than duplicating the same code in multiple classes because it promotes code reusability and maintainability. By using inheritance, common functionality can be defined in a base class and shared among derived classes,  If the same code were duplicated across multiple classes, any changes would need to be made in each class individually.


#endregion



DeliveryCenter center = new DeliveryCenter();

Console.Write("Enter Delivery Center Name: ");
center.CenterName = Console.ReadLine();

Console.WriteLine("Enter Standard Shipment Details:");
StandardShipment standardShipment = ReadStandardShipment();

Console.WriteLine("Enter Express Shipment Details:");
ExpressShipment expressShipment = ReadExpressShipment();

Console.WriteLine("Enter International Shipment Details:");
InternationalShipment internationalShipment = ReadInternationalShipment();

center.AddShipment(standardShipment);
center.AddShipment(expressShipment);
center.AddShipment(internationalShipment);
Console.WriteLine("==========================================================");
Console.WriteLine("All Shipments:");
center.PrintAllShipments();

Console.WriteLine("==========================================================");
Console.Write("Enter Tracking Code to search: ");
string searchCode = Console.ReadLine();
Shipment foundShipment = center[searchCode];

if (foundShipment != null)
{
    Console.WriteLine("Shipment Found:");
    foundShipment.PrintShipment();
}
else
{
    Console.WriteLine("Shipment not found.");
}

Console.Write("Enter Tracking Code to remove: ");
string removeCode = Console.ReadLine();
bool isRemoved = center.RemoveShipment(removeCode);

if (isRemoved)
{
    Console.WriteLine("Shipment removed successfully.");
}
else
{
    Console.WriteLine("Shipment not found.");
}
Console.WriteLine("==========================================================");
Console.WriteLine("Remaining Shipments:");
center.PrintAllShipments();


static DeliveryAddress ReadAddress()
{
    Console.Write("Building Number: ");
    int buildingNumber = int.Parse(Console.ReadLine());

    Console.Write("Street: ");
    string street = Console.ReadLine();

    Console.Write("City: ");
    string city = Console.ReadLine();

    return new DeliveryAddress(buildingNumber, street, city);
}

static StandardShipment ReadStandardShipment()
{
    Console.Write("Tracking Code: ");
    string trackingCode = Console.ReadLine();

    Console.Write("Description: ");
    string description = Console.ReadLine();

    Console.Write("Weight: ");
    int weight = int.Parse(Console.ReadLine());

    Console.Write("Delivery Fee: ");
    double deliveryFee = double.Parse(Console.ReadLine());

    DeliveryAddress destination = ReadAddress();

    return new StandardShipment(trackingCode, description, weight, deliveryFee, destination);
}

static ExpressShipment ReadExpressShipment()
{
    Console.Write("Tracking Code: ");
    string trackingCode = Console.ReadLine();

    Console.Write("Description: ");
    string description = Console.ReadLine();

    Console.Write("Weight: ");
    int weight = int.Parse(Console.ReadLine());

    Console.Write("Delivery Fee: ");
    double deliveryFee = double.Parse(Console.ReadLine());

    Console.Write("Extra Fee: ");
    decimal extraFee = decimal.Parse(Console.ReadLine());

    DeliveryAddress destination = ReadAddress();

    return new ExpressShipment(extraFee, trackingCode, description, weight, deliveryFee, destination);
}

static InternationalShipment ReadInternationalShipment()
{
    Console.Write("Tracking Code: ");
    string trackingCode = Console.ReadLine();

    Console.Write("Description: ");
    string description = Console.ReadLine();

    Console.Write("Weight: ");
    int weight = int.Parse(Console.ReadLine());

    Console.Write("Delivery Fee: ");
    double deliveryFee = double.Parse(Console.ReadLine());

    Console.Write("Destination Country: ");
    string destinationCountry = Console.ReadLine();

    Console.Write("Customs Fee: ");
    decimal customsFee = decimal.Parse(Console.ReadLine());

    DeliveryAddress destination = ReadAddress();

    return new InternationalShipment(destinationCountry, customsFee, trackingCode, description, weight, deliveryFee, destination);
}
