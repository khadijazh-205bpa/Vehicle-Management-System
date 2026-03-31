using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8
{
     class Car : Vehicle
    {
        private string fuelType;
        private int doorCount;

        public string FuelType
        {
            get { return fuelType; }
            set { fuelType = value; }
        }

        public int DoorCount
        {
            get { return doorCount; }
            set { doorCount = value; }
        }

        public Car(string brand, string model, int year, string fuelType, int doorCount)
            : base(brand, model, year)
        {
            this.FuelType = fuelType;
            this.DoorCount = doorCount;
        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine("Fueltype: " + FuelType + ", Door count: " + DoorCount);
        }
    }

    
}
