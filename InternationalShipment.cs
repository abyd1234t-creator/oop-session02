using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2_oop
{
    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if(!string.IsNullOrEmpty(destinationCountry))
                destinationCountry = value;
            }
        }
        private decimal customsFee ;
        public decimal CustomsFee
        {
            get { return customsFee ; }
            set 
            { 
                if (customsFee>=0)
                customsFee  = value;
            }
        }
        
        public InternationalShipment(string destinationCountry, decimal customsFee, string trackingCode, string description, decimal weight, double deliveryFee, DeliveryAddress destination) 
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry= destinationCountry;
            CustomsFee= customsFee;
        }
        public override decimal EstimatedCost
        {
            get
            {
                return (decimal)DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }
    }
}
