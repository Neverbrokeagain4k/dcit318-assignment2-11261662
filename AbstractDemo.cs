using System;

// Abstract base class Shape
public abstract class Shape
{
    public abstract double GetArea();
    
    public virtual void DisplayInfo()
    {
        Console.WriteLine($"Area: {GetArea():F2}");
    }
}

// Derived class Circle
public class Circle : Shape
{
    private double radius;
    
    public Circle(double radius)
    {
        this.radius = radius;
    }
    
    public override double GetArea()
    {
        return Math.PI * radius * radius;
    }
    
    public override void DisplayInfo()
    {
        Console.WriteLine($"Circle with radius {radius}");
        base.DisplayInfo();
    }
}

// Derived class Rectangle
public class Rectangle : Shape
{
    private double width;
    private double height;
    
    public Rectangle(double width, double height)
    {
        this.width = width;
        this.height = height;
    }
    
    public override double GetArea()
    {
        return width * height;
    }
    
    public override void DisplayInfo()
    {
        Console.WriteLine($"Rectangle {width} x {height}");
        base.DisplayInfo();
    }
}

class AbstractDemo
{
    static void Main(string[] args)
    {
        Console.WriteLine("=== Abstract Classes and Methods Demo ===");
        
        // Create instances
        Circle circle = new Circle(5.0);
        Rectangle rectangle = new Rectangle(4.0, 6.0);
        
        // Display their areas
        circle.DisplayInfo();
        Console.WriteLine();
        rectangle.DisplayInfo();
        
        // Using polymorphism with abstract class
        Console.WriteLine("\n=== Polymorphism with Abstract Classes ===");
        Shape[] shapes = { new Circle(3.0), new Rectangle(2.5, 4.5) };
        
        foreach (Shape shape in shapes)
        {
            shape.DisplayInfo();
            Console.WriteLine();
        }
        
        Console.ReadKey();
    }
}