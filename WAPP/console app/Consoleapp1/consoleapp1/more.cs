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
