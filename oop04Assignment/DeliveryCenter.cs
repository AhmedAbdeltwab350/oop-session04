using System;
using System.Collections.Generic;
using System.Text;

namespace oop04Assignment
{
    internal class DeliveryCenter
    {
        // Store all shipments in a list.

        private List<Shipment> shipments = new List<Shipment>();


        // Add a shipment to the delivery center.

        public void AddShipment(Shipment shipment)
        {
            if (shipment == null)
                throw new ArgumentNullException("Shipment cannot be null.");

            shipments.Add(shipment);
        }


        // Print all shipment information.

        public void PrintAllShipments()
        {
            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();

                Console.WriteLine("------------------------------------------");
            }
        }


        // Print tracking statuses using ITrackable.

        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in shipments)
            {
                ITrackable trackableShipment = (ITrackable)shipment;

                Console.WriteLine(trackableShipment.GetTrackingStatus());
            }
        }

    }
}
