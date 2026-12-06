using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_5
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private double customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }
        public double CustomsFee
        {
            get { return customsFee; }
            private set
            {
                if (value > 0)
                    customsFee = value;
            }
        }
        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
            Console.WriteLine($"Description: {DestinationCountry}");
            Console.WriteLine($"CustomFee: {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        public override double EstimatedCost { get { return DeliveryFee + (Weight * 5) + CustomsFee; } }
        public InternationalShipment(string trackingCode, string description, double weight, double deliveryFee, string destinationCountry, double customsFee)
       : base(trackingCode, description, weight, deliveryFee)
        { 
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
    }
}
