using System;
using System.Collections.Generic;
using System.Text;

namespace oop04Assignment
{
    internal class DeliveryReport
    {
        // Accepts any object implementing ITrackable.

        public void PrintShipment(ITrackable shipment)
        {
            Console.WriteLine(shipment.GetTrackingStatus());
        }


        // Accepts any object implementing IInsurable.

        public void PrintInsurance(IInsurable shipment)
        {
            string shipmentName = shipment.GetType().Name;

            // Add a space before the word Shipment.

            shipmentName = shipmentName.Replace("Shipment", " Shipment");

            Console.WriteLine(
                shipmentName + " Insurance : " +
                shipment.CalculateInsurance().ToString("0.00") +
                " EGP"
            );
        }
    }
}
