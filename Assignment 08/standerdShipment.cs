using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_08
{
    internal class standerdShipment : Shipment, ITrackable, IInsurable
    {
        public standerdShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }

        public override decimal EstimatedCost => DeliveryFee + Weight * 10;

        public decimal CalculateInsurance()
        {
            return  EstimatedCost * 0.05m;
        }

        public string GetTrackingStatus() => $"Shipment {TrackingCode} is Ready.";

        public override void PrintShipment()
        {
            Console.WriteLine("Standerd Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description : {Description}");
            Console.WriteLine($"Weight : {Weight}");
            Console.WriteLine($"Delivery Fee : {DeliveryFee}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
        }
    }
}
