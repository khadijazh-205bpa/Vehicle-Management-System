using ConsoleApp8;

class Program
{
    static void Main()
    {
        Garage g = new Garage();

        
        Console.Write("Brand daxil et: ");
        string brand = Console.ReadLine();

        Console.Write("Model daxil et: ");
        string model = Console.ReadLine();

        Console.Write("Year daxil et: ");
        int year = int.Parse(Console.ReadLine());

        Console.Write("Fuel daxil ett: ");
        string fuel = Console.ReadLine();

        Console.Write("Door count daxil et: ");
        int doors = int.Parse(Console.ReadLine());

        Car car = new Car(brand, model, year, fuel, doors);

      
        Motorcycle motor = new Motorcycle("Yamaha", "R1", 2022, "Petrol", 1000);
        Truck truck = new Truck("Volvo", "FH", 2019, 20000);

        //  Garage əlavə 
        g.AddVehicle(car);
        g.AddVehicle(motor);
        g.AddVehicle(truck);

       
        Console.WriteLine("\nBütün nəqliyyatlar:");
        g.ShowAllVehicles();
    }
}
namespace ConsoleApp8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }
    }
}
