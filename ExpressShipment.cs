using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2_oop
{
    public class ExpressShipment : Shipment
    {
        private decimal extrafee;
        public decimal ExtraFee
        {
            get
            {
                return extrafee;

            }
            set
            {
                if (extrafee >= 0) extrafee = value;
            }
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, double deliveryFee, decimal extraFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;

        }
        public override decimal EstimatedCost
        {
            get
            {
                return (decimal)DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }
        
    }
}
