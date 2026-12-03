using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2_oop
{
    public class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode, string description, decimal weight, double deliveryFee, DeliveryAddress destination)
            : base(trackingCode,description,weight,deliveryFee,destination)
        {
            
        }
    }
}
