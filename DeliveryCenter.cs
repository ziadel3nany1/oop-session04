using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session04
{
    class DeliveryCenter
    {
        private string name;
        private Shipment[] shipments;
        public string Name
        {
            get { return name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    name = value;
            }
        }
        public DeliveryCenter(int size)
        {
            shipments = new Shipment[size];
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return null;
            }
        }
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }

                return null;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;

                }

            }
            return false;
        }
        public bool RemoveShipment(string tcode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i].TrackingCode == tcode)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }

        public void PrintShipments()
        {
            Console.WriteLine("=======================================================");
            Console.WriteLine($"Shipments in {Name}:");
            
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine($"\n===================Shipment {i+1}=====================");
                    shipments[i].PrintShipment();
                }
            }
        }

        public void PrintRemainingShipments()
        {
            Console.WriteLine("\n================================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("================================================");

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null)
                {
                    Console.WriteLine($"Tracking Code : {shipments[i].TrackingCode}");
                    Console.WriteLine("...");
                }
            }
        }
        public Shipment[] GetShipments()
        {
            return shipments;
        }
        public void PrintTrackingStatuses()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    ITrackable trackable = (ITrackable)shipment;
                    Console.WriteLine(trackable.GetTrackingStatus());
                }
            }
        }

    }
}
