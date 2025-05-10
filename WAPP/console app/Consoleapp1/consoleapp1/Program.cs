// namespace consoleapp1
// {
//     internal class Program
//     {
//         //static method
//         static void Main(string[] args)
//         {
//             Console.WriteLine("Hello, World!");

//             // Creating an object of the derived class
//             Student student = new Student("John Doe", 20, "Computer Science");
//             student.DisplayInfo();
//         }

//         // Base class
//         public class Person
//         {
//             public string Name { get; set; }
//             public int Age { get; set; }

//             public Person(string name, int age)
//             {
//                 Name = name;
//                 Age = age;
//             }

//             public void DisplayInfo()
//             {
//                 Console.WriteLine($"Name: {Name}, Age: {Age}");
//             }
//         }

//         // Derived class
//         public class Student : Person
//         {
//             public string Major { get; set; }

//             public Student(string name, int age, string major) : base(name, age)
//             {
//                 Major = major;
//             }

//             public new void DisplayInfo()
//             {
//                 base.DisplayInfo();
//                 Console.WriteLine($"Major: {Major}");
//             }
//         }
//     }
// }



// using System;
// //base class
// class Parent{
// public void Make(){
//     Console.WriteLine("Parent");
// }
// }
// //child class
// class Child:Parent{
//     public void Make(){
//         Console.WriteLine("Child");
//     }

// }

// // Main class
// class Program
// {
//     static void Main(string[] args)
//     {
//         Parent p = new Parent();
//         p.Make(); // Output: Parent

//         Child c = new Child();
//         c.Make(); // Output: Child

//         Parent pc = new Child();
//         pc.Make(); // Output: Child (polymorphism)
//     }
// }

//interface
// using System;
// interface Ishape
// {
//     void Draw();
// }
// //interface
// interface Icolor
// {
//     void FillColor(string color);
// }
// //class implementing interface
// class Circle : Ishape, Icolor
// {
//     public void Draw()
//     {
//         Console.WriteLine("Drawing a circle.");
//     }

//     public void FillColor(string color)
//     {
//         Console.WriteLine($"Filling the circle with {color} color.");
//     }
// }
// //main class
// class Program
// {
//     static void Main(string[] args)
//     {
//         Circle circle = new Circle();
//         circle.Draw();
//         circle.FillColor("red");
//     }
// }




//addition and subtraction using interfaces
// using System;
// interface ICalculator
// {
//     int Add(int a, int b);


// }
// interface Subtract{
//         int Subtract(int a, int b);
// }
// //class implementing interface
// class Calculator : ICalculator, Subtract
// {
//     public int Add(int a, int b)
//     {
//         return a + b;
//     }

//     public int Subtract(int a, int b)
//     {
//         return a - b;
//     }
// }
// //main class
// class Program
// {
//     static void Main(string[] args)
//     {
//         ICalculator calc = new Calculator();
//         Subtract calcsu = new Calculator();
//         Console.WriteLine("Addition: " + calc.Add(5, 3));
//         Console.WriteLine("Subtraction: " + calcsu.Subtract(5, 3));
//     }
// }


//are of rectange uding get and set methods
// using System;
// class Program
// {
//     public int length;
//     public int breadth;
//     public void Set(int length, int breadth)
//     {
//         this.length = length;
//         this.breadth = breadth;
//     }
//     public int GetLength(int length)
//     {
//         return length;

//     }
//     public int GetBreadth(int breadth)
//     {
//         return breadth;
//     }
//     public int FindArea()
//     {
//         return length * breadth;

//     }
//     public static void Main(string[] args)
//     {
//         Program pg = new Program();
//         pg.Set(4, 5);
//         Console.WriteLine("Area :" + pg.FindArea());
//         Console.WriteLine("Length :" + pg.GetLength(4));
//     }
// }


//area of circle
// using System;
// class Program
// {
//     public int redius;
//     public double pi = 3.14;
//     public string name = "Atul";
//     public int breadth;
//     public void Set(int redius, int breadth)
//     {
//         this.redius = redius;
//         this.name = name;
//     }
//     public int GetRedius(int redius)
//     {
//         return redius;

//     }

//     public static void Main(string[] args)
//     {
//         Console.WriteLine(3.14 * 4 * 4);
//         Program pg = new Program();
//         Console.WriteLine("Area :" + pg.pi * pg.redius * pg.redius);
//         Console.WriteLine("Redius :" + pg.GetRedius(4));
//         Console.WriteLine("Name :" + pg.name);
//     }
// }

// using System;
// using System.Collections.Generic;
// using System.IO;

// // Enum - represents fixed set of named constants
// enum Department
// {
//     HR,
//     Development,
//     Sales,
//     Support
// }

// // Interface - defines a contract for employee-related behavior
// interface IEmployee
// {
//     void Work();
// }

// // Base Class - demonstrating abstraction and base properties
// abstract class Person
// {
//     // Access Modifier - 'protected' allows subclass access
//     protected string Name;
//     protected int Age;

//     // Constructor
//     public Person(string name, int age)
//     {
//         Name = name;
//         Age = age;
//     }

//     // Abstract method - must be implemented by subclass
//     public abstract void DisplayInfo();
// }

// // Derived class - inheritance and polymorphism
// class Employee : Person, IEmployee
// {
//     // Properties
//     public int ID { get; set; }
//     public Department Dept { get; set; }
//     private double Salary;

//     // Constructor - constructor overloading shown later
//     public Employee(int id, string name, int age, Department dept, double salary)
//         : base(name, age)
//     {
//         ID = id;
//         Dept = dept;
//         Salary = salary;
//     }

//     // Method Overloading - same method name, different parameters
//     public void UpdateSalary(double amount)
//     {
//         Salary += amount;
//     }

//     public void UpdateSalary(double amount, bool bonus)
//     {
//         Salary += bonus ? amount * 1.1 : amount;
//     }

//     // Overriding abstract method from base class
//     public override void DisplayInfo()
//     {
//         Console.WriteLine($"ID: {ID}, Name: {Name}, Age: {Age}, Dept: {Dept}, Salary: {Salary:C}");
//     }

//     // Interface method implementation
//     public void Work()
//     {
//         Console.WriteLine($"{Name} is working in {Dept} department.");
//     }

//     // Method with parameters
//     public bool IsEligibleForPromotion(int minYears)
//     {
//         // Simple logic placeholder
//         return Age > 25 && minYears >= 3;
//     }
// }

// // Class containing Main method
// class Program
// {
//     // Method - static main entry point
//     static void Main(string[] args)
//     {
//         try
//         {
//             // Creating object - demonstrates class/object
//             Employee emp1 = new Employee(1, "Alice", 30, Department.Development, 70000);
//             emp1.DisplayInfo(); // Calling method
//             emp1.Work(); // Interface method

//             emp1.UpdateSalary(5000); // Method overloading
//             emp1.UpdateSalary(3000, true);

//             Console.WriteLine("Eligible for promotion: " + emp1.IsEligibleForPromotion(4));

//             // File operations - writing employee info to file
//             File.WriteAllText("employee.txt", $"Employee: {emp1.ID}, {emp1.Dept}");

//             // Reading back
//             string content = File.ReadAllText("employee.txt");
//             Console.WriteLine("File Content: " + content);

//             // Exception handling - catching file not found
//             string missing = File.ReadAllText("missing.txt");
//         }
//         catch (FileNotFoundException ex)
//         {
//             Console.WriteLine("File not found: " + ex.Message); // Exception handling
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine("An error occurred: " + ex.Message); // General error
//         }
//     }
// }

using System;
class Program{
    private int length;
    private int breadth;
    private string fname;
    private string lname;
    private int roll;
    public void Set(int length, int breadth, string fname,string lname, int roll){
        this.length = length;
        this.breadth = breadth;
        this.fname = fname;
        this.lname = lname;
        this.roll = roll;

    }
    public int GetLength(){
        return length;
        
    }
    public int GetBreadth(){
        return breadth;
    }
    public string GetFname(){
        return fname;

    }
    

    public string GetLname(){
        return lname;
    }
    
    public int FindArea(){
        return length*breadth;

    }
     public string Info(){
        Console.WriteLine("First Name:" +this.fname);
        Console.WriteLine("Last Name:" +this.lname);
        Console.WriteLine("Roll: " +this.roll);

     }

    public static void Main(string[] args){
        Program pg = new Program();
        pg.Set(4, 5, Lhabuti, Sherpa, 18);
        Console.WriteLine("Area :"+pg.FindArea());
        Console.WriteLine("INFO"+pg.Info());
        Console.WriteLine("Length :"+pg.GetLength());
        Console.WriteLine("Breadth :"+pg.GetBreadth());
    }
    