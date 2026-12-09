using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session04
{
    class InternationalShipment : Shipment , ITrackable , IInsurable
    {
        private decimal customsFee;
        private string countary;

        public string Countary
        {
            get { return countary; }
            set 
            {
                if(!string.IsNullOrEmpty(value))
                    countary = value;
            }
        }
        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value > 0)
                    customsFee = value;
            }
        }
        public InternationalShipment(string trackingCode) : base(trackingCode) { }
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber,string countary, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            Countary = countary;
            CustomsFee = customsFee;
        }
        public override decimal EstimateCost()
        {
            return DeliveryFee + (Weight*5) + CustomsFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\nInternational Shipment Details : ");
            Console.WriteLine($"Tracking Code   : {TrackingCode}");
            Console.WriteLine($"Description     : {Description}");
            Console.WriteLine($"Weight          : {Weight} KG");
            Console.WriteLine($"Delivery Fee    : {DeliveryFee} EGP");
            Console.WriteLine($"Customs Fee     : {CustomsFee} EGP");
            Console.WriteLine($"Countary        : {Countary}");
            Console.WriteLine($"Destination     : {Destination.GetfullAddress()}");
            Console.WriteLine($"Estimate Cost   : {EstimateCost()} EGP");
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Ready.";
        }
        public decimal CalculateInsurance()
        {
            return EstimateCost() * 0.12m;
        }
    }
}
