using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Session01
{
    internal struct DeliveryAddress
    {
        string city;
        string street;

        int buildingNumber;

        #region Propraties

        public string City
        {
            get { return city; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    city = value.Trim();
            }
        }
        public string Street
        {
            get { return street; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    street = value.Trim();
            }
        }

        public int BuildingNumber
        {
            get { return buildingNumber; }
            set
            {
                buildingNumber = value > 0 ? value : -1;
            }
        }

        #endregion

        public DeliveryAddress(string city , string street , int buildingNumber)
        {
            City = city;
            Street = street;
            BuildingNumber = buildingNumber;
        }

        public string GetFullAddress()
        {
            return $"City : {City}\nStreet : {Street}\nBuilding number : {BuildingNumber}";
        }
    }
}
