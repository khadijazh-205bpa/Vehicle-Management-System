using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8
{
   
    
        class Garage
        {
            private List<Vehicle> vehicles = new List<Vehicle>();

            public void AddVehicle(Vehicle veh)
            {
                vehicles.Add(veh);
            }

            public void ShowAllVehicles()
            {
                foreach (var veh in vehicles)
                {
                    veh.GetInfo();
                    Console.WriteLine("------------------------------------------------------------------------------------------------------");
                }
            }
        }
}
