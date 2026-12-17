using System;
using System.Collections.Generic;
using System.Text;

namespace oop04Assignment
{
    abstract class Shipment
    {
        public string TrackingCode { get; private set; }

        public string Description { get; private set; }

        public decimal Weight { get; private set; }

        public decimal DeliveryFee { get; private set; }

        public DeliveryAddress Destination { get; private set; }


        // Constructor with validation

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            if (string.IsNullOrWhiteSpace(trackingCode))
                throw new ArgumentException("Tracking code cannot be empty.");

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("Description cannot be empty.");

            if (weight <= 0)
                throw new ArgumentException("Weight must be greater than zero.");

            if (deliveryFee < 0)
                throw new ArgumentException("Delivery fee cannot be negative.");

            if (destination == null)
                throw new ArgumentNullException("Destination cannot be null.");

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = destination;
        }


        // Abstract property:
        // Every shipment calculates its own estimated cost.

        public abstract decimal EstimatedCost { get; }


        // Abstract method:
        // Every shipment prints its own information.

        public abstract void PrintShipment();
    }
}
