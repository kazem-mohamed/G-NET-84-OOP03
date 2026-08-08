#region Question 1
/*
a) Difference between a class and a struct:

   - A class is a reference type. Its object is stored on the heap, and variables
     hold references to that object. Copying a class variable copies the
     reference, so both variables point to the same object.

   - A struct is a value type. Its value is stored directly in the variable or
     inside the containing object. Copying a struct variable copies the whole
     value, so each variable has an independent copy.

   - Classes support inheritance, while structs cannot inherit from another
     struct or class.

b) Classes are more suitable than structs for large applications because large
   systems usually need inheritance, polymorphism, shared object identity, and
   controlled relationships between objects. Classes also avoid expensive copies
   when objects contain many fields, because only references are passed around.
*/
#endregion

#region Question 2
/*
a) The parent class is Shipment.

b) The child class is ExpressShipment.

c) ExpressShipment inherits all accessible members from Shipment, such as public
   and protected fields, properties, methods, and constructors' initialized
   state. Private members still exist inside the base part of the object, but
   they cannot be accessed directly from ExpressShipment.

d) Inheritance is better than duplicating code because common behavior is written
   once in the parent class and reused by child classes. This reduces repetition,
   makes maintenance easier, and keeps shared validation and business rules
   consistent across all shipment types.
*/
#endregion

#region Question 3
public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }
    public int BuildingNumber { get; set; }

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public readonly string GetFullAddress()
    {
        return $"{BuildingNumber} {Street}, {City}";
    }
}

public class Shipment
{
    private string trackingCode;
    private string description;
    private decimal weight;
    private decimal deliveryFee;

    public string TrackingCode
    {
        get => trackingCode;
        private set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tracking code cannot be empty.");

            trackingCode = value;
        }
    }

    public string Description
    {
        get => description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Description cannot be empty.");

            description = value;
        }
    }

    public decimal Weight
    {
        get => weight;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Weight must be greater than zero.");

            weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => deliveryFee;
        private set
        {
            if (value <= 0)
                throw new ArgumentException("Delivery fee must be greater than zero.");

            deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost => DeliveryFee + Weight * 5;

    public Shipment(string trackingCode)
        : this(
            trackingCode,
            "Unknown",
            1,
            50,
            new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    public Shipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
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

    #region Question 3 - Update the Shipment Class
    // EstimatedCost and PrintShipment are already declared 'virtual' (see above and
    // below) - they were introduced that way in Assignment 02 and are kept unchanged.
    // This section adds the overloaded weight-update methods.
    public void UpdateWeight(decimal newWeight)
    {
        Weight = newWeight;
    }

    public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
    {
        Weight = newWeight + extraPackingWeight;
    }
    #endregion

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Shipment Type: {GetType().Name}");
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight: {Weight} KG");
        Console.WriteLine($"Delivery Fee: {DeliveryFee} EGP");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
    }
}

#region Question 5 - Override EstimatedCost
// StandardShipment uses the inherited EstimatedCost calculation, unmodified.
// ExpressShipment.EstimatedCost and InternationalShipment.EstimatedCost already
// override it below as DeliveryFee + (Weight * 5) + ExtraFee / CustomsFee - this
// was already in place from Assignment 02 and matches the required formulas.
#endregion
#region Question 4 - Constructor Chaining
// StandardShipment, ExpressShipment, and InternationalShipment below already chain
// to the base Shipment constructor via base(...) instead of repeating its
// initialization code - this was already in place from Assignment 02 and is kept
// unchanged.
#endregion
public class StandardShipment : Shipment
{
    public StandardShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    #region Question 6 - Override PrintShipment()
    // StandardShipment has no additional fields beyond the base set, so its
    // override simply reuses the base printout.
    // ExpressShipment and InternationalShipment already override PrintShipment()
    // below (from Assignment 02) to append their own extra fields.
    public override void PrintShipment()
    {
        base.PrintShipment();
    }
    #endregion
}

public class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get => extraFee;
        set
        {
            if (value < 0)
                throw new ArgumentException("Extra fee cannot be negative.");

            extraFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + Weight * 5 + ExtraFee;

    public ExpressShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"Extra Fee: {ExtraFee} EGP");
    }
}

public class InternationalShipment : Shipment
{
    private string destinationCountry;
    private decimal customsFee;

    public string DestinationCountry
    {
        get => destinationCountry;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Destination country cannot be empty.");

            destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get => customsFee;
        set
        {
            if (value < 0)
                throw new ArgumentException("Customs fee cannot be negative.");

            customsFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + Weight * 5 + CustomsFee;

    public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        base.PrintShipment();
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee: {CustomsFee} EGP");
    }

    #region Question 11 - Sealed Method
    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"Customs Report - Tracking: {TrackingCode}, Destination: {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
    }
    #endregion
}

#region Question 11 - Sealed Method
public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination,
        string destinationCountry,
        decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
    {
    }

    // 'sealed override' - no class inheriting from PriorityInternationalShipment
    // can override GenerateCustomsReport() any further.
    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine($"[PRIORITY] Customs Report - Tracking: {TrackingCode}, Destination: {DestinationCountry}, Customs Fee: {CustomsFee} EGP");
    }
}
#endregion

#region Question 7 - Class Relationships
// Composition: every Shipment already owns exactly one DeliveryAddress through the
// 'Destination' property declared above. DeliveryAddress is a struct (value type),
// so its value is embedded directly inside the owning Shipment and cannot outlive
// it or be shared by reference - composition was already satisfied structurally
// from Assignment 02, no change was needed there.

// Aggregation: a Driver can exist independently of any DeliveryCenter. The
// DeliveryCenter class below gets a Driver property to hold a reference to one.
public class Driver
{
    public string DriverId { get; set; }
    public string FullName { get; set; }
    public string PhoneNumber { get; set; }

    public Driver(string driverId, string fullName, string phoneNumber)
    {
        DriverId = driverId;
        FullName = fullName;
        PhoneNumber = phoneNumber;
    }
}
#endregion

public class DeliveryCenter
{
    private const int Capacity = 20;
    private readonly Shipment[] shipments;

    public string CenterName { get; set; }

    #region Question 7 - Class Relationships
    public Driver Driver { get; set; }
    #endregion

    public DeliveryCenter(string centerName)
    {
        CenterName = string.IsNullOrWhiteSpace(centerName)
            ? throw new ArgumentException("Center name cannot be empty.")
            : centerName;
        shipments = new Shipment[Capacity];
    }

    public Shipment this[int index]
    {
        get
        {
            if (index < 0 || index >= shipments.Length)
                return null;

            return shipments[index];
        }
        set
        {
            if (index < 0 || index >= shipments.Length)
                return;

            shipments[index] = value;
        }
    }

    public Shipment this[string trackingCode]
    {
        get
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment is not null && shipment.TrackingCode == trackingCode)
                    return shipment;
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (shipment is null)
            return false;

        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] is null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] is not null && shipments[i].TrackingCode == trackingCode)
            {
                shipments[i] = null;
                return true;
            }
        }

        return false;
    }

    #region Question 8 - Update DeliveryCenter
    // The Shipment array, AddShipment(), RemoveShipment(), and both indexers above
    // are reused unchanged from Assignment 02. PrintAllShipments() below already
    // loops through the array and simply calls shipment.PrintShipment() - no
    // manual type-checking - so that single call resolves to a different override
    // per object at runtime (dynamic binding).
    #endregion
    public void PrintAllShipments()
    {
        Console.WriteLine($"Delivery Center: {CenterName}");

        #region Question 8 - Update DeliveryCenter
        if (Driver is not null)
            Console.WriteLine($"Driver: {Driver.FullName}");
        #endregion

        Console.WriteLine("--- Shipments ---");

        bool hasShipments = false;

        foreach (Shipment shipment in shipments)
        {
            if (shipment is null)
                continue;

            shipment.PrintShipment();
            Console.WriteLine();
            hasShipments = true;
        }

        if (!hasShipments)
            Console.WriteLine("No shipments found.");
    }
}

#region Question 10 - Sealed Class
// CompletedShipment is marked 'sealed' - no other class can inherit from it.
// e.g. "public class ArchivedShipment : CompletedShipment { }" would fail to
// compile with "cannot derive from sealed type 'CompletedShipment'".
public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }
}
#endregion

#region Question 9 - Create DeliveryHelper
public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}
#endregion

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Smart Delivery Management System");
        Console.Write("Enter delivery center name: ");
        string centerName = ReadRequiredText();

        DeliveryCenter center = new DeliveryCenter(centerName);

        StandardShipment standardShipment = ReadStandardShipment();
        ExpressShipment expressShipment = ReadExpressShipment();
        InternationalShipment internationalShipment = ReadInternationalShipment();

        center.AddShipment(standardShipment);
        center.AddShipment(expressShipment);
        center.AddShipment(internationalShipment);

        Console.WriteLine();
        center.PrintAllShipments();

        Console.Write("Enter a tracking code to search: ");
        string searchCode = ReadRequiredText();
        Shipment foundShipment = center[searchCode];

        Console.WriteLine(foundShipment is null
            ? "Shipment not found."
            : $"Shipment found: {foundShipment.TrackingCode} - {foundShipment.Description}");

        Console.Write("Enter a tracking code to remove: ");
        string removeCode = ReadRequiredText();
        bool removed = center.RemoveShipment(removeCode);

        Console.WriteLine(removed
            ? "Shipment removed successfully."
            : "Shipment not found.");

        Console.WriteLine();
        center.PrintAllShipments();
    }

    private static StandardShipment ReadStandardShipment()
    {
        Console.WriteLine();
        Console.WriteLine("Enter Standard Shipment Data");
        ShipmentData data = ReadShipmentData();

        return new StandardShipment(
            data.TrackingCode,
            data.Description,
            data.Weight,
            data.DeliveryFee,
            data.Destination);
    }

    private static ExpressShipment ReadExpressShipment()
    {
        Console.WriteLine();
        Console.WriteLine("Enter Express Shipment Data");
        ShipmentData data = ReadShipmentData();
        decimal extraFee = ReadDecimal("Extra Fee: ", 0);

        return new ExpressShipment(
            data.TrackingCode,
            data.Description,
            data.Weight,
            data.DeliveryFee,
            data.Destination,
            extraFee);
    }

    private static InternationalShipment ReadInternationalShipment()
    {
        Console.WriteLine();
        Console.WriteLine("Enter International Shipment Data");
        ShipmentData data = ReadShipmentData();

        Console.Write("Destination Country: ");
        string destinationCountry = ReadRequiredText();
        decimal customsFee = ReadDecimal("Customs Fee: ", 0);

        return new InternationalShipment(
            data.TrackingCode,
            data.Description,
            data.Weight,
            data.DeliveryFee,
            data.Destination,
            destinationCountry,
            customsFee);
    }

    private static ShipmentData ReadShipmentData()
    {
        Console.Write("Tracking Code: ");
        string trackingCode = ReadRequiredText();

        Console.Write("Description: ");
        string description = ReadRequiredText();

        decimal weight = ReadDecimal("Weight: ", 0.01m);
        decimal deliveryFee = ReadDecimal("Delivery Fee: ", 0.01m);

        Console.Write("City: ");
        string city = ReadRequiredText();

        Console.Write("Street: ");
        string street = ReadRequiredText();

        int buildingNumber = ReadInt("Building Number: ");
        DeliveryAddress destination = new DeliveryAddress(city, street, buildingNumber);

        return new ShipmentData(
            trackingCode,
            description,
            weight,
            deliveryFee,
            destination);
    }

    private static string ReadRequiredText()
    {
        string input = Console.ReadLine();

        while (string.IsNullOrWhiteSpace(input))
        {
            Console.Write("Please enter a valid value: ");
            input = Console.ReadLine();
        }

        return input;
    }

    private static decimal ReadDecimal(string prompt, decimal minimumValue)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();

        while (!decimal.TryParse(input, out decimal value) || value < minimumValue)
        {
            Console.Write($"Please enter a number greater than or equal to {minimumValue}: ");
            input = Console.ReadLine();
        }

        return decimal.Parse(input);
    }

    private static int ReadInt(string prompt)
    {
        Console.Write(prompt);
        string input = Console.ReadLine();

        while (!int.TryParse(input, out int value))
        {
            Console.Write("Please enter a valid integer number: ");
            input = Console.ReadLine();
        }

        return int.Parse(input);
    }

    private readonly struct ShipmentData
    {
        public ShipmentData(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }

        public string TrackingCode { get; }
        public string Description { get; }
        public decimal Weight { get; }
        public decimal DeliveryFee { get; }
        public DeliveryAddress Destination { get; }
    }
}
#endregion

#region Question 1 - Overloading, Overriding, and Binding
/*
a) Method Overloading vs Method Overriding:

   - Method Overloading means defining multiple methods with the same name in the
     same class, but with different parameter lists (different number, type, or
     order of parameters). The compiler decides which version to call based on the
     arguments used at the call site, so it is resolved at compile time.

   - Method Overriding means a derived class supplies a new implementation for a
     method its base class already declared as virtual (or abstract), using the
     exact same signature. Which implementation actually runs is decided at
     runtime, based on the real type of the object, not the type of the variable.

b) Static Binding vs Dynamic Binding:

   - Static binding (early binding) resolves which method to call at compile time,
     using the declared (compile-time) type of the variable. Non-virtual methods,
     overloaded methods, and static methods are all resolved this way.

   - Dynamic binding (late binding) resolves which method to call at runtime,
     based on the actual (runtime) type of the object. This is how overridden
     virtual methods work in C# - a call like shipment.PrintShipment() runs the
     override that belongs to the object's real type, even when the variable is
     declared as the base type Shipment.
*/
#endregion

#region Question 2 - Sealed Classes and Methods
/*
a) The purpose of the 'sealed' keyword on a class:

   Marking a class 'sealed' prevents any other class from inheriting from it. It
   is used to lock down a design once it is considered complete, to stop
   unintended or unsafe extension of a type, and it lets the compiler/JIT skip
   virtual-dispatch overhead for that type since no further overriding through it
   is possible.

b) Sealed class vs sealed method:

   - A sealed class cannot be inherited from at all - no class can ever derive
     from it.

   - A sealed method is a member-level marker: it can only be applied to a method
     that is already overriding a base virtual/abstract member, and it stops any
     class that derives from the current class from overriding that method any
     further. The containing class itself can still be inherited from - only that
     one member is locked.

c) Can a sealed method be overridden?

   No. Once a method is marked 'sealed override', no class that derives from it
   can override it again - attempting to do so is a compile-time error. A method
   can only be sealed if it is already an override of a virtual or abstract
   member; a brand new (non-override) method cannot be marked sealed.
*/
#endregion
