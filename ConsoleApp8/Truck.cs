using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8
{
    
 
        class Truck : Vehicle
        {
            private int loadCapacity;

            public int LoadCapacity
            {
                get { return loadCapacity; }
                set { loadCapacity = value; }
            }

            public Truck(string brand, string model, int year, int loadCapacity)
                : base(brand, model, year)
            {
                this.LoadCapacity = loadCapacity;
            }

            public override void GetInfo()
            {
                base.GetInfo();
                Console.WriteLine("Load Capacity: " + LoadCapacity);
            }
        }

    }

