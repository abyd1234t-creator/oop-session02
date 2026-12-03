using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task_2_oop
{
    public struct DeliveryAddress
    {
        private string _city;
        private string _street;
        private int _buildingNumber;
     

        public string City
        {
            get { return _city; }
            set { _city = value; }
        }
       
        public  string Street
        {
            get { return _street; }
            set { _street = value; }
        }
        
        public int BuildingNumber
        {
            get { return _buildingNumber; }
            set { _buildingNumber = value; }
        }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            _city= city;
            _street = street;
            _buildingNumber = buildingNumber;
        }
        public string GetFullAdress()
        {
            return $"City:{_city},Street:{_street}, BuildingNumber:{_buildingNumber}";

        }

    }
}
