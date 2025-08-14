using System;

// Interface IMovable
public interface IMovable
{
    void Move();
}

// Additional interface to demonstrate multiple interface implementation
public interface IFuelable
{
    void Refuel();
}

// Class Car implementing IMovable and IFuelable
public class Car : IMovable, IFuelable
{
    private string brand;
    
    public Car(string brand)
    {
        this.brand = brand;
    }
    
    public void Move()
    {
        Console.WriteLine($"{brand} car is moving");
    }
    
    public void Refuel()
    {
        Console.WriteLine($"{brand} car is refueling with gasoline");
    }
}

// Class Bicycle implementing only IMovable
public class Bicycle : IMovable
{
    private string type;
    
    public Bicycle(string type)
    {
        this.type = type;
    }
    
    public void Move()
    {
        Console.WriteLine($"{type} bicycle is moving");
    }
}

// Class Boat implementing IMovable
public class Boat : IMovable
{
    private string name;
    
    public Boat(string name)
    {
        this.name = name;
    }
    
    public void Move()
    {
        Console.WriteLine($"{name} boat is moving through water");
    }
}

class InterfaceDemo
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Interfaces Demo ===");
        
        // Create instances
        Car car = new Car("Toyota");
        Bicycle bicycle = new Bicycle("Mountain");
        Boat boat = new Boat("Speedster");
        
        // Call Move() method on each instance
        car.Move();
        bicycle.Move();
        boat.Move();
        
        // Demonstrate additional interface
        Console.WriteLine("\n=== Multiple Interface Implementation ===");
        car.Refuel();
        
        // Using interface polymorphism
        Console.WriteLine("\n=== Interface Polymorphism ===");
        IMovable[] movables = { new Car("Honda"), new Bicycle("Road"), new Boat("Cruiser") };
        
        foreach (IMovable movable in movables)
        {
            movable.Move();
        }
        
        Console.ReadKey();
    }
}