using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2_oop
{
    public class Shipment
    {
		private string _trackingCode;
		public string TrackingCode	
		{
			get 
			{ 
				return _trackingCode;
			}
			private set 
			{
				if (!string.IsNullOrWhiteSpace(_trackingCode) )
				_trackingCode = value;
			}
		}
		private string _description;
		public string Description
        {
			get { return _description; }
			set
			{
				if(!string.IsNullOrWhiteSpace( _description) ) _description = value;
			}
		}
		private decimal _weight;
		public decimal Weight
		{
			get { return _weight; }
			set
			{
				if ( _weight > 0 ) 
				_weight = value;
			}
		}
		private double _deliveryFee;
		public double DeliveryFee
        {
			get { return _deliveryFee; }
			private set
			{
				if(_deliveryFee>0)  _deliveryFee = value;
			}
		}
        public DeliveryAddress Destination { get; set; }
        public Shipment(string trackingCode,string description, decimal weight, double deliveryFee,DeliveryAddress destination)
        {
			_trackingCode = "UnKown";
            _trackingCode=trackingCode;
			_description = "UnKown";
			_description=description;
			_weight = 1m;
			_weight=weight;
			_deliveryFee = 50;
			_deliveryFee=deliveryFee;
			Destination = destination;
        }
		public Shipment(string trackingCode) :this(trackingCode,"UnKown",1m,50,new DeliveryAddress("UnKown", "UnKown",0))	
		{

		}
        public virtual decimal EstimatedCost
		{
			get
			{
              return (decimal)DeliveryFee + ( Weight * 5);
            }
				
		}
		public void UpdateDeliveryFee(double newfee)
		{
			if ( newfee>0) DeliveryFee= newfee;

		}
        public void PrintShipment()
		{
			Console.WriteLine(TrackingCode);
			Console.WriteLine(Description);
			Console.WriteLine(Weight);
			Console.WriteLine(	DeliveryFee);
			Console.WriteLine(Destination.GetFullAdress);
			Console.WriteLine(EstimatedCost);
		}
    }
}
