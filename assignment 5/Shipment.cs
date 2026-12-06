using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_5
{
    public class Shipment
    {
        private string trackingCode = "Unknown";
        private string description = "Unknown";
        private double weight = 1;
        private double deliveryFee = 50;
       
        public string TrackingCode { get { return trackingCode; }  
            private set {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value; 
            }
        }
        public string Description { get { return description; }
            set
            {
                if(!string.IsNullOrWhiteSpace(value))
                    description= value;
            } 
                }
        public double Weight { get { return weight; }
            set
            {
                if(value>0)
                    weight = value;
            }
                }
        public double DeliveryFee {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }
        public DeliveryAddress Destination { get; set; }
        public virtual double EstimatedCost{ get{return DeliveryFee + (Weight * 5); } }
        
        public Shipment(string trackingCode) {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
        }
        public Shipment(string trackingCode, string description, double weight, double deliveryFee)
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }
        public void UpdateDeliveryFee(double newFee) {
        if(0< newFee)
                DeliveryFee = newFee;
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine($"TrackingCode: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight} KG");
            Console.WriteLine($"DeliveryFee: {DeliveryFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }
    }
}
