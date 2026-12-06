using System;
using System.Collections.Generic;
using System.Text;
using assignment_5;

DeliveryCenter dc1 = new DeliveryCenter();
// a
//copy is independent (value type) the original doesnt change
//b
//only the reference is copied (reference type) both variables point to the same object
//change by one variable appears in the other


//a
//1 fields are public anyone can change them directly
//2 no validation (weight and fee can be negative, description can be empty)
//3 no control over read/write 
//b
//validate the value in the setter
//control read/write (read only, private set)
//the object always stays valid
Console.Write("Enter Your Delivery Cernter: ");
string city = Console.ReadLine();
//standard
Console.WriteLine($"Enter Standard Shipment Data");
    Console.Write("TrackingCode: ");
    string trackingCode1 = Console.ReadLine();
    Console.Write("Description: ");
    string description1 = Console.ReadLine();
    Console.Write("Weight: ");
    double weight1 = double.Parse(Console.ReadLine());
    Console.Write("DeliveryFee: ");
    double deliveryFee1 = double.Parse(Console.ReadLine());
    StandardShipment shipment1 = new StandardShipment(trackingCode1, description1, weight1, deliveryFee1);

//express
Console.WriteLine($"Enter Express Shipment Data");
Console.Write("TrackingCode: ");
string trackingCode2 = Console.ReadLine();
Console.Write("Description: ");
string description2 = Console.ReadLine();
Console.Write("Weight: ");
double weight2 = double.Parse(Console.ReadLine());
Console.Write("DeliveryFee: ");
double deliveryFee2 = double.Parse(Console.ReadLine());
Console.Write("Extra Fee: ");
double extraFee = double.Parse(Console.ReadLine());
ExpressShipment shipment2 = new ExpressShipment(trackingCode2, description2, weight2, deliveryFee2,extraFee);

//express
Console.WriteLine($"Enter International Shipment Data");
Console.Write("TrackingCode: ");
string trackingCode3 = Console.ReadLine();
Console.Write("Description: ");
string description3 = Console.ReadLine();
Console.Write("Country: ");
string destinationCountry = Console.ReadLine();
Console.Write("Weight: ");
double weight3 = double.Parse(Console.ReadLine());
Console.Write("DeliveryFee: ");
double deliveryFee3 = double.Parse(Console.ReadLine());
Console.Write("Custom Fee: ");
double customFee = double.Parse(Console.ReadLine());
DeliveryAddress destination3 = new DeliveryAddress(city);
InternationalShipment shipment3 = new InternationalShipment(trackingCode3, description3, weight3, deliveryFee3, destinationCountry, customFee);

Shipment[] shipments = {shipment1,shipment2,shipment3};
Console.WriteLine("--- All Shipments ---");
foreach (Shipment shipment in shipments)
{
    Console.WriteLine($"Delivery Center: {city}");
    shipment.PrintShipment();
    Console.WriteLine("----------------------------------------");

}

Console.Write("Enter a tracking code to search: ");
string searchCode = Console.ReadLine();
Shipment found = dc1[searchCode];
if (found != null)
{
    Console.WriteLine($"Shipment found: {found.TrackingCode} - {found.Description}");
}
else
{
    Console.WriteLine("Shipment not found.");
}

