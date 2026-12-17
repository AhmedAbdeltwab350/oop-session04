using System;
using System.Collections.Generic;
using System.Text;

namespace oop04Assignment
{
    internal class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public InternationalShipment(
        string trackingCode,
        string description,
        decimal weight,
        decimal deliveryFee,
        DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }


        // Estimated cost = Weight * 10 + Delivery Fee

        public override decimal EstimatedCost
        {
            get
            {
                return (Weight * 10m) + DeliveryFee;
            }
        }


        // Print shipment information

        public override void PrintShipment()
        {
            Console.WriteLine();
            Console.WriteLine("International Shipment");

            Console.WriteLine("Tracking Code       : " + TrackingCode);

            Console.WriteLine("Destination Country : " + Destination.Country);

            Console.WriteLine("Estimated Cost      : " +
                EstimatedCost.ToString("0.##") + " EGP");
        }


        // Implement ITrackable

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " has been Delivered.";
        }


        // Implement IInsurable
        // International insurance = 12%

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }
    }
}
