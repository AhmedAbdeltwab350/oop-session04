using System;
using System.Collections.Generic;
using System.Text;

namespace oop04Assignment
{
    internal class StandardShipment : Shipment, ITrackable, IInsurable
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


        // Estimated cost = Weight * 5 + Delivery Fee

        public override decimal EstimatedCost
        {
            get
            {
                return (Weight * 5m) + DeliveryFee;
            }
        }


        // Print shipment information

        public override void PrintShipment()
        {
            Console.WriteLine();
            Console.WriteLine("Standard Shipment");

            Console.WriteLine("Tracking Code : " + TrackingCode);
            Console.WriteLine("Description   : " + Description);

            Console.WriteLine("Estimated Cost: " +
                EstimatedCost.ToString("0.##") + " EGP");
        }


        // Implement ITrackable

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Ready.";
        }


        // Implement IInsurable
        // Standard insurance = 5%

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }
    }
}
