#region PART 01
#region Question1
//a) What happens when a DeliveryAddress variable is copied into another variable and the copy is modified?

// When a DeliveryAddress variable is copied into another variable, a new instance of the DeliveryAddress object is created. This means that the original and the copy are two separate objects in memory. If the copy is modified, it will not affect the original DeliveryAddress variable, as they are independent of each other. Any changes made to the copy will only apply to that specific instance, leaving the original instance unchanged.

//b) What happens when a Customer variable is copied into another variable and one variable modifies the object?
// This one is a bit different. When a Customer variable is copied into another variable, both variables reference the same Customer object in memory. Therefore, if one of the variables modifies the object, the change will be reflected in both variables since they point to the same instance. In this case, modifying the object through one variable will affect the other variable as well. 
#endregion

#region Question2
//a) Identify at least three problems with this design from an encapsulation perspective
//All fields are public, so any code can modify them directly
//Negative weights or delivery fees can be assigned easily.
//Fields can be changed at any time without restrictions.

//b) How can private fields and public properties improve this design ?
//Hide data and prevent direct access, Provide controlled access using get and set, allowing validation. 

#endregion


#endregion


#region Question01
//DeliveryAddress address1 = new(32, "Abdelnasser street", "Moharram bek");
//DeliveryAddress address2 = address1;
//address2.buildingNumber = 45;
//address1.GetfullAddress();
//address2.GetfullAddress();
//struct DeliveryAddress
//{
//    public string Street;
//    public string City;
//    public int buildingNumber;
//    public DeliveryAddress(int BuildingNumber, string street, string city)
//    {
//        buildingNumber = BuildingNumber;
//        Street = street;
//        City = city;
//    }
//    public void GetfullAddress()
//    {
//        Console.WriteLine($" {buildingNumber} ,{Street}, {City}");
//    }
//}
#endregion

#region REST OF THE ASSIGNMENT

DeliveryCenter deliverycenter = new DeliveryCenter();
for (int i = 1; i < 4; i++)
{
    Console.WriteLine($"\nEnter data for Shipment {i}");

    Console.Write("Tracking Code: ");
    string trackingCode = Console.ReadLine();

    Console.Write("Description: ");
    string description = Console.ReadLine();

    Console.Write("Weight: ");
    int weight = int.Parse(Console.ReadLine());

    Console.Write("Delivery Fee: ");
    double deliveryFee = double.Parse(Console.ReadLine());

    Console.Write("Street: ");
    string street = Console.ReadLine();

    Console.Write("City: ");
    string city = Console.ReadLine();

    Console.Write("Building Number: ");
    int buildingNumber = int.Parse(Console.ReadLine());

    DeliveryAddress address = new DeliveryAddress(buildingNumber, street, city);

    Shipment shipment = new Shipment(
        trackingCode,
        description,
        weight,
        deliveryFee,
        address
    );

    if (deliverycenter.AddShipment(shipment))
        Console.WriteLine("shipment added succesfully");
    else
        Console.WriteLine("the center is full");
}

Console.WriteLine("\n===== All Shipments =====");

for (int i = 0; i < 3; i++)
{
    Shipment shipment = deliverycenter[i];

    if (shipment != null)
    {
        Console.WriteLine($"\nShipment {i + 1}");
        Console.WriteLine($"Tracking Code: {shipment.TrackingCode}");
        Console.WriteLine($"Description: {shipment.Description}");
        Console.WriteLine($"Weight: {shipment.Weight}");
        Console.WriteLine($"Delivery Fee: {shipment.DeliveryFee}");
        Console.WriteLine($"Destination: {shipment.Destination.City}");
        Console.WriteLine($"Estimated Cost: {shipment.EstimatedCost}");
    }
}
Console.Write("\nEnter Tracking Code to search: ");
string searchCode = Console.ReadLine();
Shipment foundShipment = deliverycenter[searchCode];

if (foundShipment != null)
{
    Console.WriteLine("\n-------- Shipment Found ----------");
    Console.WriteLine($"Tracking Code: {foundShipment.TrackingCode}");
    Console.WriteLine($"Description: {foundShipment.Description}");
    Console.WriteLine($"Weight: {foundShipment.Weight}");
    Console.WriteLine($"Delivery Fee: {foundShipment.DeliveryFee}");
    Console.WriteLine($"Estimated Cost: {foundShipment.EstimatedCost}");
}
else
{
    Console.WriteLine("Shipment not found.");
}

Console.WriteLine("------ Struct copy test --------");

DeliveryAddress address1 =
    new DeliveryAddress(15, "Tahrir Street", "Cairo");

DeliveryAddress address2 = address1;


address2.Street = "MakramEbeid street";
address1.GetfullAddress();
address2.GetfullAddress();



public class Shipment
{
    #region PrivateFields
    private string _TrackingCode;
    private string _Description;
    private int _Weight;
    private double _DeliveryFee;

    private DeliveryAddress _Destination;
    #endregion

    #region PublicProperties
    public string TrackingCode
    {
        get
        {
            return _TrackingCode;
        }
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("TrackingCode cannot be null, empty, or whitespace.");
            }
            else
            {
                _TrackingCode = value;
            }

        }
    }
    public string Description
    {
        get
        {
            return _Description;
        }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                Console.WriteLine("Description cannot be null, empty, or whitespace.");
            }
            else
            {
                _Description = value;
            }

        }
    }
    public int Weight
    {
        get
        {
            return _Weight;
        }
        set
        {
            if (value < 0)
            {
                Console.WriteLine("Weight must be greater than 0");
            }
            else
            {
                _Weight = value;
            }
        }
    }
    public double DeliveryFee
    {
        get
        {
            return _DeliveryFee;
        }
        private set
        {
            if (value < 0)
            {
                Console.WriteLine("DeliveryFee must be greater than 0");
            }
            else
            {
                _DeliveryFee = value;
            }
        }
    }


    public DeliveryAddress Destination
    {
        get
        {
            return _Destination;
        }
        set
        {
            _Destination = value;
        }
    }
    public int EstimatedCost
    {
        get
        {
            return (int)_DeliveryFee + (_Weight * 5);
        }
    }
    #endregion

    #region Constructors
    public Shipment(string trackingCode)

    {
        Description = "Unknown";
        Weight = 1;
        DeliveryFee = 50;
        this.TrackingCode = trackingCode;
        Destination = default(DeliveryAddress);
    }
    public Shipment(string trackingCode, string description, int weight, double deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }


    #endregion

    #region Methods
    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee < 0)
        {
            Console.WriteLine("DeliveryFee must be greater than 0");
        }
        else
        {
            DeliveryFee = (double)newFee;
        }
    }
    public void PrintShipment()
    {
        Console.WriteLine("Shipment Details:".ToUpper());
        Console.WriteLine($"TrackingCode: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight}");
        Console.WriteLine($"DeliveryFee: {DeliveryFee}");
        Console.WriteLine($"EstimatedCost: {EstimatedCost}");
        Console.Write("Destination: ");
        Destination.GetfullAddress();
    }
    #endregion


}

public class DeliveryCenter
{
    private Shipment[] shipments = new Shipment[10];

    public Shipment this[int index]
    {
        get
        {
            if (index >= 0 && index <= 9)
                return shipments[index];
            else
                return null;
        }
        set
        {
            if (index >= 0 && index <= 9)
                shipments[index] = value;
        }
    }
    public Shipment this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    return shipments[i];
                }
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] == null)
                shipments[i] = shipment;
            else
                continue;
            return true;
        }
        return false;
    }

}


public struct DeliveryAddress
{
    public string Street;
    public string City;
    public int buildingNumber;
    public DeliveryAddress(int BuildingNumber, string street, string city)
    {
        buildingNumber = BuildingNumber;
        Street = street;
        City = city;
    }
    public void GetfullAddress()
    {
        Console.WriteLine($" {buildingNumber} ,{Street}, {City}");
    }
} 
#endregion