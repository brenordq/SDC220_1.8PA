/*******************************************************
* Name: Breanna Gonzalez
* Date: 10.10.26
* Assignment: 1.8 PA Classes, objects, methods, strings
* 
* Represents employees with Fname, Lname, and monthly salary
*/

using System;

namespace Classes
{
    public class Employee
    {
        // Public properties
        public string FirstName { get; set; }
        public string LastName { get; set; }
        
        // Monthly Salary property with a private setter
        public double MonthlySalary { get; private set; }

        // Public constructor to initialize all variables with validation
        public Employee(string firstName, string lastName, double monthlySalary)
        {
            FirstName = firstName;
            LastName = lastName;
            
            // Only set the Monthly Salary if the provided salary is greater than or equal to 1000
            if (monthlySalary >= 1000)
            {
                MonthlySalary = monthlySalary;
            }
            else
            {
                MonthlySalary = 0.0; // Default/fallback value if invalid
            }
        }

        // Method to update the Monthly Salary property with validation
        public void UpdateSalary(double newSalary)
        {
            if (newSalary >= 1000)
            {
                MonthlySalary = newSalary;
            }
        }
    }
}