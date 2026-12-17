using System;
using System.Collections.Generic;
using System.Text;

namespace oop04Assignment
{
    internal class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; private set; }


        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            if (extraFee < 0)
                throw new ArgumentException("Extra fee cannot be negative.");

            ExtraFee = extraFee;
        }


        // Estimated cost = Weight * 5 + Delivery Fee + Extra Fee

        public override decimal EstimatedCost
        {
            get
            {
                return (Weight * 5m) + DeliveryFee + ExtraFee;
            }
        }


        // Print shipment information

        public override void PrintShipment()
        {
            Console.WriteLine();
            Console.WriteLine("Express Shipment");

            Console.WriteLine("Tracking Code : " + TrackingCode);

            Console.WriteLine("Extra Fee     : " +
                ExtraFee.ToString("0.##") + " EGP");

            Console.WriteLine("Estimated Cost: " +
                EstimatedCost.ToString("0.##") + " EGP");
        }


        // Implement ITrackable

        public string GetTrackingStatus()
        {
            return "Shipment " + TrackingCode + " is Out for Delivery.";
        }


        // Implement IInsurable
        // Express insurance = 8%

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }
    }
}
