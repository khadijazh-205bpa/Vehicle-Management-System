using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp8;

//  Base class (hamsinda olacaqlar)
class Vehicle
    {
        private string brand;
        private string model;
        private int year;

        public string Brand
        {
            get { return brand; }
            set { brand = value; }
        }

        public string Model
        {
            get { return model; }
            set { model = value; }
        }

        public int Year
        {
            get { return year; }
            set
            {
                if (value >= 1900)
                    this.year = value;
                else
                    Console.WriteLine("Year 1900dən kiçik olmasinnnn!");
            }
        }

        public Vehicle(string brand, string model, int year)
        {
            this.Brand = brand;
            this.Model = model;
            this.Year = year;
        }

        public virtual void GetInfo()
        {
            Console.WriteLine("Brand: " + Brand + ", Model: " + Model + ", Year: " + Year);
        }
    }

    //  Car derived from Vehicle
    //class Car : Vehicle
    //{
    //    private string fuelType;
    //    private int doorCount;

    //    public string FuelType
    //    {
    //        get { return fuelType; }
    //        set { fuelType = value; }
    //    }

    //    public int DoorCount
    //    {
    //        get { return doorCount; }
    //        set { doorCount = value; }
    //    }

    //    public Car(string brand, string model, int year, string fuelType, int doorCount)
    //        : base(brand, model, year)
    //    {
    //        this.FuelType = fuelType;
    //        this.DoorCount = doorCount;
    //    }

    //    public override void GetInfo()
    //    {
    //        base.GetInfo();
    //        Console.WriteLine("Fueltype: " + FuelType + ", Door count: " + DoorCount);
    //    }
    //}

    //  Motorcycle derived from Vehicle
    class Motorcycle : Vehicle
    {
        private string fuelType;
        private int engineSize;

        public string FuelType
        {
            get { return fuelType; }
            set { fuelType = value; }
        }

        public int EngineSize
        {
            get { return engineSize; }
            set { engineSize = value; }
        }

        public Motorcycle(string brand, string model, int year, string fuelType, int engineSize)
            : base(brand, model, year)
        {
            this.FuelType = fuelType;
            this.EngineSize = engineSize;
        }

        public override void GetInfo()
        {
            base.GetInfo();
            Console.WriteLine("Fuel6type: " + FuelType + ", Enginesize: " + EngineSize);
        }
}

     // Truck derived from Vehicle
//    class Truck : Vehicle
//{
//    private int loadCapacity;

//    public int LoadCapacity
//    {
//        get { return loadCapacity; }
//        set { loadCapacity = value; }
//    }

//    public Truck(string brand, string model, int year, int loadCapacity)
//        : base(brand, model, year)
//    {
//        this.LoadCapacity = loadCapacity;
//    }

//    public override void GetInfo()
//    {
//        base.GetInfo();
//        Console.WriteLine("Load Capacity: " + LoadCapacity);
//    }
//}

//  Garage class
//class Garage
//{
//    private List<Vehicle> vehicles = new List<Vehicle>();

//    public void AddVehicle(Vehicle veh)
//    {
//        vehicles.Add(veh);
//    }

//    public void ShowAllVehicles()
//    {
//        foreach (var veh in vehicles)
//        {
//            veh.GetInfo();
//            Console.WriteLine("----------------");
//        }
//    }
//}

// Main class
//class Program
//{
//    static void Main()
//    {
//        Garage g = new Garage();

//        // C
//        Console.Write("Brand daxil et: ");
//        string brand = Console.ReadLine();

//        Console.Write("Model daxil et: ");
//        string model = Console.ReadLine();

//        Console.Write("Year daxil et: ");
//        int year = int.Parse(Console.ReadLine());

//        Console.Write("Fuel daxil et: ");
//        string fuel = Console.ReadLine();

//        Console.Write("Door count daxil et: ");
//        int doors = int.Parse(Console.ReadLine());

//        Car car = new Car(brand, model, year, fuel, doors);


//        Motorcycle motor = new Motorcycle("Yamaha", "R1", 2022, "Petrol", 1000);
//        Truck truck = new Truck("Volvo", "FH", 2019, 20000);

//        //  Garage əlavə...
//        g.AddVehicle(car);
//        g.AddVehicle(motor);
//        g.AddVehicle(truck);

//        Console.WriteLine("\nBütün nəqliyyatlar:");
//        g.ShowAllVehicles();
//    }
//}