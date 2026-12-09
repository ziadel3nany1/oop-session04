using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session04
{
    class StandardShipment : Shipment, ITrackable ,IInsurable
    {        
        public StandardShipment(string trackingCode):base(trackingCode) { }
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string city, string street, int buildingNumber) 
            : base(trackingCode, description, weight, deliveryFee, city, street, buildingNumber)
        {
        }
        public override decimal EstimateCost()
        {
            return DeliveryFee + (Weight*5);
        }
        public override void PrintShipment()
        {
            Console.WriteLine("\nStandard Shipment Details : ");
            Console.WriteLine($"Tracking Code   : {TrackingCode}");
            Console.WriteLine($"Description     : {Description}");
            Console.WriteLine($"Weight          : {Weight} KG");
            Console.WriteLine($"Delivery Fee    : {DeliveryFee} EGP");
            Console.WriteLine($"Destination     : {Destination.GetfullAddress()}");
            Console.WriteLine($"Estimate Cost   : {EstimateCost()} EGP");
        }
        public string GetTrackingStatus()
        {
            return $"Shipment {TrackingCode} has been Delivered";
        }
        public decimal CalculateInsurance()
        {
            return EstimateCost() * 0.05m;
        }



    }
}
