namespace Asp.netcore.Models
{
    public class Employee
    {
        //added//
        public int Id { get; set; }                // Unique ID
        public string Name { get; set; } = "";     // Employee Name
        public string Department { get; set; } = "";
        public decimal Salary { get; set; }
    }
}
