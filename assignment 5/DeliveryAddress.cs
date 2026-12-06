using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_5
{
    public struct DeliveryAddress
    {
        public string City { get; set; }
        

        public DeliveryAddress(string city)
        {
            City = city;
         
        }
        public string GetFullAddress()
        {
            return $"Delivery Center: {City}";
        }
    }
}
