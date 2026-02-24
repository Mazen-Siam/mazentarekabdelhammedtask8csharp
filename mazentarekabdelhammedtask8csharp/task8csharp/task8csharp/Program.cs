using System;
using System.Collections.Generic;

namespace task8csharp
{
    #region Problem1 part1
    //interface IVehicle
    //{
    //    void StartEngine();
    //    void StopEngine();
    //}

    //class Car : IVehicle
    //{
    //    public void StartEngine()
    //    {
    //        Console.WriteLine("Car engine started.");
    //    }

    //    public void StopEngine()
    //    {
    //        Console.WriteLine("Car engine stopped.");
    //    }
    //}

    //class Bike : IVehicle
    //{
    //    public void StartEngine()
    //    {
    //        Console.WriteLine("Bike engine started.");
    //    }

    //    public void StopEngine()
    //    {
    //        Console.WriteLine("Bike engine stopped.");
    //    }
    //} 
    #endregion

    #region Problem2 part1
    //public abstract class Shape
    //{
    //    public abstract double GetArea();

    //    public void Display()
    //    {
    //        Console.WriteLine("Displaying shape...");
    //    }
    //}
    //public class Rectangle : Shape
    //{
    //    private double width;
    //    private double height;

    //    public Rectangle(double w, double h)
    //    {
    //        width = w;
    //        height = h;
    //    }

    //    public override double GetArea()
    //    {
    //        return width * height;
    //    }
    //}
    //public class Circle : Shape
    //{
    //    private double radius;

    //    public Circle(double r)
    //    {
    //        radius = r;
    //    }

    //    public override double GetArea()
    //    {
    //        return Math.PI * radius * radius;
    //    }
    //} 
    #endregion

    #region Problem3 part1
    //public class Product : IComparable<Product>
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public double Price { get; set; }

    //    public Product(int id, string name, double price)
    //    {
    //        Id = id;
    //        Name = name;
    //        Price = price;
    //    }

    //    public int CompareTo(Product other)
    //    {
    //        if (other == null) return 1;
    //        return this.Price.CompareTo(other.Price);
    //    }

    //    public override string ToString()
    //    {
    //        return $"Id: {Id}, Name: {Name}, Price: {Price}";
    //    }
    //} 
    #endregion

    #region Problem4 part1
    //public class Student
    //{
    //    public int Id { get; set; }
    //    public string Name { get; set; }
    //    public double Grade { get; set; }

    //    public Student(int id, string name, double grade)
    //    {
    //        Id = id;
    //        Name = name;
    //        Grade = grade;
    //    }

    //    public Student(Student other)
    //    {
    //        Id = other.Id;
    //        Name = other.Name; 
    //        Grade = other.Grade;
    //    }

    //    public override string ToString()
    //    {
    //        return $"Id: {Id}, Name: {Name}, Grade: {Grade}";
    //    }
    //} 
    #endregion

    #region Problem5 part1
    //public interface IWalkable
    //{
    //    void Walk();
    //}

    //public class Robot : IWalkable
    //{
    //    public void Walk()
    //    {
    //        Console.WriteLine("Robot is walking normally.");
    //    }

    //    void IWalkable.Walk()
    //    {
    //        Console.WriteLine("Robot is walking as defined by IWalkable.");
    //    }
    //} 
    #endregion

    #region Problem6 part1
    //public struct Account
    //{
    //    private int accountId;
    //    private string accountHolder;
    //    private double balance;

    //    public int AccountId
    //    {
    //        get { return accountId; }
    //        set { accountId = value; }
    //    }

    //    public string AccountHolder
    //    {
    //        get { return accountHolder; }
    //        set { accountHolder = value; }
    //    }

    //    public double Balance
    //    {
    //        get { return balance; }
    //        set
    //        {
    //            if (value >= 0)
    //                balance = value;
    //            else
    //                Console.WriteLine("Balance cannot be negative.");
    //        }
    //    }
    //    public Account(int id, string holder, double bal)
    //    {
    //        accountId = id;
    //        accountHolder = holder;
    //        balance = bal >= 0 ? bal : 0;
    //    }

    //    public void Display()
    //    {
    //        Console.WriteLine($"AccountId: {AccountId}, Holder: {AccountHolder}, Balance: {Balance}");
    //    }
    //} 
    #endregion

    #region Problem7 part1
    //public class Book
    //{
    //    public string Title { get; set; }
    //    public string Author { get; set; }

    //    public Book()
    //    {
    //        Title = "Unknown Title";
    //        Author = "Unknown Author";
    //    }

    //    public Book(string title)
    //    {
    //        Title = title;
    //        Author = "Unknown Author";
    //    }

    //    public Book(string title, string author)
    //    {
    //        Title = title;
    //        Author = author;
    //    }

    //    public void Display()
    //    {
    //        Console.WriteLine($"Title: {Title}, Author: {Author}");
    //    }
    //} 
    #endregion

    #region Part2 Problems
    //    public class Product : IComparable<Product>
    //    {
    //        public int Id { get; set; }
    //        public string Name { get; set; }
    //        public double Price { get; set; }

    //        public Product(int id, string name, double price)
    //        {
    //            Id = id; Name = name; Price = price;
    //        }

    //        public int CompareTo(Product other) => this.Price.CompareTo(other.Price);

    //        public override string ToString() => $"Id: {Id}, Name: {Name}, Price: {Price}";
    //    }

    //    public class Student
    //    {
    //        public int Id { get; set; }
    //        public string Name { get; set; }
    //        public double Grade { get; set; }

    //        public Student(int id, string name, double grade)
    //        {
    //            Id = id; Name = name; Grade = grade;
    //        }

    //        public Student(Student other)
    //        {
    //            Id = other.Id;
    //            Name = other.Name; 
    //            Grade = other.Grade;
    //        }
    //    }
    //    public interface IWalkable { void Walk(); }

    //    public class Robot : IWalkable
    //    {
    //        public void Walk() => Console.WriteLine("Robot walking normally.");
    //        void IWalkable.Walk() => Console.WriteLine("Robot walking via IWalkable.");
    //    }

    //    public struct Account
    //    {
    //        private int accountId;
    //        private string accountHolder;
    //        private double balance;

    //        public int AccountId { get => accountId; set => accountId = value; }
    //        public string AccountHolder { get => accountHolder; set => accountHolder = value; }
    //        public double Balance { get => balance; set => balance = value >= 0 ? value : 0; }
    //    }

    //    public class Book
    //    {
    //        public string Title { get; set; }
    //        public string Author { get; set; }

    //        public Book() { Title = "Unknown"; Author = "Unknown"; }
    //        public Book(string title) { Title = title; Author = "Unknown"; }
    //        public Book(string title, string author) { Title = title; Author = author; }

    //        public override string ToString() => $"Title: {Title}, Author: {Author}";
    //    }
    //    public interface IShapeSeries
    //    {
    //        int CurrentShapeArea { get; set; }
    //        void GetNextArea();
    //        void ResetSeries();
    //    }

    //    public class SquareSeries : IShapeSeries
    //    {
    //        private int side = 0;
    //        public int CurrentShapeArea { get; set; }
    //        public void GetNextArea() { side++; CurrentShapeArea = side * side; }
    //        public void ResetSeries() { side = 0; CurrentShapeArea = 0; }
    //    }

    //    public class CircleSeries : IShapeSeries
    //    {
    //        private int radius = 0;
    //        public int CurrentShapeArea { get; set; }
    //        public void GetNextArea() { radius++; CurrentShapeArea = (int)(Math.PI * radius * radius); }
    //        public void ResetSeries() { radius = 0; CurrentShapeArea = 0; }

    //public static void PrintTenShapes(IShapeSeries series)
    //        {
    //            series.ResetSeries();
    //            for (int i = 0; i < 10; i++)
    //            {
    //                series.GetNextArea();
    //                Console.WriteLine($"Shape {i + 1} Area: {series.CurrentShapeArea}");
    //            }
    //        }
    //    }
    //    public class Shape : IComparable<Shape>
    //    {
    //        public string Name { get; set; }
    //        public double Area { get; set; }
    //        public int CompareTo(Shape other) => this.Area.CompareTo(other.Area);
    //        public override string ToString() => $"{Name} Area={Area}";
    //    }

    //    public abstract class GeometricShape
    //    {
    //        public double Dimension1 { get; set; }
    //        public double Dimension2 { get; set; }
    //        public abstract double CalculateArea();
    //        public abstract double Perimeter { get; }
    //    }

    //    public class Triangle : GeometricShape
    //    {
    //        public override double CalculateArea() => 0.5 * Dimension1 * Dimension2;
    //        public override double Perimeter => Dimension1 + Dimension2 + Math.Sqrt(Dimension1 * Dimension1 + Dimension2 * Dimension2);
    //    }

    //    public class Rectangle : GeometricShape
    //    {
    //        public override double CalculateArea() => Dimension1 * Dimension2;
    //        public override double Perimeter => 2 * (Dimension1 + Dimension2);
    //    }
    //    public static class SortHelper
    //    {
    //        public static void SelectionSort(int[] numbers)
    //        {
    //            for (int i = 0; i < numbers.Length - 1; i++)
    //            {
    //                int minIndex = i;
    //                for (int j = i + 1; j < numbers.Length; j++)
    //                    if (numbers[j] < numbers[minIndex]) minIndex = j;

    //                int temp = numbers[minIndex];
    //                numbers[minIndex] = numbers[i];
    //                numbers[i] = temp;
    //            }
    //        }
    //    } 
    #endregion



    class Program
    {
        #region Part2 problems
        //static void PrintTenShapes(IShapeSeries series)
        //{
        //    series.ResetSeries();
        //    for (int i = 0; i < 10; i++)
        //    {
        //        series.GetNextArea();
        //        Console.WriteLine($"Shape {i + 1} Area: {series.CurrentShapeArea}");
        //    }
        //} 
        #endregion

        static void Main()
        {
            #region Problem1 part2
            //IVehicle myCar = new Car();
            //IVehicle myBike = new Bike();

            //myCar.StartEngine();
            //myCar.StopEngine();

            //myBike.StartEngine();
            //myBike.StopEngine(); 
            #endregion

            #region Problem2 part2
            //Shape rect = new Rectangle(5, 10);
            //Shape circle = new Circle(7);

            //rect.Display();
            //Console.WriteLine("Rectangle area: " + rect.GetArea());

            //circle.Display();
            //Console.WriteLine("Circle area: " + circle.GetArea()); 
            #endregion

            #region Problem3 part2
            //    Product[] products = {
            //    new Product(1, "Laptop", 1200),
            //    new Product(2, "Phone", 800),
            //    new Product(3, "Tablet", 600)
            //};

            //    Array.Sort(products);

            //    Console.WriteLine("Products sorted by Price:");
            //    foreach (var product in products)
            //    {
            //        Console.WriteLine(product);
            //    } 
            #endregion

            #region Problem4 part2 
            //Student s1 = new Student(1, "Mazen", 95);

            //Student s2 = s1;

            //Student s3 = new Student(s1);

            //Console.WriteLine("Original Student: " + s1);
            //Console.WriteLine("Shallow Copy: " + s2);
            //Console.WriteLine("Deep Copy: " + s3);

            //s2.Name = "Changed Name";

            //Console.WriteLine("\nAfter modifying shallow copy:");
            //Console.WriteLine("Original Student: " + s1);
            //Console.WriteLine("Shallow Copy: " + s2);
            //Console.WriteLine("Deep Copy: " + s3); 
            #endregion

            #region Problem5 part 2
            //Robot r = new Robot();

            //r.Walk();

            //IWalkable walkableRobot = r;
            //walkableRobot.Walk(); 
            #endregion

            #region Problem6 part2
            //Account acc = new Account(101, "Mazen", 5000);
            //acc.Display();

            //acc.Balance = 6000;
            //acc.Display();

            //acc.Balance = -100;  
            #endregion

            #region Problem7 part2
            //Book b1 = new Book();
            //Book b2 = new Book("1984");
            //Book b3 = new Book("The Hobbit", "J.R.R. Tolkien"); 

            //b1.Display();
            //b2.Display();
            //b3.Display(); 
            #endregion

            #region Part2 problems
            //    var products = new List<Product> {
            //    new Product(1,"Laptop",1200),
            //    new Product(2,"Phone",800),
            //    new Product(3,"Tablet",500)
            //};
            //    products.Sort();
            //    Console.WriteLine("Products sorted by Price:");
            //    products.ForEach(p => Console.WriteLine(p));

            //    Student s1 = new Student(1, "Mazen", 90);
            //    Student s2 = new Student(s1);
            //    Console.WriteLine($"Copied Student: {s2.Name}, Grade={s2.Grade}");

            //    Robot r = new Robot();
            //    r.Walk();
            //    ((IWalkable)r).Walk();

            //    Account acc = new Account { AccountId = 101, AccountHolder = "Mazen", Balance = 5000 };
            //    Console.WriteLine($"Account: {acc.AccountId}, Holder={acc.AccountHolder}, Balance={acc.Balance}");

            //    Book b1 = new Book();
            //    Book b2 = new Book("1984");
            //    Book b3 = new Book("The Hobbit", "Tolkien");
            //    Console.WriteLine(b1); Console.WriteLine(b2); Console.WriteLine(b3);
            //    Console.WriteLine("\nSquare Series:");
            //    PrintTenShapes(new SquareSeries());
            //    Console.WriteLine("\nCircle Series:");
            //    PrintTenShapes(new CircleSeries());

            //    var shapes = new List<Shape> {
            //    new Shape { Name="Square", Area=25 },
            //    new Shape { Name="Circle", Area=Math.PI*9 },
            //    new Shape { Name="Rectangle", Area=20 }
            //};
            //    shapes.Sort();
            //    Console.WriteLine("\nShapes sorted by Area:");
            //    shapes.ForEach(s => Console.WriteLine(s));

            //    int[] areas = { 25, 28, 20, 15 };
            //    SortHelper.SelectionSort(areas);
            //    Console.WriteLine("\nAreas sorted with SelectionSort:");
            //    foreach (var a in areas) Console.WriteLine(a); 
            #endregion




        }
    }
}
