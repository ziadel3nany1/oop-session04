using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session04
{
    abstract class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        public DeliveryAddress Destination { get; set; }

        public string TrackingCode 
        { 
            get { return trackingCode; }
        }
        public string Description 
        { 
            get { return description; }
            set
            {
                if (!string.IsNullOrEmpty(value))
                    description = value;
            }
        }
        public decimal Weight 
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DeliveryFee 
        { 
            get { return deliveryFee; } 
            private set
            {
                if(value > 0)
                    deliveryFee = value;
            }
        }
        protected Shipment(string trackingCode)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            Description = " Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = new DeliveryAddress();
        }
        protected Shipment (string trackingCode , string description , decimal weight , decimal deliveryFee , string city , string street , int buildingNumber)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            Destination = new DeliveryAddress(city, street , buildingNumber);
        }
        public abstract decimal EstimateCost();
        public abstract void PrintShipment();
        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                weight = newWeight;
            }
        }
        public void UpdateWeight(decimal newWeight, decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight > 0)
            {
                weight = newWeight + extraPackingWeight;
            }
        }
        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
            return deliveryFee;
        }

    }
}
