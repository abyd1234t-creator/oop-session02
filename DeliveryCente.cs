using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2_oop
{
    public class DeliveryCenter
    {
      
        public string CenterName {  get; set; }
        public DeliveryCenter(string centername)
        {
            CenterName=centername;
        }

        private int Count = 0;
        private Shipment[] shipments = new Shipment[20];
        public DeliveryCenter(int count)
        {
                shipments = new Shipment[Count];
        }
        //private Shipment[] Items
        //{
        //        get
        //        {
        //            if (shipments == null)
        //                shipments = new Shipment[Count];
        //            return shipments;
        //        }
        //}
        //private static bool IsEmpty(Shipment s)
        //{
        //        return string.IsNullOrWhiteSpace(s.TrackingCode);
        //}
        public Shipment this[int index]
        {
                get
                {
                    if (index < 0 || index >= Count)
                        return null;
                    return shipments[index];
                }
                set
                {
                    if (index < 0 || index >= Count)
                        return;
                    shipments[index] = value;
                }
        }
        public Shipment this[string trackingCode]
            {
                get
                {
                    for (int i=0;i<Count;i++)
                    {
                     if(shipments[i].TrackingCode == trackingCode) return shipments[i];   
                           
                    }
                    return null;
                }
            }
        public bool AddShipment(Shipment shipment)
            {
                if(shipment==null||Count>=20) return false;
                shipments[Count] = shipment;
            Count++;
            return true;
            }
        public bool RemoveShipment(String trackingCode) 
        {
            for (int i = 0; i < Count; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < Count - 1; j++)
                        shipments[j] = shipments[j + 1];

                    shipments[Count - 1] = null;
                    Count--;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            for (int i = 0; i < Count; i++)
                shipments[i].PrintShipment();
        }

    }
	
}
