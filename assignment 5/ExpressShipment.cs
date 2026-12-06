using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_5
{
    public class ExpressShipment : Shipment
    {
       private double extraFee;
        public double ExtraFee
        {
            get { return extraFee; }
            private set
            {
                if (value > 0)
                    extraFee = value;
            }
        }

        public override void PrintShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
            Console.WriteLine($"ExtraFee: {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
        public override double EstimatedCost { get { return DeliveryFee + (Weight * 5)  + ExtraFee; } }


        public ExpressShipment(string trackingCode, string description, double weight, double deliveryFee,  double extraFee)
       : base(trackingCode, description, weight, deliveryFee)
        {
            ExtraFee = extraFee;
        }
    }
}
