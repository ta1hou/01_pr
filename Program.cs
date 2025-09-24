using System;
using System.Collections.Generic;

public abstract class Vehicle
{
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }

    protected Vehicle(string brand, string model, int year)
    {
        Brand = brand;
        Model = model;
        Year = year;
    }

    public virtual void StartEngine()
    {
        Console.WriteLine($"{Brand} {Model} ({Year}) – двигатель запущен.");
    }

    public virtual void StopEngine()
    {
        Console.WriteLine($"{Brand} {Model} ({Year}) – двигатель остановлен.");
    }

    public override string ToString()
    {
        return $"{Brand} {Model} ({Year})";
    }
}

public class Car : Vehicle
{
    public int Doors { get; set; }
    public string Transmission { get; set; }

    public Car(string brand, string model, int year, int doors, string transmission)
        : base(brand, model, year)
    {
        Doors = doors;
        Transmission = transmission;
    }

    public override void StartEngine()
    {
        Console.WriteLine($"Автомобиль {Brand} {Model} ({Year}) с {Doors} дверями и трансмиссией {Transmission} запущен.");
    }
}

public class Motorcycle : Vehicle
{
    public string BodyType { get; set; }
    public bool HasBox { get; set; }

    public Motorcycle(string brand, string model, int year, string bodyType, bool hasBox)
        : base(brand, model, year)
    {
        BodyType = bodyType;
        HasBox = hasBox;
    }

    public override void StartEngine()
    {
        Console.WriteLine($"Мотоцикл {Brand} {Model} ({Year}), тип кузова: {BodyType}, багажник: {(HasBox ? "есть" : "нет")} – запущен.");
    }
}

public class Garage
{
    public string Name { get; set; }
    private List<Vehicle> vehicles = new List<Vehicle>();

    public Garage(string name)
    {
        Name = name;
    }

    public void AddVehicle(Vehicle vehicle)
    {
        vehicles.Add(vehicle);
        Console.WriteLine($"В гараж '{Name}' добавлен транспорт: {vehicle}");
    }

    public void RemoveVehicle(Vehicle vehicle)
    {
        if (vehicles.Remove(vehicle))
            Console.WriteLine($"Из гаража '{Name}' удален транспорт: {vehicle}");
        else
            Console.WriteLine($"Транспорт {vehicle} не найден в гараже '{Name}'.");
    }

    public List<Vehicle> GetVehicles() => vehicles;
}

public class Fleet
{
    private List<Garage> garages = new List<Garage>();

    public void AddGarage(Garage garage)
    {
        garages.Add(garage);
        Console.WriteLine($"В автопарк добавлен гараж: {garage.Name}");
    }

    public void RemoveGarage(Garage garage)
    {
        if (garages.Remove(garage))
            Console.WriteLine($"Гараж '{garage.Name}' удален из автопарка.");
        else
            Console.WriteLine($"Гараж '{garage.Name}' не найден в автопарке.");
    }

    public void FindVehicle(string brand, string model)
    {
        foreach (var garage in garages)
        {
            foreach (var vehicle in garage.GetVehicles())
            {
                if (vehicle.Brand == brand && vehicle.Model == model)
                {
                    Console.WriteLine($"Найдено: {vehicle} в гараже '{garage.Name}'");
                    return;
                }
            }
        }
        Console.WriteLine($"Транспорт {brand} {model} не найден в автопарке.");
    }
}

public class Program
{
    public static void Main()
    {
        Car car1 = new Car("Mitsubishi", "Delica", 1997, 4, "Механика");
        Car car2 = new Car("Honda", "Civic", 1995, 4, "Автомат");
        Car car3 = new Car("Nissan", "GTR", 1999, 2, "Механика");
        Motorcycle moto1 = new Motorcycle("Yamaha", "R1", 2000, "Спорт", false);

        Garage garage1 = new Garage("Гараж №1");
        Garage garage2 = new Garage("Гараж №2");

        garage1.AddVehicle(car1);
        garage1.AddVehicle(moto1);
        garage2.AddVehicle(car2);
        garage2.AddVehicle(car3);

        Fleet fleet = new Fleet();
        fleet.AddGarage(garage1);
        fleet.AddGarage(garage2);

        fleet.FindVehicle("Honda", "Civic");
        fleet.FindVehicle("Subaru", "Impreza");

        car1.StartEngine();
        car1.StopEngine();
        moto1.StartEngine();

        garage1.RemoveVehicle(moto1);
        fleet.RemoveGarage(garage2);
    }
}
