using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session04
{
    class ExpressShipment : Shipment , ITrackable, IInsurable
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value > 0)
                    extraFee = value;
            }
        }
        public ExpressShipment(string trackingCode) : base(trackingCode) { }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber, decimal extrafee)
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
            ExtraFee = extrafee;
        }
        public override decimal EstimateCost()
        {
            return DeliveryFee + (Weight*5) + ExtraFee;
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\nExpress Shipment Details : ");
            Console.WriteLine($"Tracking Code   : {TrackingCode}");
            Console.WriteLine($"Description     : {Description}");
            Console.WriteLine($"Weight          : {Weight} KG");
            Console.WriteLine($"Delivery Fee    : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee       : {ExtraFee} EGP");
            Console.WriteLine($"Destination     : {Destination.GetfullAddress()}");
            Console.WriteLine($"Estimate Cost   : {EstimateCost()} EGP");
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} is Out for Delivery";
        }
        public decimal CalculateInsurance()
        {
            return EstimateCost() * 0.08m;
        }
    }
}
