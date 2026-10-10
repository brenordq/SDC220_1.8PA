/*******************************************************
* Name: Breanna Gonzalez
* Date: 10.10.26
* Assignment: 1.8 PA Classes, objects, methods, strings
* 
* Main application class - demonstrates constructors, properties, and
* class methods - manages and updates employee records
*/

using System;

namespace Classes
{
    class Program
    {
        static void Main(string[] args)
        {
            // Print required header line 
            Console.WriteLine("Breanna Gonzalez - Week 1 PA Classes.");
            Console.WriteLine();

            // Create two Employee class objects
            // Employee 1 gets a valid salary
            Employee emp1 = new Employee("Daniel", "Gonzalez", 7582.00);
            
            // Employee 2 gets an invalid salary (less than 1000)
            Employee emp2 = new Employee("Patricia", "Coniglio", 1254.00);

            // Print the initial information with a header line above it
            Console.WriteLine("Initial Employee Information");
            PrintEmployeeDetails(emp1);
            PrintEmployeeDetails(emp2);
            Console.WriteLine();

            // Update employee information as specified:
            // Update the last name of one employee (emp1)
            emp1.LastName = "Nordquist";

            // Update the first name of the other employee (emp2)
            emp2.FirstName = "Kevin";

            // Update the salary information of both employees
            emp1.UpdateSalary(9856.00);
            emp2.UpdateSalary(5896.00); // Valid update now

            // Print the updated employee information with a header line above it
            Console.WriteLine("Updated Employee Information");
            PrintEmployeeDetails(emp1);
            PrintEmployeeDetails(emp2);

            // Pause before exiting
            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        // Helper method to neatly print employee details
        static void PrintEmployeeDetails(Employee emp)
        {
            Console.WriteLine($"Name: {emp.FirstName} {emp.LastName} | Monthly Salary: {emp.MonthlySalary:C}");
        }
    }
}